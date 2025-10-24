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
    public class SuppliesViewModel : BaseViewModel
    {
        private readonly SupabaseClient _client;
        public ObservableCollection<SuppliesWithPhone> SuppliesWPhone;
        public ObservableCollection<SuppliesModel> Supplies { get; set; }
        public ObservableCollection<PhonesModel> Phones { get; set; }
        public ObservableCollection<SuppliersModel> Suppliers { get; set; }

        public PhonesModel SelectedPhone { get; set; }
        public SuppliersModel SelectedSupplier { get; set; }
        public int Quantity { get; set; }

        public ICommand AddSupplyCommand { get; }

        public SuppliesViewModel()
        {
            _client = new SupabaseClient();
            SuppliesWPhone = new ObservableCollection<SuppliesWithPhone>();
            Supplies = new ObservableCollection<SuppliesModel>();
            Phones = new ObservableCollection<PhonesModel>();
            Suppliers = new ObservableCollection<SuppliersModel>();

            LoadDataAsync();

            AddSupplyCommand = new RelayCommand(AddSupply);
        }

        private async void LoadDataAsync()
        {
            try
            {
                var phonesResult = await _client.GetAllPhones();
                var suppliersResult = await _client.GetAllSuppliers();
                var suppliesResult = await _client.GetAllSupplies();

                foreach (var phone in phonesResult) Phones.Add(phone);
                foreach (var supplier in suppliersResult) Suppliers.Add(supplier);
                foreach (var supply in suppliesResult) Supplies.Add(supply);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private async void AddSupply(object? param)
        {
            if (SelectedPhone == null || SelectedSupplier == null || Quantity <= 0) return;

            try
            {
                var supply = new SuppliesModel
                {
                    supplier_id = SelectedSupplier.supplier_id,
                    supply_date = DateTime.Now,
                    status = "delivered",
                    total_cost = SelectedPhone.price * Quantity,
                    manager_id = CurrentUser.CurrentUserId
                };

                var supplyId = await _client.InsertIntoSupplies(supply);
                Supplies.Add(supply);

                var supplyItem = new SupplyItemsModel
                {
                    supply_id = supplyId,
                    phone_id = SelectedPhone.phone_id,
                    quantity = Quantity,
                    unit_cost = SelectedPhone.price,
                    total_cost = Quantity * SelectedPhone.price,
                    quality_check = "passed"
                };

                await _client.InsertIntoSupplyItems(supplyItem);
                MessageBox.Show("Поставка успешно добавлена");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления поставки: {ex.Message}");
            }
        }
    }

    public class SuppliesWithPhone
    {
        public string model_name { get; set; }
        public int quantity { get; set; }
        public string supplier { get; set; }
        public DateTime supply_date { get; set; }
    }
}
