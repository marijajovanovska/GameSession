using GameSession.Repository.Entities;
using Microsoft.EntityFrameworkCore;

namespace GameSession.Repository.EntityFramework
{
    public class GameSessionDbContext(DbContextOptions<GameSessionDbContext> options) : DbContext(options)
    {
        public DbSet<Session> Sessions { get; set; }
    }
}
