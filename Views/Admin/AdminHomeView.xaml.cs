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
using PhoneShop.ViewModels.Admin;
using PhoneShop.Controls;

namespace PhoneShop.Views.Admin
{
    /// <summary>
    /// Логика взаимодействия для AdminHomeView.xaml
    /// </summary>
    public partial class AdminHomeView : Window
    {
        public AdminHomeView()
        {
            InitializeComponent();
            var windowService = new WindowService();
            DataContext = new AdminHomeViewModel(windowService,this);
        }
    }
}
