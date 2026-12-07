using System.ComponentModel.DataAnnotations;

namespace HajbiSara_MVC.Entity
{
    public class Offre
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Titre { get; set; } = string.Empty;

        [Required, StringLength(4000)]
        public string Description { get; set; } = string.Empty;

        public TypeOffre Type { get; set; } = TypeOffre.Stage;

        [Required, StringLength(100)]
        public string Ville { get; set; } = string.Empty;

        [Range(1, 36)]
        public int DureeMois { get; set; }

        public DateTime DatePublication { get; set; } = DateTime.Now;

        [DataType(DataType.Date)]
        public DateTime? DateLimite { get; set; }

        public StatutOffre Statut { get; set; } = StatutOffre.Brouillon;

        // FK vers Entreprise
        public int EntrepriseId { get; set; }
        public Entreprise Entreprise { get; set; } = null!;

        // N-N avec Competence (via OffreCompetence)
        public ICollection<OffreCompetence> Competences { get; set; } = new List<OffreCompetence>();

        // N-N avec Etudiant (via Candidature)
        public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
    }
}
