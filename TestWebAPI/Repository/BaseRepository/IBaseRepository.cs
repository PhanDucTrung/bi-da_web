using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestWebAPI.Models;
using TestWebAPI.ViewModels;

namespace TestWebAPI.Repository.IBaseRepository
{
    public interface IBaseRepository<T> 
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task<T?> GetByIdAsync(int id);
        Task<T?> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
    }

    public class BaseRepository<T> : IBaseRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> table;
        public BaseRepository(ApplicationDbContext context)
        {
            _context = context;
            table =  _context.Set<T>();
        }

        public async Task<T?> AddAsync(T entity)
        {
          
                 _context.Add(entity);
              await  _context.SaveChangesAsync();
                return entity;
    
        }

        public async Task DeleteAsync(T entity)
        {
            table.Remove(entity);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            var data = await table.ToListAsync();
            return data;
        }

        public async Task<T?> GetByIdAsync(int id)
        {
            var record = await table.FindAsync(id);
            return record;
        }

      

        public async Task UpdateAsync(T entity)
        {
            table.Update(entity);
            await _context.SaveChangesAsync();
        }

    }
}
