namespace BasketballLeagueBackend.Models
{
    public class PlayerOverallStats
    {
        public int Id { get; set; }

        // FK
        public int PlayerId { get; set; }
        public Player Player { get; set; } = null!;

        // Overall ratings (0–100)
        public int Overall { get; set; }

        public int Offense { get; set; }
        public int Defense { get; set; }
        public int Athleticism { get; set; }
        public int BasketballIQ { get; set; }

        public int Shooting { get; set; }
        public int Passing { get; set; }
        public int Rebounding { get; set; }
        public int Stealing { get; set; }
        public int Blocking { get; set; }
    }
}
