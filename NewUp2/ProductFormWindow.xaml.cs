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
    public partial class ProductFormWindow : Window
    {
        private Product _prod;
        public ObservableCollection<Size> GettedSize { get; } = new ObservableCollection<Size>();

        private Size? _selectedSize;
        public ProductFormWindow(Product selectedProduct)
        {
            InitializeComponent();
            _prod = selectedProduct;
            Title = "Продукт: " + selectedProduct.Name;
            grid_product.DataContext = _prod;
            _ = GetAllSizes();
        }

        public async Task GetAllSizes()
        {
            using (var db = new ShoesContext())
            {
                try
                {
                    var listsize = await db.Sizes.Include(p => p.StockItems).ToListAsync();
                    var available = await db.StockItems.Where(s => s.ProductId == _prod.Id).Select(s => s.Size).ToListAsync();
                    if (listsize.Count < 0)
                    {
                        return;
                    }
                    GettedSize.Clear();
                    foreach (var item in listsize)
                    {
                        item.IsAvailable = available.Contains(item.SizeName);
                        GettedSize.Add(item);
                    }
                    listSizes.ItemsSource = GettedSize;
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                    return;
                }
            }
        }

        private void GoBack(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Button_Add(object sender, RoutedEventArgs e)
        {
            int? maxCount = 0;
            using (var db = new ShoesContext())
            {
                try
                {
                    if (_selectedSize is null)
                    {
                        MessageBox.Show("Выберите размер");
                        return;
                    }
                    maxCount = db.StockItems.FirstOrDefault(p => p.ProductId == _prod.Id && p.Size == _selectedSize.SizeName).CountForOrder - 1;

                }
                catch (Exception)
                {

                    MessageBox.Show("Ошибка");
                    return;
                }
            }
            int.TryParse(quantityBox.Text, out int quantity);
            if (quantity > maxCount)
            {
                MessageBox.Show("Больше нельзя!");
                return;
            }
            quantity++;
            quantityBox.Text = quantity.ToString();
        }

        private void Button_Minus(object sender, RoutedEventArgs e)
        {
            int.TryParse(quantityBox.Text, out int quantity);
            if (quantity <= 1)
            {
                MessageBox.Show("Минимальное количество для заказа: 1");
                return;
            }
            quantity--;
            quantityBox.Text = quantity.ToString();
        }

        private async void listSizes_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedSize = listSizes?.SelectedItem as Size;
        }

        private void quantityBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            int? maxCount = 0;
            using (var db = new ShoesContext())
            {
                try
                {
                    if (_selectedSize is null)
                    {
                        MessageBox.Show("Выберите размер");
                        return;
                    }
                    maxCount = db.StockItems.FirstOrDefault(p => p.ProductId == _prod.Id && p.Size == _selectedSize.SizeName).CountForOrder - 1;
                }
                catch (Exception)
                {

                    MessageBox.Show("Ошибка");
                    return;
                }
            }
            int.TryParse(quantityBox.Text, out int quantity);
            if (quantity > maxCount)
            {
                MessageBox.Show("Больше нельзя!");
                quantityBox.Text = maxCount.ToString();
                return;
            }
            else if (quantity < 1)
            {
                MessageBox.Show("Меньше нельзя");
                quantityBox.Text = 1.ToString(); ;
                return;
            }
        }

        private void Button_AddInCart(object sender, RoutedEventArgs e)
        {
            if(!int.TryParse(quantityBox.Text, out _))
            {
                MessageBox.Show("Введите конкретное значение!");
                return;
            }
            try
            {
                var findProdInOrd = ProductInCart.Product.FirstOrDefault(p => p.ProductId == _prod.Id && p.Size == (decimal)_selectedSize?.SizeName);
                if (findProdInOrd == null)
                {
                    ProductInCart.Product.Add(new ProductsInOrder()
                    {
                        Count = Convert.ToInt32(quantityBox.Text),
                        PriceForOne = _prod.Price,
                        Product = _prod,
                        Size = _selectedSize.SizeName,
                        SizeNavigation = _selectedSize,
                        ProductId = _prod.Id
                    });
                    MessageBox.Show("Товар был добавлен в корзину!");
                    this.Close();
                }
                else
                {
                    findProdInOrd.Count = findProdInOrd.Count + Convert.ToInt32(quantityBox.Text);
                    MessageBox.Show("Товар был обновлен!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}