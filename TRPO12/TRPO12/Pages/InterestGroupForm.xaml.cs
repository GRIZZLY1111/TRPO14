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

namespace TRPO12.Pages
{
    /// <summary>
    /// Логика взаимодействия для InterestGroupForm.xaml
    /// </summary>
    public partial class InterestGroupForm : Page
    {
        public Models.InterestGroup Group { get; set; } = new();
        public InterestGroupService service { get; set; } = new();
        public ObservableCollection<UserInterestGroup> UserInterestGroups { get; set; } = new();
        public UserInterestGroup? SelectedUserInterestGroup { get; set; } = null;
        private UserInterestGroupService _userInterestGroupService = new();
        bool IsEdit = false;

        public InterestGroupForm(Models.InterestGroup? group = null)
        {
            InitializeComponent();

            if (group != null)
            {
                Group = group;
                service = new InterestGroupService();
                service.LoadWithRelations(Group);
                UserInterestGroups = new ObservableCollection<UserInterestGroup>(Group.UserInterestGroups);
                IsEdit = true;
            }

            DataContext = this;
        }

        private void save(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(Group.Title))
            {
                MessageBox.Show("Введите название группы!", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (string.IsNullOrWhiteSpace(Group.Description))
            {
                MessageBox.Show("Введите описание группы!", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }
            if (IsEdit)
                service.Commit();
            else
                service.Add(Group);
            back(sender, e);
        }

        private void RemoveUserFromGroup(object sender, RoutedEventArgs e)
        {
            if (SelectedUserInterestGroup == null)
            {
                MessageBox.Show("Выберите участника для удаления!", "Ошибка",
                               MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Вы действительно хотите удалить пользователя \"{SelectedUserInterestGroup.User.Login}\" из группы?",
                "Удаление участника",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                try
                {
                    // Удаляем из базы данных
                    _userInterestGroupService.Remove(SelectedUserInterestGroup);

                    // Удаляем из ObservableCollection
                    UserInterestGroups.Remove(SelectedUserInterestGroup);

                    // Очищаем выделение
                    SelectedUserInterestGroup = null;

                    MessageBox.Show("Участник успешно удален из группы!", "Успех",
                                   MessageBoxButton.OK, MessageBoxImage.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Ошибка",
                                   MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void back(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
