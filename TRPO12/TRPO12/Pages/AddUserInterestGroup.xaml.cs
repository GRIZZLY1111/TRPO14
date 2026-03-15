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
using System.Xml;
using TRPO12.Models;
using TRPO12.Service;

namespace TRPO12.Pages
{
    /// <summary>
    /// Логика взаимодействия для AddUserInterestGroup.xaml
    /// </summary>
    public partial class AddUserInterestGroup : Page
    {
        public Models.UserInterestGroup _group = new();
        private UserInterestGroupService service = new();
        public AddUserInterestGroup()
        {
            InitializeComponent();
            var uService = UsersService.Users;
            var iService = InterestGroupService.InterestGroups;
            _group.User = uService[0];
            _group.InterestGroup = iService[0];
            _group.JoinedAt = DateTime.Now;
            DataContext = _group;
        }
        private void save(object sender, RoutedEventArgs e)
        {
            if (_group.User != null && _group.InterestGroup != null)
            {
                _group.UserId = _group.User.Id;
                _group.InterestGroupId = _group.InterestGroup.Id;

                try
                {
                    service.Add(_group);
                    MessageBox.Show("Участник успешно добавлен в группу!");
                    NavigationService.GoBack();
                }
                catch (InvalidOperationException ex)
                {
                    MessageBox.Show(
                        $"Пользователь \"{_group.User.Login}\" уже состоит в группе \"{_group.InterestGroup.Title}\"\n\n{ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("Выберите пользователя и группу!");
            }
        }
        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
