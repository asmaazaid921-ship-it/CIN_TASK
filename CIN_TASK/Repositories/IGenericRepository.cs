using CIN_TASK.DataAcces;
using Microsoft.EntityFrameworkCore;
using CIN_TASK.DataAccess;

namespace CIN_TASK.Repositories
{
    public interface IGenericRepository<T> where T : class
    {
        Task<IEnumerable<T>> GetAllAsync();
        Task AddAsync(T entity);
        Task SaveAsync();
        Task<T> GetByIdAsync(int id);
        void Delete(T entity);
        void Update(T entity);
      
    }

    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        private readonly ApplicationDbContext _context;
        private readonly DbSet<T> _dbSet;

        public GenericRepository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
        public async Task AddAsync(T entity) => await _dbSet.AddAsync(entity);
        public async Task SaveAsync() => await _context.SaveChangesAsync();

        public async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        public void Delete(T entity) => _dbSet.Remove(entity);
        public void Update(T entity) => _dbSet.Update(entity);
    }
}
