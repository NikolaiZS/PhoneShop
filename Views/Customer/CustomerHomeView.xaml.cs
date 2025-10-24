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
using PhoneShop.Controls;
using PhoneShop.ViewModels;
using PhoneShop.ViewModels.Customer;

namespace PhoneShop.Views.Customer
{
    /// <summary>
    /// Логика взаимодействия для CustomerHomeView.xaml
    /// </summary>
    public partial class CustomerHomeView : Window
    {
        public CustomerHomeView()
        {
            InitializeComponent();

            var windowService = new WindowService();

            DataContext = new CustomerHomeViewModel(windowService,this);
        }
    }
}
