using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using System.Windows;
using PhoneShop.ViewModels.Customer;
using System.Collections.ObjectModel;
using PhoneShop.Controls;
using PhoneShop.Models;
using System.Diagnostics;
using System.ComponentModel;
using System.IO;

namespace PhoneShop.ViewModels.Customer
{
    public class CartViewModel : BaseViewModel
    {
        private readonly IWindowService _windowService;
        private readonly Window _currentWindow;
        private readonly SupabaseClient _client;
        private ObservableCollection<CartItemViewModel> _cartItems;
        public ObservableCollection<CartItemViewModel> CartItems
        {
            get => _cartItems;
            set
            {
                _cartItems = value;
                RaisePropertyChanged();
            }
        }

        public ICommand OpenCatalogCommand { get; }
        public ICommand CheckoutCommand { get; }

        private decimal _grandTotal;

        public decimal GrandTotal
        {
            get => _grandTotal;
            private set
            {
                if(_grandTotal != value)
                {
                    _grandTotal = value;
                    RaisePropertyChanged();
                }
            }
        }

        public CartViewModel(IWindowService windowService, Window currentWindow)
        {
            _windowService = windowService;
            _currentWindow = currentWindow;

            OpenCatalogCommand = new RelayCommand(async _ => await GoToCatalog());
            CheckoutCommand = new RelayCommand(async _ => await CheckoutAsync());

            CartItems = new ObservableCollection<CartItemViewModel>();
            CartItems.CollectionChanged += OnCartItemsCollectionChanged;
            _client = new SupabaseClient();
            LoadCartAsync();
        }

        private async Task CheckoutAsync()
        {
            if (CartItems.Count == 0)
            {
                MessageBox.Show("В корзине нет товаров.");
                return;
            }

            try
            {
                // Получаем данные пользователя
                var userId = CurrentUser.CurrentUserId;
                var user = await _client.GetUserByIdAsync(userId);

                if (user == null)
                {
                    MessageBox.Show("Не удалось получить данные пользователя.");
                    return;
                }

                // Создаем заказ
                var order = new OrdersModel
                {
                    user_id = userId,
                    order_date = DateTime.Now,
                    total_amount = CartItems.Sum(item => item.TotalPrice),
                    status = "pending",
                    shipping_address = user.address,
                    billing_address = user.address,
                    payment_method = "Оплата при получении",
                    notes = "Заказ оформлен через WPF-приложение"
                };

                var insertedOrder = await _client.CreateOrderAsync(order);
                if (insertedOrder == null)
                {
                    MessageBox.Show("Не удалось создать заказ.");
                    return;
                }

                // Создаем позиции заказа
                foreach (var cartItem in CartItems)
                {
                    var orderItem = new OrderItemsModel
                    {
                        order_id = insertedOrder.order_id,
                        phone_id = cartItem.PhoneId,
                        quantity = cartItem.Quantity,
                        unit_price = cartItem.UnitPrice,
                        discount_amount = 0
                    };

                    await _client.CreateOrderItemAsync(orderItem);
                }

                // Запускаем Python-скрипт
                await RunPythonScript(user.full_name, user.address, user.email);

                // Очищаем корзину
                CartItems.Clear();
                MessageBox.Show("Заказ успешно оформлен!");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка оформления заказа: {ex.Message}");
            }
        }

        private async Task RunPythonScript(string fullName, string address, string email)
        {
            try
            {
                var scriptPath = @"C:\Users\Fear\Desktop\PhoneShop\PhoneShop\Resources\main.py";
                string arguments = $"{fullName} {address.Replace(" ","")} {email}";
                Debug.WriteLine($"agrs - - - - {arguments} , address.Trim - {address.Replace(" ","")}");

                if (!File.Exists(scriptPath))
                {
                    MessageBox.Show("Python-скрипт не найден.");
                    return;
                }

                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "python",
                    Arguments = $"{scriptPath} {arguments}",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using (Process process = Process.Start(psi))
                {
                    process.WaitForExit();
                    string output = process.StandardOutput.ReadToEnd();
                    Debug.WriteLine($"Результат запуска скрипта: {output}");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка запуска скрипта: {ex.Message}");
            }
        }

        private void OnCartItemsCollectionChanged(object? sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            if (e.NewItems != null)
            {
                foreach (CartItemViewModel item in e.NewItems)
                {
                    item.PropertyChanged += OnCartItemPropertyChanged;
                }
            }

            if (e.OldItems != null)
            {
                foreach (CartItemViewModel item in e.OldItems)
                {
                    item.PropertyChanged -= OnCartItemPropertyChanged;
                }
            }

            RecalculateGrandTotal();
        }

        private void OnCartItemPropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(CartItemViewModel.TotalPrice))
            {
                RecalculateGrandTotal();
            }
        }

        private void RecalculateGrandTotal()
        {
            GrandTotal = CartItems.Sum(item => item.TotalPrice);
        }

        public async void LoadCartAsync()
        {
            try
            {
                CartItems.Clear();
                await _client.InitializeAsync();
                var userId = CurrentUser.CurrentUserId;

                // Получаем корзину пользователя
                var cart = await _client.GetCartByUserId(userId);
                if (cart == null) return;

                // Получаем элементы корзины
                var cartItems = await _client.GetCartItems(cart.cart_id);

                // Преобразуем в CartItemViewModel
                foreach (var item in cartItems)
                {
                    var viewModel = new CartItemViewModel(item, this);
                    Application.Current.Dispatcher.Invoke(() =>
                    {
                        CartItems.Add(viewModel);
                        Debug.WriteLine($"{viewModel.PhoneId} , {viewModel.ModelName} , {viewModel.UnitPrice}");
                    });
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки корзины: {ex.Message}");
            }
        }

        private async Task GoToCatalog()
        {
            _windowService.ShowWindow<Views.Customer.CustomerHomeView>();
            _windowService.CloseWindow(_currentWindow);
        }
    }

    public class CartItemViewModel : BaseViewModel
    {
        public int PhoneId => _cartItemModel.phone_id;
        private int _quantity;
        public int Quantity
        {
            get => _quantity;
            set
            {
                if (_quantity != value && value > 0)
                {
                    _quantity = value;
                    RaisePropertyChanged();
                    RaisePropertyChanged(nameof(TotalPrice));
                    SaveQuantityAsync();
                }
            }
        }
        

        public string ModelName { get; set; }
        public decimal UnitPrice { get; set; }
        public BitmapImage Image { get; set; }
        public decimal TotalPrice => UnitPrice * Quantity;

        public ICommand IncreaseQuantityCommand { get; }
        public ICommand DecreaseQuantityCommand { get; }
        public ICommand RemoveCommand { get; }

        private SupabaseClient _client = new SupabaseClient();

        public CartItemsModel _cartItemModel;

        private PhonesModel _phoneDetails;

        private readonly CartViewModel _cartViewModel;

        public CartItemViewModel(CartItemsModel cartItemModel, CartViewModel cartViewModel)
        {
            _cartViewModel = cartViewModel;
            _cartItemModel = cartItemModel;
            Quantity = cartItemModel.quantity;
            _client.GetClient();

            // Инициализация команд
            IncreaseQuantityCommand = new RelayCommand(_ => Quantity++);
            DecreaseQuantityCommand = new RelayCommand(_ => Quantity--);
            RemoveCommand = new RelayCommand(OnRemove);

            // Получение данных о товаре
            LoadPhoneDetails(_cartItemModel.phone_id);
        }

        private async void OnRemove(object? param)
        {
            try
            {
                await _client.DeleteCartItem(_cartItemModel.cart_item_id);
                _cartViewModel.LoadCartAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка удаления товара: {ex.Message}");
            }
        }

        private async void LoadPhoneDetails(int phoneId)
        {
            var supabaseClient = new SupabaseClient();
            _phoneDetails = await supabaseClient.GetPhoneDetails(phoneId);

            if (_phoneDetails != null)
            {
                ModelName = _phoneDetails.model_name;
                UnitPrice = _phoneDetails.price;
                Image = await _client.LoadImage(_phoneDetails.model_name);
                RaisePropertyChanged(nameof(ModelName));
                RaisePropertyChanged(nameof(UnitPrice));
                RaisePropertyChanged(nameof(Image));
                RaisePropertyChanged(nameof(TotalPrice));
            }
        }

        private async void SaveQuantityAsync()
        {
            var client = new SupabaseClient();
            _cartItemModel.quantity = Quantity;
            await client.UpdateCartItem(_cartItemModel);
        }
    }
}
