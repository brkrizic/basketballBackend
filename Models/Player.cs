namespace BasketballLeagueBackend.Models
{
    public class Player
    {
        public int Id { get; set; }

        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string ProfilePic { get; set; } = string.Empty;

        public int Age { get; set; }
        public double HeightCm { get; set; }
        public double WeightKg { get; set; }
        public PlayerPosition Position { get; set; }
        public int JerseyNumber { get; set; }

        // Foreign key to Team
        public int? TeamId { get; set; }
        public Team? Team { get; set; }

        // Navigation property for overall stats
        public PlayerOverallStats? OverallStats { get; set; }

        // Navigation property for match stats
        public List<PlayerMatchStats>? PlayerMatchStats { get; set; } = new();

        public Player()
        {
        }

        // Example: compute average points per match
        public float AverageScore()
        {
            if (PlayerMatchStats.Count == 0) return 0;

            float totalPoints = PlayerMatchStats.Sum(p => p.Points);
            return totalPoints / PlayerMatchStats.Count;
        }
    }

    public enum PlayerPosition
    {
        PointGuard,
        ShootingGuard,
        SmallForward,
        PowerForward,
        Center
    }
}

