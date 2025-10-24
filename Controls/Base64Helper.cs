using System;
using System.IO;

namespace PhoneShop.Controls
{


    public static class Base64Helper
    {
        /// <summary>
        /// Читает файл по указанному пути и возвращает его содержимое в виде Base64-строки.
        /// </summary>
        public static string ImageToBase64(string imagePath)
        {
            // 1) Считываем все байты из файла
            byte[] imageBytes = File.ReadAllBytes(imagePath);

            // 2) Кодируем байты в строку Base64
            string base64String = Convert.ToBase64String(imageBytes);

            return base64String;
        }
    }
}
