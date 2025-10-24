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
using System.Windows.Media.Imaging;
using Microsoft.Win32;
using System.IO;

namespace PhoneShop.ViewModels.Manager
{
    public class AddNewPhoneViewModel : BaseViewModel
    {
        private readonly SupabaseClient _client;
        private readonly StorageService _storageService;
        public ObservableCollection<BrandsModel> Brands { get; }
        public ObservableCollection<SuppliersModel> Suppliers { get; }
        private string _imagePath;
        public string ImagePath
        {
            get => _imagePath;
            set
            {
                _imagePath = value;
                RaisePropertyChanged();
                ((RelayCommand)SavePhoneCommand).RaiseCanExecuteChanged();
            }
        }
        private BitmapImage _selectedImage;
        public BitmapImage SelectedImage
        {
            get => _selectedImage;
            set
            {
                _selectedImage = value;
                RaisePropertyChanged();
            }
        }

        public BrandsModel _selectedBrand { get; set; }
        public BrandsModel SelectedBrand
        {
            get => _selectedBrand;
            set
            {
                _selectedBrand = value;
                RaisePropertyChanged();
            }
        }
        public SuppliersModel SelectedSupplier { get; set; }
        public string ModelName { get; set; }
        public int ReleaseYear { get; set; }
        public decimal Price { get; set; }
        public string Description { get; set; }
        public string OperatingSystem { get; set; }
        public decimal ScreenSize { get; set; }
        public int RamGb {  get; set; }
        public int StorageGb { get; set; }
        public int BatteryMah { get; set; }
        public string Processor { get; set; }
        public decimal CameraMainMp { get; set; }
        public string Resolution { get; set; }
        public ICommand SelectImageCommand { get; }
        public ICommand SavePhoneCommand { get; }

        public AddNewPhoneViewModel()
        {
            _client = new SupabaseClient();
            _storageService = new StorageService(_client.GetClient(), "phoneimages");
            Brands = new ObservableCollection<BrandsModel>();
            Suppliers = new ObservableCollection<SuppliersModel>();
            LoadDataAsync();

            SelectImageCommand = new RelayCommand(SelectImage);
            SavePhoneCommand = new RelayCommand(SavePhone, CanSavePhone);
        }

        private async void LoadDataAsync()
        {
            try
            {
                var brandsResult = await _client.GetAllBrands();
                var suppliersResult = await _client.GetAllSuppliers();

                foreach (var brand in brandsResult)
                {
                    Brands.Add(brand);
                }

                foreach (var supplier in suppliersResult)
                {
                    Suppliers.Add(supplier);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}");
            }
        }

        private void SelectImage(object? param)
        {
            var openFileDialog = new OpenFileDialog
            {
                Filter = "Изображения (*.png;*.jpg)|*.png;*.jpg|Все файлы (*.*)|*.*"
            };

            if (openFileDialog.ShowDialog() == true)
            {
                ImagePath = openFileDialog.FileName;

                // Загружаем предпросмотр
                using (var fs = new FileStream(ImagePath, FileMode.Open))
                {
                    var bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.StreamSource = fs;
                    bitmap.EndInit();
                    bitmap.Freeze();
                    SelectedImage = bitmap;
                }
            }
        }

        private bool CanSavePhone(object? param)
        {
            return !string.IsNullOrWhiteSpace(ModelName) &&
                   !string.IsNullOrWhiteSpace(Description) &&
                   !string.IsNullOrWhiteSpace(ImagePath);
        }

        private async void SavePhone(object? param)
        {
            if (string.IsNullOrWhiteSpace(ModelName) || string.IsNullOrWhiteSpace(ImagePath))
            {
                MessageBox.Show("Введите модель и выберите изображение.");
                return;
            }

            try
            {
                // Загружаем изображение в Supabase Storage
                var fileName = $"{ModelName.ToLower()}.png";
                var uploadResult = await _storageService.UploadImageAsync(ImagePath, fileName);

                if (!uploadResult)
                {
                    MessageBox.Show("Ошибка загрузки изображения.");
                    return;
                }

                // Сохраняем запись о телефоне в БД
                var newPhone = new PhonesModel
                {
                    model_name = ModelName,
                    brand_id = SelectedBrand.brand_id,
                    description = Description,
                    release_year = ReleaseYear,
                    operating_system = OperatingSystem,
                    screen_size = ScreenSize,
                    resolution = Resolution,
                    ram_gb = RamGb,
                    storage_gb = StorageGb,
                    battery_mah = BatteryMah,
                    processor = Processor,
                    camera_main_mp = CameraMainMp,
                    created_at = DateTime.UtcNow,
                    updated_at = DateTime.UtcNow,
                    price = Price
                };

                await _client.InsertNewPhone(newPhone);
                MessageBox.Show("Телефон и изображение успешно добавлены.");
                Application.Current.Windows.OfType<Window>().SingleOrDefault(w => w.IsActive)?.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}");
            }
        }
    }
}
