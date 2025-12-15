using GameSession.Service.Dto;

namespace GameSession.Service
{
    public interface ISessionService
    {
        Task<SessionDto> CreateAsync(CreateSessionDto createSessionDto);
    }
}
