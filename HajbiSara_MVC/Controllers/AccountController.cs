using HajbiSara_MVC.Data;
using HajbiSara_MVC.Entity;
using HajbiSara_MVC.ViewModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HajbiSara_MVC.Controllers
{
    public class AccountController : Controller
    {
        private const string RoleEtudiant = "Etudiant";

        private readonly UserManager<IdentityUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        // Injection de dépendances : services enregistrés dans Program.cs
        public AccountController(UserManager<IdentityUser> userManager,
                                 RoleManager<IdentityRole> roleManager,
                                 ApplicationDbContext context)
        {
            _userManager = userManager;
            _roleManager = roleManager;
            _context = context;
        }

        // GET /Account/Register : affiche le formulaire vide
        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        // POST /Account/Register : reçoit et valide les données
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            // 1. Validation côté serveur (Data Annotations)
            if (!ModelState.IsValid)
                return View(model); // réaffiche le formulaire avec les erreurs

            // 2. Création du compte Identity (le mot de passe est haché automatiquement)
            var user = new IdentityUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.Telephone
            };

            var result = await _userManager.CreateAsync(user, model.Password);
            if (!result.Succeeded)
            {
                foreach (var message in result.Errors.Select(TraduireErreur).Distinct())
                    ModelState.AddModelError(string.Empty, message);
                return View(model);
            }

            // 3. Attribution du rôle Etudiant (créé s'il n'existe pas encore)
            if (!await _roleManager.RoleExistsAsync(RoleEtudiant))
                await _roleManager.CreateAsync(new IdentityRole(RoleEtudiant));
            await _userManager.AddToRoleAsync(user, RoleEtudiant);

            // 4. Création de la fiche Etudiant liée au compte
            _context.Etudiants.Add(new Etudiant
            {
                Nom = model.Nom,
                Prenom = model.Prenom,
                Telephone = model.Telephone,
                UserId = user.Id
            });
            await _context.SaveChangesAsync();

            // 5. Redirection (pattern Post-Redirect-Get)
            TempData["Prenom"] = model.Prenom;
            return RedirectToAction(nameof(Success));
        }

        // GET /Account/Success : page de confirmation
        [HttpGet]
        public IActionResult Success() => View();

        // Messages d'erreur Identity en français
        private static string TraduireErreur(IdentityError erreur) => erreur.Code switch
        {
            "DuplicateUserName" or "DuplicateEmail" => "Cette adresse e-mail est déjà utilisée.",
            "InvalidEmail" => "L'adresse e-mail est invalide.",
            "PasswordTooShort" => "Le mot de passe est trop court.",
            "PasswordRequiresDigit" => "Le mot de passe doit contenir au moins un chiffre.",
            "PasswordRequiresLower" => "Le mot de passe doit contenir au moins une lettre minuscule.",
            "PasswordRequiresUpper" => "Le mot de passe doit contenir au moins une lettre majuscule.",
            "PasswordRequiresNonAlphanumeric" => "Le mot de passe doit contenir au moins un caractère spécial.",
            _ => "Une erreur est survenue lors de l'inscription."
        };
    }
}
