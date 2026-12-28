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
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly RoleManager<IdentityRole> _roleManager;
        private readonly ApplicationDbContext _context;

        // Injection de dépendances : services enregistrés dans Program.cs
        public AccountController(UserManager<IdentityUser> userManager,
                                 SignInManager<IdentityUser> signInManager,
                                 RoleManager<IdentityRole> roleManager,
                                 ApplicationDbContext context)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _roleManager = roleManager;
            _context = context;
        }

        // ===================== INSCRIPTION =====================

        // GET /Account/Register : affiche le formulaire vide
        [HttpGet]
        public IActionResult Register() => View(new RegisterViewModel());

        // POST /Account/Register : reçoit et valide les données
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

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

            if (!await _roleManager.RoleExistsAsync(RoleEtudiant))
                await _roleManager.CreateAsync(new IdentityRole(RoleEtudiant));
            await _userManager.AddToRoleAsync(user, RoleEtudiant);

            _context.Etudiants.Add(new Etudiant
            {
                Nom = model.Nom,
                Prenom = model.Prenom,
                Telephone = model.Telephone,
                UserId = user.Id
            });
            await _context.SaveChangesAsync();

            TempData["Prenom"] = model.Prenom;
            return RedirectToAction(nameof(Success));
        }

        [HttpGet]
        public IActionResult Success() => View();

        // ===================== CONNEXION =====================

        // GET /Account/Login : affiche le formulaire de connexion
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginViewModel());
        }

        // POST /Account/Login : vérifie l'e-mail et le mot de passe
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
                return View(model);

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.SeSouvenir, lockoutOnFailure: false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(string.Empty, "E-mail ou mot de passe incorrect.");
                return View(model);
            }

            // Retour à la page demandée avant la connexion (si elle est locale)
            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                return Redirect(returnUrl);

            return RedirectToAction("Index", "Home");
        }

        // ===================== DÉCONNEXION =====================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        // ===================== ACCÈS REFUSÉ =====================

        [HttpGet]
        public IActionResult AccessDenied() => View();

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
