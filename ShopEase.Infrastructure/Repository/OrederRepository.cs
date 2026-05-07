using Microsoft.EntityFrameworkCore;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models;
using ShopEase.Infrastructure.DBcontext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;


namespace ShopEase.Infrastructure.Repository
{
    public class OrederRepository : IOrederRepository
    {
        public ApplicationDBcontext dbcontext { get; set; }

        public OrederRepository(ApplicationDBcontext dbcontext)
        {
            this.dbcontext = dbcontext;
        }

        public async Task<List<Order>> GetUserorderss(Guid userId)
        {   
            return await dbcontext.Orders.Include(x => x.OrderItems).
                Where(l => l.UserId == userId).ToListAsync();
        }

        public async Task<List<Order>> GetAllAsyncorder()
        {

            return await dbcontext.Orders
                .Include(o => o.OrderItems)
                .ToListAsync();
        }

    }
}
