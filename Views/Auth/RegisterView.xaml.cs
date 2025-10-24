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
using System.Windows.Shapes;
using PhoneShop.ViewModels;
using PhoneShop.Controls;
using PhoneShop.ViewModels.Auth;

namespace PhoneShop.Views.Auth
{
    /// <summary>
    /// Логика взаимодействия для RegisterView.xaml
    /// </summary>
    public partial class RegisterView : Window
    {
        private SupabaseClient _registerClient;
        public RegisterView()
        {
            InitializeComponent();

            _registerClient = new SupabaseClient();
            var windowService = new WindowService();

            DataContext = new RegisterViewModel(_registerClient, windowService, this);
        }
    }
}
