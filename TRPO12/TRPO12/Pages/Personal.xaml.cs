using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace TRPO12.Pages
{
    /// <summary>
    /// Логика взаимодействия для Personal.xaml
    /// </summary>
    public partial class Personal : Page
    {
        public User User { get; set; } = new User();
        public UserProfile UserProfile { get; set; } = new UserProfile();
        public ObservableCollection<UserInterestGroup> UserGroups { get; set; } = new ObservableCollection<UserInterestGroup>();
        public Personal(User user)
        {
            InitializeComponent(); 
            User = user;
            UserGroups = user.UserInterestGroups;
            UserProfile = user.UserProfile;
            DataContext = this;
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

    }
}
