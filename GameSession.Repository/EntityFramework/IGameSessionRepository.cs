using System.Linq.Expressions;

namespace GameSession.Repository.EntityFramework
{
    public interface IGameSessionRepository<T> where T : class
    {
        Task<T> CreateAsync(T entity);
        
        Task DeleteAsync(T entity);

        Task<List<T>> GetAllAsync();

        Task<T> GetFirstAsync(Expression<Func<T, bool>> predicate);

        Task<T> UpdateAsync(T entity);
    }
}
