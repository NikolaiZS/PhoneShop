using System;
using System.Threading.Tasks;
using Supabase;
using PhoneShop.Models;
using System.Windows;
using Supabase.Postgrest;
using System.Diagnostics;

namespace PhoneShop.Controls
{
    public class CartService
    {
        private readonly SupabaseClient _supabaseClient;
        private static Supabase.Client _client;

        public CartService(SupabaseClient supabaseClient)
        {
            _supabaseClient = supabaseClient;
        }

        // Получить или создать корзину для пользователя
        public async Task<CartModel> GetOrCreateCartForUserAsync(int userId)
        {
            try
            {
                var client = _supabaseClient.GetClient();
                // Поиск существующей корзины (последняя по дате создания)
                var result = await client
                    .From<CartModel>()
                    .Where(c => c.user_id == userId)
                    .Order("created_at", Constants.Ordering.Descending)
                    .Limit(1)
                    .Get();

                if (result.Models.Count > 0)
                    return result.Models[0];

                // Создание новой корзины
                var newCart = new CartModel
                {
                    user_id = userId,
                    created_at = DateTime.Now,
                    updated_at = DateTime.Now
                };
                var response = await client.From<CartModel>().Insert(newCart);
                return response.Models.FirstOrDefault();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка работы с корзиной: {ex.Message}");
                return null;
            }
        }

        // Добавить товар в корзину
        public async Task<bool> AddItemToCartAsync(int cartId, int phoneId, int quantity = 1)
        {
            try
            {
                var client = _supabaseClient.GetClient();
                if(client == null)
                {
                    MessageBox.Show("clent null");
                    return false;
                }
                var newItem = new CartItemsModel
                {
                    cart_id = cartId,
                    quantity = quantity,
                    added_at = DateTime.Now,
                    phone_id = phoneId
                };
                var response = await client.From<CartItemsModel>().Insert(newItem);
                if(response.Models.Count > 0)
                {
                    return true;
                }
                else
                {
                    MessageBox.Show($"Ошибка {response.ResponseMessage.RequestMessage.Content.ToString()}");
                }
                return response.Models.Count > 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка добавления товара в корзину: {ex.Message}, Детали {ex.StackTrace}");
                return false;
            }
        }
    }
}