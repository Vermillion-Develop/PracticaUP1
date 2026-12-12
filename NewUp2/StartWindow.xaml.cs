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
    [INotifyPropertyChanged]
    public partial class StartWindow : Window
    {
        public StartWindow()
        {
            InitializeComponent();
        }
        private async void LoginIn(object sender, RoutedEventArgs e)
        {
            using(var db = new ShoesContext())
            {
                try
                {
                    User? selectedUser = await db.Users.FirstOrDefaultAsync(x => x.Login == loginText.Text);
                    if(selectedUser == null)
                    {
                        errorText.Text = "Неверный логин!";
                        return;
                    }
                    CurrentUser.loginedUser = selectedUser;
                    MainWindow man = new MainWindow();
                    man.Show();
                    this.Close();
                }
                catch (Exception)
                {
                   MessageBox.Show("Ошибка ");
                   return;
                }
            }
        }

        private void LoginAsGuest(object sender, RoutedEventArgs e)
        {
            MainWindow man = new MainWindow();
            man.Show();
            this.Close();
        }
    }
}