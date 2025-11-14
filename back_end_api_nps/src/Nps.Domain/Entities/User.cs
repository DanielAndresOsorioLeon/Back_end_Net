namespace Nps.Domain.Entities
{
    public class User
    {

        public int Id { get; set; }

        public string Username { get; set; }

        public string PasswordHash { get; set; }

        public string Role { get; set; } = "Admin"; // "Admin" o "Votante"

        public bool IsLocked { get; set; } = false;

        public int FailedLoginAttempts { get; set; } = 0;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Relaciones
        public ICollection<Rating>? Ratings { get; set; }

        public ICollection<RefreshToken>? RefreshToken { get; set; }
    }
}
