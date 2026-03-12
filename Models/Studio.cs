using System.ComponentModel.DataAnnotations;

namespace omar_engine.Models
{
    public class Studio
    {
        [Key]
        public int Id { get; set; }
        public string Nom { get; set; }
        public string Pays { get; set; } // Ex: Japon, France

        public virtual ICollection<Jeu> Jeux { get; set; }
    }
}