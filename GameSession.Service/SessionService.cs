using GameSession.Repository.Entities;
using GameSession.Repository.EntityFramework;
using GameSession.Service.Dto;

namespace GameSession.Service
{
    public class SessionService(IGameSessionRepository<Session> gameSessionRepository) : ISessionService
    {
        public async Task<SessionDto> CreateAsync(CreateSessionDto createSessionDto)
        {
            var session = new Session
            {
                GameId = createSessionDto.GameId,
                PlayerId = createSessionDto.PlayerId,
                StartedAt = DateTime.UtcNow,
                Status = Repository.Enums.Status.Active,
            };

            await gameSessionRepository.CreateAsync(session);

            return new SessionDto
            {
                Id = session.Id,
                GameId = session.GameId,
                PlayerId = session.PlayerId,
                StartedAt = session.StartedAt,
                Status = session.Status,
            };
        }
    }
}
