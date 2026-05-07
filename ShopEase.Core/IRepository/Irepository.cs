using Microsoft.EntityFrameworkCore.Update.Internal;
using ShopEase.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Core.IRepository
{
    public interface Irepository<T> where T : class
    {
       // Task<T> GetByIdAsync(int id);
        Task<List<T>> GetAllAsync(int pagesize = 50, int pagenumber = 1);
        Task<T> GetBasedOnConditionAsync(Expression<Func<T, bool>>? filter = null);

        Task<T> AddAsync(T item);
        Task<T> RemoveAsync(T item);
        Task<T> UpdateAsync(T item);

          Task<T> GetByIdAsync(int id);

        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate);


        Task<List<T>> GetBasedOnConditionListAsync(Expression<Func<T, bool>>? filter = null, int pagesize = 9, int pagenumber = 1);

          Task<bool> SaveAllAsync();

    }

}
