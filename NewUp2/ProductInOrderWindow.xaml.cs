using Microsoft.EntityFrameworkCore;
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
using CommunityToolkit.Mvvm;
using CommunityToolkit.Mvvm.ComponentModel;
using NewUp2.HelpMethods;
using Size = NewUp2.Models.Size;

namespace NewUp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class ProductInOrderWindow : Window
    {

        public ObservableCollection<ProductsInOrder> CartProduct { get; } = new ObservableCollection<ProductsInOrder>();
        public Visibility DeleteButtonVisibility { get; set; } = Visibility.Visible;
        private decimal? _totalCost = 0;
        private Order? _order;

        public ProductInOrderWindow(Order? orderId)
        {
            InitializeComponent();
            _order = orderId;
            _ = CheckRole();
        }



        private void Button_BackExit(object sender, RoutedEventArgs e)
        {
            this.DialogResult = true;
            this.Close();
        }

        public async Task CheckRole()
        {
            if(CurrentUser.loginedUser.RoleId != 1)
            {
                DeleteButtonVisibility = Visibility.Hidden;
                buttonChangeData.Visibility = Visibility.Hidden;
            }
            await GetAllProducts();
        }


        public async Task GetAllProducts()
        {
            using (var db = new ShoesContext())
            {
                try
                {
                    var list = await db.ProductsInOrders.Where(x => x.OrderId == _order.Id).Include(prod => prod.Product).ToListAsync();
                    if (list == null)
                    {
                        MessageBox.Show("Массив был пуст");
                        return;
                    }
                    CartProduct.Clear();
                    _totalCost = 0;
                    foreach(var item in list)
                    {
                        CartProduct.Add(item);
                        _totalCost = item.PriceForOne * item.Count;
                    }
                    Cart.ItemsSource = CartProduct;
                    totalCostWPF.Text = _totalCost.ToString();

                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.GetBaseException().Message);
                }
            }
        }

        private async void ChangeDateButton(object sender, RoutedEventArgs e)
        {
            ChangeDateWindow win = new ChangeDateWindow(_order);
            var dialogresult = win.ShowDialog();
            if(dialogresult == true)
            {
                await GetAllProducts();
            }
        }

        private async void RemoveProduct(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is ProductsInOrder selectedProduct)
            {
                using(var db = new ShoesContext())
                {
                    db.ProductsInOrders.Remove(selectedProduct);
                    await db.SaveChangesAsync();
                    MessageBox.Show("Товар удален из заказа");
                    await GetAllProducts();
                }
            }
        }
    }
}