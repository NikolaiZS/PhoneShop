using PhoneShop.Controls;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;
using PhoneShop.Views.Admin;

namespace PhoneShop.ViewModels.Admin
{
    public class AdminHomeViewModel : BaseViewModel
    {
        private readonly IWindowService _windowService;
        private readonly Window _currentWindow;

        public ICommand NavigateToUsersCommand { get; }
        public ICommand NavigateToRolesCommand { get; }

        public AdminHomeViewModel(IWindowService windowService, Window currentWindow)
        {
            _windowService = windowService;
            _currentWindow = currentWindow;

            NavigateToUsersCommand = new RelayCommand(async _ => await GoToUsers());
        }

        private async Task GoToUsers()
        {
            _windowService.ShowWindow<AdminUsersControlView>();
            _windowService.CloseWindow(_currentWindow);
        }


    }
}
