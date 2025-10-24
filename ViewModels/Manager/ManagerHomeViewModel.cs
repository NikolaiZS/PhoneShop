using PhoneShop.Controls;
using PhoneShop.Views.Manager;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;

namespace PhoneShop.ViewModels.Manager
{
    public class ManagerHomeViewModel : BaseViewModel
    {
        public ICommand NavigateToReportsCommand { get; }
        public ICommand NavigateToSuppliesCommand { get; }
        public ICommand NavigateToTasksCommand { get; }
        public ICommand NavigateToWarehouseCommand { get; }
        public ICommand NavigateToAddNewPhoneCommand { get; }
        public WindowService _windowService;
        public Window _currentWindow;

        public ManagerHomeViewModel(WindowService windowService, Window currentWindow)
        {
            _windowService = windowService;
            _currentWindow = currentWindow;

            NavigateToReportsCommand = new RelayCommand(async _ => await GoToReports());
            NavigateToSuppliesCommand = new RelayCommand(async _ => await GoToSupplies());
            NavigateToTasksCommand = new RelayCommand(async _ => await GoToTasks());
            NavigateToWarehouseCommand = new RelayCommand(async _ => await GoToWarehouse());
            NavigateToAddNewPhoneCommand = new RelayCommand(async _ => await GoToAddNewPhone());
        }

        private async Task GoToReports()
        {
            _windowService.ShowWindow<ReportsView>();
            _windowService.CloseWindow(_currentWindow);
        }

        private async Task GoToSupplies()
        {
            _windowService.ShowWindow<SuppliesView>();
            _windowService.CloseWindow(_currentWindow);
        }
        private async Task GoToTasks()
        {
            _windowService.ShowWindow<TasksView>();
            _windowService.CloseWindow(_currentWindow);
        }
        private async Task GoToWarehouse()
        {
            _windowService.ShowWindow<WarehouseView>();
            _windowService.CloseWindow(_currentWindow);
        }
        private async Task GoToAddNewPhone()
        {
            _windowService.ShowWindow<AddNewPhoneView>();
            _windowService.CloseWindow(_currentWindow);
        }
    }
}
