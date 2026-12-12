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
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            fio.Text = CurrentUser.loginedUser?.Surname + " " + CurrentUser.loginedUser?.Name + " " + CurrentUser.loginedUser?.Patronymic;
            _ = CheckRole();
        }

        public ObservableCollection<Product> DefaultProducts { get; } = new ObservableCollection<Product>();

        public async Task GetAllProducts()
        {
            using (var db = new ShoesContext())
            {
                try
                {
                    var list = await db.Products.Include(sec => sec.SecondCategory)
                     .ThenInclude(cat => cat.Category) 
                     .Include(prod => prod.Production)
                     .Include(s => s.StockItems)
                     .Include(pio => pio.ProductsInOrders)
                     .ToListAsync();

                    DefaultProducts.Clear();
                    foreach (var product in list)
                    {
                        DefaultProducts.Add(product);
                    }
                    await GetDiscount(DefaultProducts, db);
                    listProducts.ItemsSource = DefaultProducts;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка с получением продуктов с базы данных");
                }
            }
        }

        public async Task CheckRole()
        {

            if (CurrentUser.loginedUser == null)
            {
                buttonOrder.Visibility = Visibility.Hidden;
                sortPanel.Visibility = Visibility.Hidden;
                filterPanel.Visibility = Visibility.Hidden;
                searchPanel.Visibility = Visibility.Hidden;
                cartButton.Visibility = Visibility.Hidden;
                listProducts.SelectionChanged -= listProducts_SelectionChanged;
            }
            else if (CurrentUser.loginedUser.RoleId == 3)
            {
                buttonOrder.Visibility = Visibility.Hidden;
            }

            await GetAllProducts();
        }

        public async Task GetDiscount(ObservableCollection<Product> defProd, ShoesContext db)
        {
            DateOnly date = DateOnly.FromDateTime(DateTime.Now.AddMonths(-1));
            var activeProducts = await db.ProductsInOrders.Where(p => p.Order.DateOrder >= date).Select(propa => propa.ProductId).Distinct().ToListAsync();
            foreach (var item in defProd)
            {
                if (!activeProducts.Contains(item.ProductionId))
                {
                    item.Price *= (decimal)0.75;
                }
            }
            await GetAllCategories();
        }

        public async Task GettedFiltred()
        {
            if (sortCombo.SelectedItem is ComboBoxItem)
            {

                var selectedItem = sortCombo.SelectedItem as ComboBoxItem;
                string sorted = selectedItem.Content.ToString();
                IEnumerable<Product> filtredMassive = DefaultProducts;
                switch (sorted)
                {
                    case "Без сортировки":
                        filtredMassive = DefaultProducts;
                        break;
                    case "По убыванию":
                        filtredMassive = DefaultProducts.OrderByDescending(x => x.Price).ToList();
                        break;
                    case "По возрастанию":
                        filtredMassive = DefaultProducts.OrderBy(x => x.Price).ToList();
                        break;
                }

                if (categoryCombo.SelectedItem != null)
                {
                    var selectedcat = categoryCombo.SelectedItem as Categorye;
                    if (selectedcat.Name != "Все категории")
                    {
                        filtredMassive = filtredMassive.Where(x => x.SecondCategory.CategoryId == selectedcat.Id).ToList();
                    }
                }

                string searchText = searchBox.Text;
                if (!string.IsNullOrWhiteSpace(searchText))
                {
                    filtredMassive = filtredMassive.Where(x => x.Name.ToLower().Contains(searchText.ToLower()) || x.Description.ToLower().Contains(searchText.ToLower())).ToList();
                }
                listProducts.ItemsSource = filtredMassive;
            }
        }

        private async void sortCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listProducts is null)
            {
                return;
            }
            await GettedFiltred();
        }

        private async void categoryCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (listProducts is null)
            {
                return;
            }
            await GettedFiltred();
        }

        private async void searchBox_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (listProducts is null)
            {
                return;
            }
            await GettedFiltred();
        }

        private async Task GetAllCategories()
        {
            using (var db = new ShoesContext())
            {
                try
                {
                    var listcategory = await db.Categoryes.ToListAsync();
                    var newCategory = new Categorye
                    {
                        Id = -1,
                        Name = "Все категории"
                    };
                    listcategory.Add(newCategory);
                    categoryCombo.ItemsSource = listcategory;
                }
                catch (Exception)
                {
                    MessageBox.Show("Ошибка загрузки категорий");
                    return;
                }
            }
        }

        private async void listProducts_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            var selectedItem = listProducts.SelectedItem as Product;
            if (selectedItem != null)
            {
                ProductFormWindow prodForm = new ProductFormWindow(selectedItem);
                prodForm.ShowDialog();
            }
        }

        private void Quit(object sender, RoutedEventArgs e)
        {
            CurrentUser.loginedUser = null;
            StartWindow start = new StartWindow();
            start.Show();
            this.Close();
        }

        private void Button_OpenCart(object sender, RoutedEventArgs e)
        {
            UserCartWindow win = new UserCartWindow();
            win.Show();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            OrdersWindow win = new OrdersWindow();
            win.Show();
        }
    }
}