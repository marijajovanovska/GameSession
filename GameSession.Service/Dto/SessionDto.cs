using GameSession.Repository.Enums;

namespace GameSession.Service.Dto
{
    public class SessionDto
    {
        public Guid Id { get; set; }

        public string PlayerId { get; set; } = string.Empty;

        public string GameId { get; set; } = string.Empty;

        public DateTime StartedAt { get; set; }

        public Status Status { get; set; }
    }
}
