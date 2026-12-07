using System.ComponentModel.DataAnnotations;

namespace HajbiSara_MVC.Entity
{
    public class Competence
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Categorie { get; set; }

        public ICollection<EtudiantCompetence> EtudiantCompetences { get; set; } = new List<EtudiantCompetence>();
        public ICollection<OffreCompetence> OffreCompetences { get; set; } = new List<OffreCompetence>();
    }
}
