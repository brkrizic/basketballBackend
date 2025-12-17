namespace BasketballLeagueBackend.Models
{
    public class PlayerMatchStats
    {
        public int Id { get; set; }
        public int PlayerId { get; set; }
        public Player Player { get; set; } = null!;

        public int MatchId { get; set; }
        public Match Match { get; set; } = null!;

        public bool IsHomeTeam { get; set; }
            
        // Stats
        public int Points { get; set; }
        public int Assists { get; set; }
        public int Rebounds { get; set; }
        public int Steals { get; set; }
        public int Blocks { get; set; }
        public int Turnovers { get; set; }
        public int MinutesPlayed { get; set; }

    }
}