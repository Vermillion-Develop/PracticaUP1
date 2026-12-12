using Microsoft.EntityFrameworkCore;
using NewUp2.HelpMethods;
using NewUp2.Models;
using System.Collections.ObjectModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace NewUp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class OrdersWindow : Window
    {
        public ObservableCollection<Order> GettedAllOrders { get; } = new ObservableCollection<Order>();
        public Visibility DeleteButtonVisibility { get; set; } = Visibility.Visible;
        public OrdersWindow()
        {
            InitializeComponent();
            _ = CheckRole();
        }

        public async Task GetAllOrdersAsync()
        {
            using(var db = new ShoesContext())
            {
                try
                {
                    var list = await db.Orders.Include(usr => usr.User).ToListAsync();
                    if(list == null)
                    {
                        MessageBox.Show("Массив был пуст");
                        return;
                    }
                    GettedAllOrders.Clear();
                    foreach(var item in list)
                    {
                        GettedAllOrders.Add(item);
                    }
                    listOrders.ItemsSource = GettedAllOrders;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.GetBaseException().Message);
                }
            }
        }

        public async Task CheckRole()
        {
            if (CurrentUser.loginedUser.RoleId != 1)
            {
                DeleteButtonVisibility = Visibility.Hidden;
            }
            await GetAllOrdersAsync();
        }

        private async void OpenSelectedOrder(object sender, SelectionChangedEventArgs e)
        {
            if (listOrders.SelectedItem is Order selectedOrder)
            {
                ProductInOrderWindow win = new ProductInOrderWindow(selectedOrder);
                var dialogresult = win.ShowDialog();
                if (dialogresult == true)
                {
                    await GetAllOrdersAsync();
                }
                listOrders.SelectedItem = null;
            }
        }


        private void Exit(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void ButtonRemoveOrder(object sender, RoutedEventArgs e)
        {
            if (sender is not Button { DataContext: Order selectedOrder })
            {
                return;
            }

            try
            {
                using (var db = new ShoesContext())
                {
                    await db.ProductsInOrders.Where(p => p.OrderId == selectedOrder.Id).ExecuteDeleteAsync();
                    db.Orders.Remove(selectedOrder);
                    await db.SaveChangesAsync();
                }
                MessageBox.Show("Заказ удален из системы");
                await GetAllOrdersAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Не удалось удалить заказ по причине: " + ex.GetBaseException().Message);
            }
        }
    }
}