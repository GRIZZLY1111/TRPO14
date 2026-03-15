using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using TRPO12.Models;
using TRPO12.Service;

namespace TRPO12.Pages
{
    /// <summary>
    /// Логика взаимодействия для MainPage.xaml
    /// </summary>
    public partial class MainPage : Page
    {
        public UsersService service { get; set; } = new();
        public User? user { get; set; } = null;
        public User? User { get; set; }

        public MainPage()
        {
            InitializeComponent();
        }

        private void go_form(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new StudentFormPage());
        }
        private void role(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new RoleList());
        }

        public void remove(object sender, EventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите запись!");
                return;
            }
            if (MessageBox.Show("Вы действительно хотите удалить запись?", "Удалить?",
            MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                service.Remove(user);
            }
        }
        public void Edit(object sender, EventArgs e)
        {
            if (user == null)
            {
                MessageBox.Show("Выберите элемент из списка!");
                return;
            }
            NavigationService.Navigate(new StudentFormPage(user));
        }

        private void group(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new InterestGroupList());
        }

        private void profile(object sender, RoutedEventArgs e)
        {
            if (User == null)
            {
                MessageBox.Show("Выберите пользователя для просмотра профиля");
                return;
            }
            NavigationService.Navigate(new Personal(User));
        }
    }
}
