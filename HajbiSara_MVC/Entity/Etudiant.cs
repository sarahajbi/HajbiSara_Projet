using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace HajbiSara_MVC.Entity
{
    public class Etudiant
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? DateNaissance { get; set; }

        [StringLength(20)]
        public string? Telephone { get; set; }

        [StringLength(100)]
        public string? Ville { get; set; }

        [StringLength(100)]
        public string? NiveauEtudes { get; set; }

        [StringLength(150)]
        public string? Etablissement { get; set; }

        [StringLength(300)]
        public string? CheminCV { get; set; }

        // 1-1 avec le compte Identity
        [Required]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser User { get; set; } = null!;

        // N-N avec Competence (via EtudiantCompetence)
        public ICollection<EtudiantCompetence> Competences { get; set; } = new List<EtudiantCompetence>();

        // N-N avec Offre (via Candidature)
        public ICollection<Candidature> Candidatures { get; set; } = new List<Candidature>();
    }
}
