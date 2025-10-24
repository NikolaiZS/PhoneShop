using PhoneShop.Controls;
using System.Configuration;
using System.Data;
using System.Globalization;
using System.Windows;

namespace PhoneShop
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private static SupabaseClient? _supabaseService;


        protected override async void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);
            await InitializeSupabase();
        }
        private async Task InitializeSupabase()
        {
            _supabaseService = new SupabaseClient(); // Создаём экземпляр
            await _supabaseService.InitializeAsync(); // Инициализируем клиент
            var culture = new CultureInfo("ru-RU");
            Thread.CurrentThread.CurrentCulture = culture;
            Thread.CurrentThread.CurrentUICulture = culture;
        }

        public static SupabaseClient SupabaseService => _supabaseService;
    }

}
