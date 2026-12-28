using System.ComponentModel.DataAnnotations;

namespace HajbiSara_MVC.ViewModels
{
    // ViewModel dédié au formulaire d'inscription (on n'expose pas l'entité Etudiant)
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Le nom est obligatoire")]
        [StringLength(100, ErrorMessage = "Le nom ne doit pas dépasser 100 caractères")]
        [Display(Name = "Nom")]
        public string Nom { get; set; } = "";

        [Required(ErrorMessage = "Le prénom est obligatoire")]
        [StringLength(100, ErrorMessage = "Le prénom ne doit pas dépasser 100 caractères")]
        [Display(Name = "Prénom")]
        public string Prenom { get; set; } = "";

        [Required(ErrorMessage = "L'e-mail est obligatoire")]
        [EmailAddress(ErrorMessage = "Le format de l'e-mail est invalide")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = "";

        [RegularExpression(@"^\+?[0-9 ]{9,15}$", ErrorMessage = "Numéro de téléphone invalide (ex. : 0612345678)")]
        [Display(Name = "Téléphone (facultatif)")]
        public string? Telephone { get; set; }

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [MinLength(8, ErrorMessage = "Le mot de passe doit contenir au moins 8 caractères")]
        [RegularExpression(@"^(?=.*[a-z])(?=.*\d).+$", ErrorMessage = "Le mot de passe doit contenir au moins une lettre minuscule et un chiffre")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = "";

        [Required(ErrorMessage = "La confirmation est obligatoire")]
        [Compare(nameof(Password), ErrorMessage = "Les deux mots de passe ne correspondent pas")]
        [DataType(DataType.Password)]
        [Display(Name = "Confirmer le mot de passe")]
        public string ConfirmPassword { get; set; } = "";
    }
}
