using PhoneShop.Controls;
using PhoneShop.Models;
using Supabase.Postgrest.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;
using PhoneShop.Views.Director;

namespace PhoneShop.ViewModels.Director
{
    public class DirectorHomeViewModel : BaseModel
    {
        private readonly IWindowService _windowService;
        private readonly Window _currentWindow;

        public ICommand NavigateToTasksCommand { get; }
        public ICommand NavigateToSupplyReportsCommand { get; }

        public DirectorHomeViewModel(IWindowService windowService, Window currentWindow)
        {
            _windowService = windowService;
            _currentWindow = currentWindow;

            NavigateToSupplyReportsCommand = new RelayCommand(async _ => GoToSupplyReport());
            NavigateToTasksCommand = new RelayCommand(async _ => GoToTasks());
        }

        private async Task GoToTasks()
        {
            _windowService.ShowWindow<DirectorTaskView>();
            _windowService.CloseWindow(_currentWindow);
        }

        private async Task GoToSupplyReport()
        {
            _windowService.ShowWindow<SupplyReportView>();
            _windowService.CloseWindow(_currentWindow);
        }
    }
}
