namespace Nps.Domain.Entities
{
    public class Rating
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        public int Score { get; set; } // Escala 0–10

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relación
        public User? User { get; set; }
    }
}

