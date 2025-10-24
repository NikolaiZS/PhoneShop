using PhoneShop.Controls;
using PhoneShop.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace PhoneShop.ViewModels.Manager
{
    public class WarehouseViewModel : BaseViewModel
    {
        private readonly SupabaseClient _client;
        public ObservableCollection<WarehouseItem> Inventory { get; }

        public WarehouseViewModel()
        {
            _client = new SupabaseClient();
            Inventory = new ObservableCollection<WarehouseItem>();
            LoadInventoryAsync();
        }

        private async void LoadInventoryAsync()
        {
            try
            {
                var result = await _client.GetAllInvenoryHistory();
                var phone = await _client.GetPhoneById(result[0].phone_id);
                var grouped = result
                    .GroupBy(i => i.phone_id)
                    .Select(g => new WarehouseItem
                    {
                        PhoneId = g.Key,
                        TotalQuantity = g.Sum(x => x.new_quantity),
                        LastUpdated = g.Max(x => x.change_date),
                        ModelName = phone.model_name
                    });

                foreach (var item in grouped)
                {
                    Inventory.Add(item);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки склада: {ex.Message}");
            }
        }

        public class WarehouseItem
        {
            public int PhoneId { get; set; }
            public string ModelName { get; set; }
            public int TotalQuantity { get; set; }
            public DateTime LastUpdated { get; set; }
        }
    }
}
