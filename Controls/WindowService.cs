using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PhoneShop.Controls
{
    public class WindowService : IWindowService
    {
        public void ShowWindow<TView>() where TView : Window, new()
        {
            var window = new TView();
            window.Show();
        }

        public void CloseWindow(Window window)
        {
            window?.Close();
        }
    }

}
