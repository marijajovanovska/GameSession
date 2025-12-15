using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
#pragma warning disable CS8603 // Possible null reference return.

namespace GameSession.Repository.EntityFramework
{
    public class GameSessionRepository<T>(GameSessionDbContext context) : IGameSessionRepository<T> where T : class
    {
        public async Task<T> CreateAsync(T entity)
        {
            await context.Set<T>().AddAsync(entity);

            await context.SaveChangesAsync();

            return entity;
        }

        public async Task DeleteAsync(T entity)
        {
            context.Set<T>().Remove(entity);

            await context.SaveChangesAsync();
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await context.Set<T>().ToListAsync();
        }

        public async Task<T> GetFirstAsync(Expression<Func<T, bool>> predicate)
        {
            return await context.Set<T>().FirstOrDefaultAsync(predicate);
        }

        public async Task<T> UpdateAsync(T entity)
        {
            context.Set<T>().Update(entity);

            await context.SaveChangesAsync();

            return entity;
        }
    }
}
