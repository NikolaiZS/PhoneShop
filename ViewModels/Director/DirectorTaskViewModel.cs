using PhoneShop.Controls;
using PhoneShop.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Input;

namespace PhoneShop.ViewModels.Director
{
    public class DirectorTaskViewModel : BaseViewModel
    {
        private readonly SupabaseClient _client;
        private readonly int _directorId;

        public ObservableCollection<UsersModel> Managers { get; }
        public ObservableCollection<string> Priorities { get; } = new ObservableCollection<string> { "low", "medium", "high", "urgent" };

        public UsersModel SelectedManager { get; set; }
        public string TaskTitle { get; set; }
        public string TaskDescription { get; set; }
        public DateTime? DueDate { get; set; }
        public string SelectedPriority { get; set; }

        public ICommand SaveTaskCommand { get; }

        public DirectorTaskViewModel()
        {
            _client = new SupabaseClient();
            Managers = new ObservableCollection<UsersModel>();
            LoadManagersAsync();
            SaveTaskCommand = new RelayCommand(SaveTask, CanSaveTask);
        }

        private async void LoadManagersAsync()
        {
            try
            {
                var result = await _client.GetAllManagers();
                foreach (var manager in result)
                {
                    Managers.Add(manager);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки менеджеров: {ex.Message}");
            }
        }

        private bool CanSaveTask(object? param) =>
            SelectedManager != null &&
            !string.IsNullOrWhiteSpace(TaskTitle) &&
            DueDate.HasValue;

        private async void SaveTask(object? param)
        {
            if (SelectedManager == null) return;

            try
            {
                var task = new DirectorTasksModel
                {
                    director_id = CurrentUser.CurrentUserId,
                    manager_id = SelectedManager.user_id,
                    title = TaskTitle,
                    description = TaskDescription,
                    status = "pending",
                    priority = SelectedPriority ?? "medium",
                    due_date = DueDate,
                    created_at = DateTime.Now
                };

                await _client.InsertIntoDirectorTasks(task);
                MessageBox.Show("Задача успешно выставлена.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка выставления задачи: {ex.Message}");
            }
        }
    }
}
