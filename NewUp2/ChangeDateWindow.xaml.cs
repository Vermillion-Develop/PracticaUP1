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

namespace NewUp2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class ChangeDateWindow : Window
    {
        private DateTime _newDate;
        private Order _order;
        public ChangeDateWindow(Order selectedOrder)
        {
            InitializeComponent();
            _order = selectedOrder;
        }
       

        private async void ChangeData(object sender, RoutedEventArgs e)
        {
            if(NewData.Text == null || NewData.Text == "")
            {
                MessageBox.Show("Выберите дату");
                return;
            }
            _newDate = Convert.ToDateTime(NewData.Text);
            DateOnly only = DateOnly.FromDateTime(_newDate);

            using(var db = new ShoesContext())
            {
                using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    var existedOrder = await db.Orders.Where(x => x.Id == _order.Id).FirstOrDefaultAsync();
                    if(existedOrder == null)
                    {
                        MessageBox.Show("Заказ не найден");
                        return;
                    }
                    existedOrder.DateOrder = only;
                    await db.SaveChangesAsync();
                    await transaction.CommitAsync();
                    MessageBox.Show("Дата заказа изменена");
                    this.DialogResult = true;
                    this.Close();
                }
                catch (Exception ex)
                {
                    await transaction.RollbackAsync();
                    MessageBox.Show(ex.GetBaseException().Message);
                }
            }
        }
    }
}