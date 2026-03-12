using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace omar_engine.Models
{
    public class Jeu
    {
        [Key]
        public int Id { get; set; }
        public string Titre { get; set; }
        public string Genre { get; set; } // Ex: Action, RPG
        public int NoteMetacritic { get; set; } // Ex: 95
        public DateTime DateSortie { get; set; } // Release date

        public int StudioId { get; set; }
        [ForeignKey("StudioId")]
        public virtual Studio Studio { get; set; }

        // Many-to-Many relationship with Joueurs
        public virtual ICollection<JoueurJeu> JoueurJeux { get; set; } = new List<JoueurJeu>();
    }
}