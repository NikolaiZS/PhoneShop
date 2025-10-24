using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using System.Windows.Input;
using PhoneShop.Models;
using Supabase;
using System.Windows;
using PhoneShop.Controls;
using System.Diagnostics;
using Supabase.Interfaces;

namespace PhoneShop.ViewModels.Customer
{
    public class CustomerHomeViewModel : BaseViewModel
    {
        private SupabaseClient supabaseClient = new SupabaseClient();
        private StorageService _storageService;
        private const string BucketName = "phoneimages";
        private readonly IWindowService _windowService;
        private readonly Window _currentWindow;
        private readonly CartService _cartService;

        public ObservableCollection<PhoneCardViewModel> Phones { get; } = new();
        public ICommand RefreshCommand { get; }
        public ICommand OpenCartCommand { get; }
        public ICommand AddToCartCommand { get; }

        public CustomerHomeViewModel(IWindowService windowService, Window currentWindow)
        {
            supabaseClient.GetClient();
            _windowService = windowService;
            _currentWindow = currentWindow;
            _cartService = new CartService(supabaseClient);

            supabaseClient.LoadPhonesAsync(Phones);
            RefreshCommand = new RelayCommand(async _ => await supabaseClient.LoadPhonesAsync(Phones));
            OpenCartCommand = new RelayCommand(async _ => await GoToCart());
            AddToCartCommand = new RelayCommand(async parameter => await HandleAddToCart(parameter));
        }

        private async Task GoToCart()
        {
            _windowService.ShowWindow<Views.Customer.CartView>();
            _windowService.CloseWindow(_currentWindow);
        }

        private async Task HandleAddToCart(object parameter)
        {
            if (parameter is PhoneCardViewModel phone)
            {
                try
                {
                    // Получить или создать корзину
                    var cart = await _cartService.GetOrCreateCartForUserAsync(CurrentUser.CurrentUserId);
                    if (cart == null)
                        throw new Exception("Не удалось создать корзину.");

                    // Добавить товар в корзину
                    bool success = await _cartService.AddItemToCartAsync(cart.cart_id, phone.PhoneId);
                    if (success)
                        MessageBox.Show($"Телефон \"{phone.ModelName}\" добавлен в корзину!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка: {ex.Message}");
                }
            }
            else
            {
                MessageBox.Show("err");
            }
        }

        public class PhoneCardViewModel : BaseViewModel
        {
            public int PhoneId { get; set; }
            public string ModelName { get; set; }
            public string OperatingSystem { get; set; }
            public int ReleaseYear { get; set; }
            public decimal ScreenSize { get; set; }
            public int RamGb { get; set; }
            public int StorageGb { get; set; }
            public int BatteryMah { get; set; }
            public string Processor { get; set; }
            public decimal CameraMainMp { get; set; }
            public string Description { get; set; }
            public System.Windows.Media.Imaging.BitmapImage Image { get; set; }
            public decimal Price { get; set; }
        }
    }
}
