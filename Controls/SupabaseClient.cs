using PhoneShop.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using PhoneShop.Views;
using static PhoneShop.ViewModels.Customer.CustomerHomeViewModel;
using Supabase.Interfaces;
using System.Collections.ObjectModel;
using System.Diagnostics;
using PhoneShop.ViewModels.Customer;
using System.Windows.Media.Imaging;

namespace PhoneShop.Controls
{
    public class SupabaseClient
    {
        private static Supabase.Client _client;
        private static bool _isInitialized;

        public async Task InitializeAsync()
        {
            if (_isInitialized)
                return;

            const string supabaseUrl = "https://fcicvrowxcxuebuvtyfq.supabase.co";
            const string supabaseKey = "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9.eyJpc3MiOiJzdXBhYmFzZSIsInJlZiI6ImZjaWN2cm93eGN4dWVidXZ0eWZxIiwicm9sZSI6ImFub24iLCJpYXQiOjE3NDU1Mzk4NzEsImV4cCI6MjA2MTExNTg3MX0.sRDHjoUHbn0lIBH4-_q3rOVZo5e0fOu3ZMuA2YNJH7o";

            if (string.IsNullOrWhiteSpace(supabaseUrl) || string.IsNullOrWhiteSpace(supabaseKey))
            {
                throw new InvalidOperationException("Supabase URL или API ключ не заданы.");
            }

            _client = new Supabase.Client(supabaseUrl, supabaseKey);
            await _client.InitializeAsync();

            _isInitialized = true; // Отметить как инициализированный
        }

        public Supabase.Client GetClient()
        {
            if (!_isInitialized || _client == null)
            {
                throw new InvalidOperationException("Supabase клиент не инициализирован.");
            }

            return _client;
        }

        public async Task<UsersModel> AddNewUserAsync(
            string username,
            string email,
            string password,
            string fullName = null,
            string phoneNumber = null,
            string address = null,
            string role = "customer"   // по умолчанию «customer»
        )
        {
            // 1) Инициализируем клиента
            await InitializeAsync();
            var client = GetClient();

            // 2) Создаем модель
            var newUser = new UsersModel
            {
                username = username,
                email = email,
                password_hash = BCrypt.Net.BCrypt.HashPassword(password),
                full_name = fullName,
                phone_number = phoneNumber,
                address = address,
                is_active = true,
                role = role
                // created_at будет установлен DEFAULT CURRENT_TIMESTAMP
            };
            Debug.WriteLine($"!!!!PASSWORD HASH: {newUser.password_hash}");
            // 3) Вставляем в таблицу
            var query = client.From<UsersModel>();
            var response = await query.Insert(newUser);

            if (response.Models.Count == 0)
                throw new InvalidOperationException("Не удалось добавить пользователя в таблицу.");

            // 4) Возвращаем вставленную запись (сгенерированный user_id, created_at и т.д.)
            return response.Models[0];
        }

        public async Task<UsersModel?> AuthenticateUserAsync(string username, string password)
        {
            await InitializeAsync();
            var client = GetClient();

            try
            {
                // Поиск пользователя
                var query = client.From<UsersModel>().Where(u => u.username == username).Limit(1);
                var result = await query.Get();
                var user = result.Models.FirstOrDefault();
                if (user == null)
                    throw new InvalidOperationException("Пользователь с таким логином не найден.");
                Debug.WriteLine($"!!!!REAL PASSWORD: {password}");
                Debug.WriteLine($"!!!!HASH: {user.password_hash}");
                // Проверка пароля
                if (!BCrypt.Net.BCrypt.Verify(password, user.password_hash))
                    throw new InvalidOperationException("Неверный пароль.");
                    
                CurrentUser.CurrentUserId = user.user_id;
                return user;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// Открывает стартовое окно в зависимости от роли пользователя.
        /// </summary>
        public void NavigateToHome(UsersModel user)
        {
            if (user == null)
                throw new ArgumentNullException(nameof(user));

            Window homeWindow;
            switch (user.role?.ToLower())
            {
                case "admin":
                    homeWindow = new Views.Admin.AdminHomeView();
                    break;
                case "manager":
                    homeWindow = new Views.Manager.ManagerHomeView();
                    break;
                case "director":
                    homeWindow = new Views.Director.DirectorHomeView();
                    break;
                default:
                    homeWindow = new Views.Customer.CustomerHomeView();
                    break;
            }

            homeWindow.Show();
        }

        public async Task LoadPhonesAsync(ObservableCollection<PhoneCardViewModel> Phones)
        {
            try
            {
                await InitializeAsync();
                var client = GetClient();
                StorageService _storageService = new StorageService(client, "phoneimages");
                Phones.Clear();
                var result = await client.From<PhonesModel>().Get();
                foreach (var phone in result.Models)
                {
                    var fileName = phone.model_name + ".png";
                    var image = await _storageService.GetBitmapImageAsync(fileName.ToLower());

                    Phones.Add(new PhoneCardViewModel
                    {
                        PhoneId = phone.phone_id,
                        ModelName = phone.model_name,
                        OperatingSystem = phone.operating_system,
                        ReleaseYear = phone.release_year,
                        ScreenSize = phone.screen_size,
                        RamGb = phone.ram_gb,
                        StorageGb = phone.storage_gb,
                        BatteryMah = phone.battery_mah,
                        Processor = phone.processor,
                        CameraMainMp = phone.camera_main_mp,
                        Description = phone.description,
                        Image = image,
                        Price = phone.price
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки телефонов: {ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        public async Task<BitmapImage?> LoadImage(string modelName)
        {
            try
            {
                await InitializeAsync();
                var client = GetClient();
                StorageService _storageService = new StorageService(client, "phoneimages");
                Debug.WriteLine(modelName.ToLower());
                var image = await _storageService.GetBitmapImageAsync($"{modelName.ToLower()}.png");
                return image;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки изображения: {ex.Message}");
                return null;
            }
        }

        public async Task<PhonesModel?> GetPhoneDetails(int phone_id)
        {
            try
            {
                await InitializeAsync();
                var client = GetClient();
                var result = await client.From<PhonesModel>()
                    .Where(c => c.phone_id == phone_id)
                    .Get();
                return result.Model;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при загрузке деталей телефона: {ex.Message}");
                return null;
            }
        }

        public async Task<CartModel> GetCartByUserId(int userId)
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<CartModel>()
                .Where(c => c.user_id == userId)
                .Get();
            return result.Model;
        }

        public async Task<List<CartItemsModel>> GetCartItems(int cartId)
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<CartItemsModel>()
                .Where(ci => ci.cart_id == cartId)
                .Get();
            return result.Models;
        }

        public async Task UpdateCartItem(CartItemsModel item)
        {
            await InitializeAsync();
            var client = GetClient();
            await client.From<CartItemsModel>()
                .Where(ci => ci.cart_item_id == item.cart_item_id)
                .Update(item);
        }

        public async Task DeleteCartItem(int cartItemId)
        {
            await InitializeAsync();
            var client = GetClient();
            await client.From<CartItemsModel>()
                .Where(ci => ci.cart_item_id == cartItemId)
                .Delete();
        }

        public async Task<List<UsersModel>> GetAllUsersAsync()
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<UsersModel>().Get();
            return result.Models;
        }

        public async Task DeleteUserAsync(int userId)
        {
            await InitializeAsync();
            var client = GetClient();
            await client.From<UsersModel>().Where(u => u.user_id == userId).Delete();
        }

        public async Task UpdateUserRoleAsync(int userId, string role)
        {
            await InitializeAsync();
            var client = GetClient();
            var user = new UsersModel { role = role };
            await client.From<UsersModel>().Where(u => u.user_id == userId).Update(user);
        }

        public async Task UpdateUserAsync(int userId, UsersModel updatedUser)
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<UsersModel>()
                .Where(u => u.user_id == userId)
                .Set(u => u.username, updatedUser.username)
                .Set(u => u.password_hash, updatedUser.password_hash)
                .Set(u => u.role, updatedUser.role)
                .Set(u => u.email, updatedUser.email)
                .Update();
        }

        public async Task<List<OrdersModel>> GetAllOrders()
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<OrdersModel>().Get();
            return result.Models;
        }

        public async Task<List<PhonesModel>> GetAllPhones()
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<PhonesModel>().Get();
            return result.Models;
        }

        public async Task<List<SuppliersModel>> GetAllSuppliers()
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<SuppliersModel>().Get();
            return result.Models;
        }

        public async Task<List<SuppliesModel>> GetAllSupplies()
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<SuppliesModel>().Get();
            return result.Models;
        }

        public async Task<int> InsertIntoSupplies(SuppliesModel supply)
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<SuppliesModel>().Insert(supply);
            return result.Model.supply_id;
        }

        public async Task InsertIntoSupplyItems(SupplyItemsModel supplyItem)
        {
            await InitializeAsync();
            var client = GetClient();
            await client.From<SupplyItemsModel>().Insert(supplyItem);
        }

        public async Task<List<DirectorTasksModel>> GetTasksForManager(int manager_id)
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<DirectorTasksModel>()
                .Where(m => m.manager_id == manager_id)
                .Get();
            return result.Models;
        }

        public async Task UpdateTask(DirectorTasksModel task)
        {
            await InitializeAsync();
            var client = GetClient();
            await client.From<DirectorTasksModel>()
                .Where(t => t.task_id == task.task_id)
                .Update(task);
        }

        public async Task<List<InventoryHistoryModel>> GetAllInvenoryHistory()
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<InventoryHistoryModel>().Get();
            return result.Models;
        }

        public async Task<List<BrandsModel>> GetAllBrands()
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<BrandsModel>().Get();
            return result.Models;
        }

        public async Task InsertNewPhone(PhonesModel phone)
        {
            await InitializeAsync();
            var client = GetClient();
            await client.From<PhonesModel>().Insert(phone);
        }

        public async Task<PhonesModel> GetPhoneById(int phoneId)
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<PhonesModel>()
                .Where(p => p.phone_id == phoneId)
                .Get();
            return result.Model;
        }

        public async Task<List<UsersModel>> GetAllManagers()
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<UsersModel>()
                .Where(u => u.role == "manager")
                .Get();
            return result.Models;
        }

        public async Task InsertIntoDirectorTasks(DirectorTasksModel task)
        {
            await InitializeAsync();
            var client = GetClient();
            await client.From<DirectorTasksModel>().Insert(task);
        }

        public async Task<List<DirectorTasksModel>> GetAllDirectorTasks()
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<DirectorTasksModel>().Get();
            return result.Models;
        }

        public async Task<List<SupplyItemsModel>> GetAllSupplyItems()
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<SupplyItemsModel>().Get();
            return result.Models;
        }

        public async Task<OrdersModel> CreateOrderAsync(OrdersModel order)
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<OrdersModel>().Insert(order);
            return result.Models.FirstOrDefault();
        }

        public async Task<OrderItemsModel> CreateOrderItemAsync(OrderItemsModel orderItem)
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<OrderItemsModel>().Insert(orderItem);
            return result.Models.FirstOrDefault();
        }

        public async Task<UsersModel> GetUserByIdAsync(int userId)
        {
            await InitializeAsync();
            var client = GetClient();
            var result = await client.From<UsersModel>().Where(u => u.user_id == userId).Get();
            return result.Models.FirstOrDefault();
        }
    }
}
