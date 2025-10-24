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
using PhoneShop.ViewModels.Director;

namespace PhoneShop.Views.Director
{
    /// <summary>
    /// Логика взаимодействия для SupplyReportView.xaml
    /// </summary>
    public partial class SupplyReportView : Window
    {
        public SupplyReportView()
        {
            InitializeComponent();
            DataContext = new SupplyReportViewModel();
        }
    }
}
