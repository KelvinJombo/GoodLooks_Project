using System.Linq.Expressions;

namespace Catalog.Application.Interfaces.IGenericRepository
{
    public interface IGenericRepository<T> where T : class
    {
        Task<T> GetByIdAsync(string id, CancellationToken cancellationToken = default);
        Task<List<T>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<List<T>> FindAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);
        Task AddAsync(T entity, CancellationToken cancellationToken = default);
        void Update(T entity);
        void DeleteAsync(T entity); 
        
        Task SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<T> FindSingleAsync(Expression<Func<T, bool>> expression, CancellationToken cancellationToken = default);
    }


}
