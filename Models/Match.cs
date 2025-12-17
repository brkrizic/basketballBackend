namespace BasketballLeagueBackend.Models
{

    public class Match
    {
        public int Id { get; set; }

        // Foreign keys for EF Core
        public int TeamHomeId { get; set; }
        public Team TeamHome { get; set; }

        public int TeamAwayId { get; set; }
        public Team TeamAway { get; set; }

        // Scores
        public int TeamHomeScore { get; set; }
        public int TeamAwayScore {get; set; }

        // Player Stats
        public List<PlayerMatchStats> PlayerStats { get; set; } = new();

    }
}