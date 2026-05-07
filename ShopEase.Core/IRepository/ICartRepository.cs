using ShopEase.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.IRepository
{
    public interface ICartRepository
    {
        public  Task<bool> DeleteCartAsync(string Key);

        public  Task<Cartt?> GetCartAsync(string Key);

        public  Task<Cartt?> SetCartAsync(Cartt cart, string Key);
    }
}
