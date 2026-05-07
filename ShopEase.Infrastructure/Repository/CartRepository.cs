using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models;
using StackExchange.Redis;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace ShopEase.Infrastructure.Repository
{
    public class CartRepository(IConnectionMultiplexer redis) : ICartRepository
    {
        private readonly IDatabase _database =redis.GetDatabase();

        public async Task<bool> DeleteCartAsync(string Key) {
             return await _database.KeyDeleteAsync(Key);
        
        }

        public async Task<Cartt?> GetCartAsync(string Key)
        {
            var data = await _database.StringGetAsync(Key);
            return data.IsNullOrEmpty? null  : JsonSerializer.Deserialize<Cartt>(data!);


        }

        public async Task<Cartt?> SetCartAsync(Cartt cart, string Key)
        {
            if (string.IsNullOrWhiteSpace(Key)) return null;

            // 1) هات الكارت الحالي (أو أنشئ واحد جديد)
            var current = await GetCartAsync(Key)
                         ?? new Cartt { Id = Key, CartItems = new List<CartItems>() };

            // 2) دمج العناصر
            foreach (var item in cart.CartItems)
            {
                var existing = current.CartItems.FirstOrDefault(x => x.ProductId == item.ProductId);

                if (existing is null)
                {
                    // إضافة جديدة (نضمن كمية موجبة)
                    if (item.Quantity > 0)
                        current.CartItems.Add(new CartItems
                        {
                            ProductId = item.ProductId,
                            ProductName = item.ProductName,
                            Price = item.Price,
                            Quantity = 1,
                            PictureUrl = item.PictureUrl
                        });
                }
                else
                {
                    // تحديث كمية لو موجود
                    existing.Quantity += item.Quantity;

                    // احذف لو بقت ≤ 0
                    if (existing.Quantity <= 0)
                        current.CartItems.Remove(existing);
                }
            }
       
            var ok = await _database.StringSetAsync(
                current.Id,
                JsonSerializer.Serialize(current),
                TimeSpan.FromDays(30)); // refresh TTL

            return ok ? current : null;



        }
    }
}
