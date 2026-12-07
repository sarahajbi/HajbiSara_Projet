using System.ComponentModel.DataAnnotations;

namespace HajbiSara_MVC.Entity
{
    public class Entreprise
    {
        public int Id { get; set; }

        [Required, StringLength(150)]
        public string Nom { get; set; } = string.Empty;

        [StringLength(2000)]
        public string? Description { get; set; }

        [Required, StringLength(100)]
        public string Ville { get; set; } = string.Empty;

        [StringLength(200)]
        public string? SiteWeb { get; set; }

        [StringLength(300)]
        public string? Logo { get; set; }

        public bool EstValidee { get; set; }

        // FK vers Secteur
        public int SecteurId { get; set; }
        public Secteur Secteur { get; set; } = null!;

        // 1-N
        public ICollection<Recruteur> Recruteurs { get; set; } = new List<Recruteur>();
        public ICollection<Offre> Offres { get; set; } = new List<Offre>();
    }
}
