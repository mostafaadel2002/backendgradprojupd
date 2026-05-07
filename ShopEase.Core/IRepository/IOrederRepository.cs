using ShopEase.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.IRepository
{
    public interface IOrederRepository
    {
        public  Task<List<Order>> GetUserorderss(Guid userId);

        public Task<List<Order>> GetAllAsyncorder();
    }
}
