using PhoneShop.Controls;
using PhoneShop.Views;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PhoneShop.ViewModels.Auth
{
    public class LoginViewModel : BaseViewModel
    {
        private readonly IWindowService _windowService;
        private readonly SupabaseClient _supabase;
        private readonly Window _currentWindow;

        private string _username;
        public string Username
        {
            get => _username;
            set { _username = value; RaisePropertyChanged(); }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set { _password = value; RaisePropertyChanged(); }
        }

        public ICommand LoginCommand { get; }
        public ICommand RegistrationCommand { get; }

        public LoginViewModel(SupabaseClient supabase, IWindowService windowService, Window currentWindow)
        {
            _supabase = supabase;
            _windowService = windowService;
            _currentWindow = currentWindow;
            LoginCommand = new RelayCommand(async _ => await DoLoginAsync());
            RegistrationCommand = new RelayCommand(async _ => await GoToRegistrtation());
        }

        private async Task GoToRegistrtation()
        {
            _windowService.ShowWindow<Views.Auth.RegisterView>();
            _windowService.CloseWindow(_currentWindow);
        }

        private async Task DoLoginAsync()
        {
            // 1) Попытка аутентификации (внутри уже MessageBox при ошибках и возврат null)
            var user = await _supabase.AuthenticateUserAsync(Username, Password);

            // 2) Если не залогинился — прерываем команду
            if (user == null)
                return;

            try
            {
                // 3) Теперь безопасно берём роль
                switch (user.role?.ToLower())
                {
                    case "admin":
                        _windowService.ShowWindow<Views.Admin.AdminHomeView>();
                        break;
                    case "director":
                        _windowService.ShowWindow<Views.Director.DirectorHomeView>();
                        break;
                    case "manager":
                        _windowService.ShowWindow<Views.Manager.ManagerHomeView>();
                        break;
                    default:
                        _windowService.ShowWindow<Views.Customer.CustomerHomeView>();
                        break;
                }

                _windowService.CloseWindow(_currentWindow);
            }
            catch (Exception ex)
            {
                // 4) Ловим любые неожиданные ошибки при навигации
                MessageBox.Show($"Ошибка при переходе: {ex.Message}", "Навигация", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

    }
}
