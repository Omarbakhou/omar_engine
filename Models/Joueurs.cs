namespace omar_engine.Models
{
    public class Joueurs
    {
        public int Id { get; set; }
        public string Pseudo { get; set; }
        public int Niveau { get; set; }

        // Many-to-Many relationship with Jeux
        public virtual ICollection<JoueurJeu> JoueurJeux { get; set; } = new List<JoueurJeu>();
    }
}
