using System.Diagnostics;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using PhoneShop.Controls;       // SupabaseClient
using PhoneShop.Models;         // UsersModel
using PhoneShop.ViewModels;
using PhoneShop.Views.Auth;     // RelayCommand, BaseViewModel

namespace PhoneShop.ViewModels
{
    public class RegisterViewModel : BaseViewModel
    {
        private readonly SupabaseClient _supabase;
        private readonly WindowService _windowService;
        private readonly Window _currentWindow;

        public RegisterViewModel(SupabaseClient supabase,WindowService windowService, Window currentWindow)
        {
            _supabase = supabase;
            _windowService = windowService;
            _currentWindow = currentWindow;
            RegisterCommand = new RelayCommand(async _ => await DoRegisterAsync());
        }

        // Поля формы
        private string _username;
        public string Username
        {
            get => _username;
            set { _username = value; RaisePropertyChanged(); }
        }

        private string _email;
        public string Email
        {
            get => _email;
            set { _email = value; RaisePropertyChanged(); }
        }

        private string _password;
        public string Password
        {
            get => _password;
            set { _password = value; RaisePropertyChanged(); }
        }

        private string _fullName;
        public string FullName
        {
            get => _fullName;
            set { _fullName = value; RaisePropertyChanged(); }
        }

        private string _phoneNumber;
        public string PhoneNumber
        {
            get => _phoneNumber;
            set { _phoneNumber = value; RaisePropertyChanged(); }
        }

        private string _address;
        public string Address
        {
            get => _address;
            set { _address = value; RaisePropertyChanged(); }
        }

        public ICommand RegisterCommand { get; }

        private async Task DoRegisterAsync()
        {
            Debug.Write($"Логин:{Username} Пароль:{Password} Почта:{Email} ФИО:{FullName} Телефон:{PhoneNumber} Адрес:{Address}");
            // Вставляем нового пользователя
            var user = await _supabase.AddNewUserAsync(
                username: Username,
                email: Email,
                password: Password,
                fullName: FullName,
                phoneNumber: PhoneNumber,
                address: Address,
                role: "customer"
            );

            if (user == null)
            {
                // Внутри AddNewUserAsync уже показывается MessageBox с ошибкой
                return;
            }

            // При успешной регистрации открываем домашнее окно по роли
            _windowService.ShowWindow<LoginView>();

            // Закрываем окно регистрации
            _windowService.CloseWindow(_currentWindow);
        }
    }
}
