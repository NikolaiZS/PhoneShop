using PhoneShop.Controls;
using PhoneShop.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows;

namespace PhoneShop.ViewModels.Manager
{
    public class TasksViewModel : BaseViewModel
    {
        private readonly SupabaseClient _client;
        public ObservableCollection<DirectorTasksModel> Tasks { get; }

        public ICommand RefreshTasksCommand { get; }
        public ICommand MarkAsCompletedCommand { get; }

        public TasksViewModel()
        {
            _client = new SupabaseClient();
            Tasks = new ObservableCollection<DirectorTasksModel>();
            LoadTasksAsync();

            RefreshTasksCommand = new RelayCommand(RefreshTasks);
            MarkAsCompletedCommand = new RelayCommand(CompleteTask);
        }

        private async void LoadTasksAsync()
        {
            try
            {
                var managerId = CurrentUser.CurrentUserId;
                var result = await _client.GetTasksForManager(managerId);

                foreach (var task in result)
                {
                    Tasks.Add(task);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки задач: {ex.Message}");
            }
        }

        private async void RefreshTasks(object? param)
        {
            Tasks.Clear();
            LoadTasksAsync();
        }

        private async void CompleteTask(object? param)
        {
            var task = param as DirectorTasksModel;
            if (task == null) return;

            task.status = "completed";
            task.completed_at = DateTime.Now;

            try
            {
                await _client.UpdateTask(task);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка обновления задачи: {ex.Message}");
            }
        }
    }
}
