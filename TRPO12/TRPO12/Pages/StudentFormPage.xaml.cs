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
using TRPO12.Service;
using static MaterialDesignThemes.Wpf.Theme;

namespace TRPO12.Pages
{
    /// <summary>
    /// Логика взаимодействия для StudentFormPage.xaml
    /// </summary>
    public partial class StudentFormPage : Page
    {
        public User _user;
        private UsersService _service = new();
        private bool isEdit = false;
        public ObservableCollection<string> AvailableAvatars { get; }

        public StudentFormPage(User? _editStudent = null)
        {
            InitializeComponent();

            var rolesService = RolesService.Roles;
            AvailableAvatars = new ObservableCollection<string>
            {
                "C:\\Users\\admin\\OneDrive\\Рабочий стол\\TRPO\\TRPO12_Primer-main\\TRPO12\\TRPO12\\Avatar\\boy.jpg",
                "C:\\Users\\admin\\OneDrive\\Рабочий стол\\TRPO\\TRPO12_Primer-main\\TRPO12\\TRPO12\\Avatar\\girl.jpg"
            };

            if (_editStudent != null)
            {
                _user = _editStudent;
                if (_user.UserProfile == null)
                    _user.UserProfile = new UserProfile();

                isEdit = true;
            }
            else
            {
                _user = new User();
                _user.UserProfile = new UserProfile();
                _user.UserProfile.AvatarUrl = AvailableAvatars[0];
                _user.Role = rolesService[0];
                _user.UserProfile.Birthday = DateTime.Now;
            }

            DataContext = _user;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            if (_user.Login != null && _user.Email != null && _user.Name != null && _user.Password != null 
                && _user.UserProfile.Phone != null && _user.UserProfile.Bio != null && _user.Role != null)
            {


                if (isEdit)
                    _service.Commit();
                else
                    _service.Add(_user);
                NavigationService.GoBack();
            }
            else
            {
                MessageBox.Show("Заполните все поля");
            }
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}