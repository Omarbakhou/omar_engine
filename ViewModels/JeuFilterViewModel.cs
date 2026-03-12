using omar_engine.Models;

namespace omar_engine.ViewModels
{
    public class JeuFilterViewModel
    {
        public string? Genre { get; set; }
        public int? StudioId { get; set; }
        public int? MinMetacritic { get; set; }
        public int? MaxMetacritic { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public string? SearchTerm { get; set; }
        public List<Studio> Studios { get; set; } = new List<Studio>();
        public List<Jeu> Jeux { get; set; } = new List<Jeu>();
    }
}

