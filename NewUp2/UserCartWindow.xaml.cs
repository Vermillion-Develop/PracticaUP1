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
    public partial class UserCartWindow : Window
    {

        public ObservableCollection<ProductsInOrder> AddedInCart { get; } = new ObservableCollection<ProductsInOrder>();
        private decimal? _totalCost = 0;

        public UserCartWindow()
        {
            InitializeComponent();
            _ = GetProductsInCart();
        }

        public async Task GetProductsInCart()
        {
            if(ProductInCart.Product == null)
            {
                return;
            }
            AddedInCart.Clear();
            _totalCost = 0;
            foreach (var product in ProductInCart.Product) 
            {
                AddedInCart.Add(product);
                _totalCost += product.PriceForOne * product.Count;
            }
            listProducts.ItemsSource = AddedInCart;
            totalCostWPF.Text = _totalCost.ToString();
        }

        private async void Button_RemoveFromCart(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.DataContext is ProductsInOrder selectedProduct)
            {
                ProductInCart.Product?.Remove(selectedProduct);
            }
            await GetProductsInCart();
        }

        private void Button_BackExit(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private async void Button_MakeOrder(object sender, RoutedEventArgs e)
        {
            await GetAllProducts();
        }

        public async Task GetAllProducts()
        {
            using (var db = new ShoesContext())
            {
                using var transaction = await db.Database.BeginTransactionAsync();
                try
                {
                    if (ProductInCart.Product.Count < 1)
                    {
                        MessageBox.Show("Корзина пуста");
                        return;
                    }
                    Order newOrder = new Order()
                    {
                        DateOrder = DateOnly.FromDateTime(DateTime.UtcNow),
                        UserId = CurrentUser.loginedUser.Id
                    };

                    await db.Orders.AddAsync(newOrder);
                    await db.SaveChangesAsync();
                    
                    foreach (var prod in ProductInCart.Product)
                    {
                        var stokItem = db.StockItems.FirstOrDefault(p => p.ProductId == prod.ProductId && p.Size == prod.Size);
                        if (stokItem != null)
                        {
                            stokItem.CountForOrder -= prod.Count;
                        }
                        ProductsInOrder prodInOrder = new ProductsInOrder()
                        {
                            OrderId = newOrder.Id,
                            PriceForOne = prod.PriceForOne,
                            ProductId = prod.ProductId,
                            Size = prod.Size,
                            Count = prod.Count
                        };
                        await db.ProductsInOrders.AddAsync(prodInOrder);
                    }
                    await db.SaveChangesAsync();
                    await transaction.CommitAsync();
                    ProductInCart.Product.Clear();
                    MessageBox.Show("Заказ успешно создан");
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