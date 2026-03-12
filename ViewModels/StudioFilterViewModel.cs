using omar_engine.Models;

namespace omar_engine.ViewModels
{
    public class StudioFilterViewModel
    {
        public string? Pays { get; set; }
        public string? SearchTerm { get; set; }
        public List<Studio> Studios { get; set; } = new List<Studio>();
    }
}

