using PhoneShop.Controls;
using PhoneShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using System.Windows.Documents;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace PhoneShop.ViewModels.Admin
{
    public class EditUserViewModel : BaseViewModel
    {
        private readonly SupabaseClient _client;
        
        public string Username { get; set; }
        public string Email { get; set; }
        public string Role { get; set; }
        public string Password { get; set; }

        public ObservableCollection<RoleItem> Roles { get; }
        private RoleItem _selectedRole;

        public RoleItem SelectedRole
        {
            get => _selectedRole;
            set
            {
                _selectedRole = value;
                RaisePropertyChanged();
            }
        }

        public ICommand SaveCommand { get; }

        private UsersModel _user;
        public EditUserViewModel(UsersModel user)
        {
            _user = user;
            _client = new SupabaseClient();
            Username = user.username;
            Email = user.email;
            Role = user.role;
            Password = user.password_hash;

            Roles = new ObservableCollection<RoleItem>
            {
                new RoleItem { DisplayName = "Клиент", Value = "customer" },
                new RoleItem { DisplayName = "Менеджер", Value = "manager" },
                new RoleItem { DisplayName = "Директор", Value = "director" },
                new RoleItem { DisplayName = "Админ", Value = "admin" }
            };
            SelectedRole = Roles.FirstOrDefault(r => r.Value == user.role)
                            ?? Roles.FirstOrDefault();

            SaveCommand = new RelayCommand(SaveUser);
        }

        private async void SaveUser(object? param)
        {
            try
            {
                // Обновляем только измененные поля
                var updatedUser = new UsersModel
                {
                    username = Username,
                    email = Email,
                    role = Role
                };

                if (!string.IsNullOrEmpty(Password))
                {
                    updatedUser.password_hash = Password;
                }

                await _client.UpdateUserAsync(_user.user_id, updatedUser);
                MessageBox.Show("Данные пользователя обновлены.");
                Debug.WriteLine($"{updatedUser.username},{updatedUser.email}, {updatedUser.role},{updatedUser.password_hash}");

                // Закрываем окно
                Application.Current.Windows.OfType<Window>().SingleOrDefault(w => w.IsActive)?.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка сохранения: {ex.Message}");
            }
        }
    }
}
