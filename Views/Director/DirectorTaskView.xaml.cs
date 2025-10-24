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
    /// Логика взаимодействия для DirectorTaskView.xaml
    /// </summary>
    public partial class DirectorTaskView : Window
    {
        public DirectorTaskView()
        {
            InitializeComponent();
            DataContext = new DirectorTaskViewModel();
        }
    }
}
