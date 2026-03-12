using omar_engine.Models;

namespace omar_engine.ViewModels
{
    public class JoueurFilterViewModel
    {
        public int? MinLevel { get; set; }
        public int? MaxLevel { get; set; }
        public string? SearchTerm { get; set; }
        public bool? HasGames { get; set; }
        public List<Joueurs> Joueurs { get; set; } = new List<Joueurs>();
    }
}

