using GameSession.Repository.Enums;

namespace GameSession.Repository.Entities
{
    public class Session
    {
        public Guid Id { get; set; }

        public string PlayerId { get; set; } = string.Empty;

        public string GameId { get; set; } = string.Empty;

        public DateTime StartedAt { get; set; }

        public Status Status { get; set; }
    }
}
