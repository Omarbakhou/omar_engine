using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace omar_engine.Models
{
    public class JoueurJeu
    {
        [Key]
        public int Id { get; set; }

        public int JoueurId { get; set; }
        [ForeignKey("JoueurId")]
        public virtual Joueurs Joueur { get; set; }

        public int JeuId { get; set; }
        [ForeignKey("JeuId")]
        public virtual Jeu Jeu { get; set; }

        public DateTime DateAchat { get; set; } = DateTime.Now; // Purchase date
    }
}

