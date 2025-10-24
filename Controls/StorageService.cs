using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Media.Imaging;
using Supabase;
using Supabase.Storage;
using FileOptions = Supabase.Storage.FileOptions;

namespace PhoneShop.Controls
{
    public class StorageService
    {
        private readonly Supabase.Client _client;
        private readonly string _bucketName;

        public StorageService(Supabase.Client client, string bucketName)
        {
            _client = client ?? throw new ArgumentNullException(nameof(client));
            _bucketName = bucketName ?? throw new ArgumentNullException(nameof(bucketName));
        }

        /// <summary>
        /// Загрузка изображения из локального файла в указанный путь в бакете.
        /// </summary>
        public async Task<bool> UploadImageAsync(string localFilePath, string destinationPath, bool upsert = true)
        {
            if (string.IsNullOrEmpty(localFilePath) || !File.Exists(localFilePath))
                throw new ArgumentException("Локальный файл не найден.", nameof(localFilePath));

            var fileOptions = new FileOptions
            {
                CacheControl = "3600",
                Upsert = upsert
            };

            var fileObject = await Application.Current.Dispatcher.Invoke(async () =>
            {
                return await _client.Storage
                    .From(_bucketName)
                    .Upload(localFilePath, destinationPath, fileOptions);
            });

            return fileObject != null;
        }

        /// <summary>
        /// Скачивание изображения из бакета по заданному пути.
        /// </summary>
        public async Task<byte[]> DownloadImageAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("Путь к файлу не задан.", nameof(filePath));

            // Явно указываем transformOptions как null, а также onProgress null, чтобы избежать неоднозначности
            return await _client.Storage
                .From(_bucketName)
                .Download(filePath, transformOptions: null, onProgress: null);
        }

        /// <summary>
        /// Получение публичной ссылки на файл (для публичного бакета).
        /// </summary>
        public string GetPublicUrl(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("Путь к файлу не задан.", nameof(filePath));

            // Передаем null в transformOptions
            return _client.Storage
                .From(_bucketName)
                .GetPublicUrl(filePath, transformOptions: null);
        }

        /// <summary>
        /// Удаление файла из бакета.
        /// </summary>
        public async Task<bool> DeleteImageAsync(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                throw new ArgumentException("Путь к файлу не задан.", nameof(filePath));

            var result = await _client.Storage
                .From(_bucketName)
                .Remove(new List<string> { filePath });

            return result != null && result.Count > 0;
        }

        /// <summary>
        /// Получение изображения как BitmapImage для отображения в WPF.
        /// </summary>
        public async Task<BitmapImage> GetBitmapImageAsync(string filePath)
        {
            var imageBytes = await DownloadImageAsync(filePath);
            if (imageBytes == null)
                return null;

            var bitmap = new BitmapImage();
            using (var ms = new MemoryStream(imageBytes))
            {
                bitmap.BeginInit();
                bitmap.CacheOption = BitmapCacheOption.OnLoad;
                bitmap.StreamSource = ms;
                bitmap.EndInit();
                bitmap.Freeze();
            }

            return bitmap;
        }
    }
}
