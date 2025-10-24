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
using PhoneShop.ViewModels.Manager;
using PhoneShop.Controls;

namespace PhoneShop.Views.Manager
{
    /// <summary>
    /// Логика взаимодействия для ManagerHomeView.xaml
    /// </summary>
    public partial class ManagerHomeView : Window
    {
        public ManagerHomeView()
        {
            InitializeComponent();
            var windowsService = new WindowService();
            DataContext = new ManagerHomeViewModel(windowsService, this);
        }
    }
}
