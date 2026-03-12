using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;
using omar_engine.Models;

namespace omar_engine.ViewModels
{
    public class JeuFormViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Le titre est requis")]
        [Display(Name = "Titre")]
        public string Titre { get; set; }

        [Required(ErrorMessage = "Le genre est requis")]
        [Display(Name = "Genre")]
        public string Genre { get; set; }

        [Required(ErrorMessage = "La note Metacritic est requise")]
        [Range(0, 100, ErrorMessage = "La note doit être entre 0 et 100")]
        [Display(Name = "Note Metacritic")]
        public int NoteMetacritic { get; set; }

        [Required(ErrorMessage = "La date de sortie est requise")]
        [Display(Name = "Date de Sortie")]
        [DataType(DataType.Date)]
        public DateTime DateSortie { get; set; } = DateTime.Now;

        [Required(ErrorMessage = "Le studio est requis")]
        [Display(Name = "Studio")]
        public int StudioId { get; set; }

        // Dropdown list for Studios
        public IEnumerable<SelectListItem> Studios { get; set; } = new List<SelectListItem>();

        // Helper method to convert ViewModel to Entity
        public Jeu ToEntity()
        {
            return new Jeu
            {
                Id = Id,
                Titre = Titre,
                Genre = Genre,
                NoteMetacritic = NoteMetacritic,
                DateSortie = DateSortie,
                StudioId = StudioId
            };
        }

        // Helper method to create ViewModel from Entity
        public static JeuFormViewModel FromEntity(Jeu jeu, IEnumerable<Studio> studios)
        {
            return new JeuFormViewModel
            {
                Id = jeu.Id,
                Titre = jeu.Titre,
                Genre = jeu.Genre,
                NoteMetacritic = jeu.NoteMetacritic,
                DateSortie = jeu.DateSortie,
                StudioId = jeu.StudioId,
                Studios = studios.Select(s => new SelectListItem
                {
                    Value = s.Id.ToString(),
                    Text = s.Nom,
                    Selected = s.Id == jeu.StudioId
                })
            };
        }
    }
}

