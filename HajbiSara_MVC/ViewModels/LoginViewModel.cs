using System.ComponentModel.DataAnnotations;

namespace HajbiSara_MVC.ViewModels
{
    // ViewModel du formulaire de connexion
    public class LoginViewModel
    {
        [Required(ErrorMessage = "L'e-mail est obligatoire")]
        [EmailAddress(ErrorMessage = "Le format de l'e-mail est invalide")]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Le mot de passe est obligatoire")]
        [DataType(DataType.Password)]
        [Display(Name = "Mot de passe")]
        public string Password { get; set; } = "";

        [Display(Name = "Se souvenir de moi")]
        public bool SeSouvenir { get; set; }
    }
}
