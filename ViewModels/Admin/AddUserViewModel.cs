using PhoneShop.Controls;
using PhoneShop.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using System.Collections.ObjectModel;
using System.Diagnostics;

namespace PhoneShop.ViewModels.Admin
{
    public class AddUserViewModel : BaseViewModel
    {
        private readonly SupabaseClient _client;
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public string Role { get; set; }
        public string Fullname { get; set; }
        public string Address { get; set; }
        public string PhoneNumber { get; set; }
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

        public AddUserViewModel()
        {
            Roles = new ObservableCollection<RoleItem>
            {
                new RoleItem {DisplayName = "Клиент", Value = "customer"},
                new RoleItem { DisplayName = "Менеджер", Value = "manager" },
                new RoleItem { DisplayName = "Директор", Value = "director" },
                new RoleItem { DisplayName = "Админ", Value = "admin" }
            };
            SelectedRole = Roles.FirstOrDefault();
            _client = new SupabaseClient();
            SaveCommand = new RelayCommand(SaveUser);
        }

        private async void SaveUser(object? param)
        {
            var newUser = new UsersModel
            {
                username = Username,
                full_name = Fullname,
                email = Email,
                password_hash = Password,
                phone_number = PhoneNumber,
                address = Address,
                role = SelectedRole.Value
            };
            await _client.AddNewUserAsync(newUser.username,newUser.email,newUser.password_hash,newUser.full_name,newUser.phone_number,newUser.address,newUser.role);
            Application.Current.Windows.OfType<Window>().SingleOrDefault(w => w.IsActive)?.Close();
        }
    }
}
