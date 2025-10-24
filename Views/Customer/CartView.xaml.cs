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
using PhoneShop.ViewModels.Customer;

namespace PhoneShop.Views.Customer
{
    /// <summary>
    /// Логика взаимодействия для CartView.xaml
    /// </summary>
    public partial class CartView : Window
    {
        public CartView()
        {
            InitializeComponent();

            var windowService = new WindowService();

            DataContext = new CartViewModel(windowService,this);
        }
    }
}
