using Microsoft.EntityFrameworkCore;
using ShopEase.Core.IRepository;
using ShopEase.Core.Models;
using ShopEase.Infrastructure.DBcontext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace ShopEase.Infrastructure.Repository
{
    public class repository<T> : Irepository<T> where T : class
    {
        public readonly ApplicationDBcontext _context;
        internal DbSet<T> entities;

        public repository(ApplicationDBcontext context)
        {
            _context = context;
            this.entities = _context.Set<T>();
        }

        public async Task<T> AddAsync(T item)
        {
           await entities.AddAsync(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public async  Task<List<T>> GetAllAsync(int pagesize =50 , int pagenumber=1)
        {
            IQueryable<T> res = _context.Set<T>();
            if (pagesize > 0) {

                if (pagesize > 100) {

                    pagesize = 100;
                }
                res = res.Skip(pagesize * (pagenumber - 1)).Take(pagesize);
            }  
            return await res.ToListAsync();
        }

        

        


        public async Task<T> GetBasedOnConditionAsync(Expression<Func<T, bool>>? filter = null)
        {
            IQueryable<T> res = _context.Set<T>();
            if (filter != null)
            {
                res = res.Where(filter);
            }
            return await res.FirstOrDefaultAsync();
           
        }

        public async Task<List<T>> GetBasedOnConditionListAsync(Expression<Func<T, bool>>? filter = null,
           int pagesize = 9, int pagenumber = 1)
        {
            IQueryable<T> res = _context.Set<T>();
            if (filter != null)
            {
                res = res.Where(filter);
            }
            if (pagesize > 0)
            {

                if (pagesize > 100)
                {

                    pagesize = 100;
                }
                res = res.Skip(pagesize * (pagenumber - 1)).Take(pagesize);
            }
            return await res.ToListAsync();

        }



        public async Task<T> RemoveAsync(T item)
        {
            entities.Remove(item);
            await _context.SaveChangesAsync();
            return item;

        }

        public async Task<T> UpdateAsync(T item)
        {
            entities.Update(item);
          await  _context.SaveChangesAsync();
            return item;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await entities.FindAsync(id);
        }


        public async Task<bool> SaveAllAsync()
        {
            // SaveChangesAsync() returns number of rows affected.
            return await _context.SaveChangesAsync() > 0;
        }


        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate)
        {
            return await _context.Set<T>().AnyAsync(predicate);
        }





    }
}
