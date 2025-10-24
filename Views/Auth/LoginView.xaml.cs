using PhoneShop.Controls;
using PhoneShop.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
using System.Windows.Shapes;
using PhoneShop.ViewModels.Auth;

namespace PhoneShop.Views.Auth
{
    /// <summary>
    /// Логика взаимодействия для LoginView.xaml
    /// </summary>
    public partial class LoginView : Window
    {
        private SupabaseClient _authClient;
        public LoginView()
        {
            InitializeComponent();

            _authClient = new SupabaseClient();

            var windowService = new WindowService();

            DataContext = new LoginViewModel(_authClient, windowService, this);
        }
    }
}
