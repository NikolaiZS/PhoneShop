using PhoneShop.Controls;
using PhoneShop.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using PhoneShop.Views.Admin;

namespace PhoneShop.ViewModels.Admin
{
    public class AdminUsersControlViewModel : BaseViewModel
    {
        private readonly SupabaseClient _client;
        public ObservableCollection<UsersModel> Users { get; }
        public ICommand AddUserCommand { get; }
        public ICommand EditUserCommand { get; }
        public ICommand DeleteUserCommand { get; }

        public AdminUsersControlViewModel()
        {
            _client = new SupabaseClient();
            Users = new ObservableCollection<UsersModel>();
            LoadUsersAsync();

            AddUserCommand = new RelayCommand(AddUser);
            EditUserCommand = new RelayCommand(EditUser);
            DeleteUserCommand = new RelayCommand(DeleteUser);
        }

        private async void LoadUsersAsync()
        {
            try
            {
                var result = await _client.GetAllUsersAsync();
                foreach (var user in result)
                {
                    Users.Add(user);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки пользователей: {ex.Message}");
            }
        }

        private async void AddUser(object? param)
        {
            new AddUserView().ShowDialog();
            await ReloadUsersAsync();
        }
        private async void EditUser(object? param)
        {
            var selectedUser = param as UsersModel;
            if (selectedUser != null)
            {
                var editViewModel = new EditUserViewModel(selectedUser);
                var editView = new EditUserView
                {
                    DataContext = editViewModel
                };
                editView.ShowDialog();

                // После сохранения обновляем список
                await ReloadUsersAsync();
            }
            else
            {
                MessageBox.Show("param null");
            }
        }

        private async Task ReloadUsersAsync()
        {
            Users.Clear();
            var result = await _client.GetAllUsersAsync();
            foreach (var user in result)
            {
                Users.Add(user);
            }
        }

        private async void DeleteUser(object? param)
        {
            var selectedUser = param as UsersModel;
            if (selectedUser != null && MessageBox.Show("Удалить пользователя?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
            {
                await _client.DeleteUserAsync(selectedUser.user_id);
                Users.Remove(selectedUser);
            }
            else
            {
                MessageBox.Show("param null");
            }
        }
    }
}
