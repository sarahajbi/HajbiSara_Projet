using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace HajbiSara_MVC.Entity
{
    public class Recruteur
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Prenom { get; set; } = string.Empty;

        [StringLength(100)]
        public string? Poste { get; set; }

        [StringLength(20)]
        public string? Telephone { get; set; }

        // 1-1 avec le compte Identity
        [Required]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser User { get; set; } = null!;

        // FK vers Entreprise
        public int EntrepriseId { get; set; }
        public Entreprise Entreprise { get; set; } = null!;
    }
}
