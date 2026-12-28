using HajbiSara_MVC.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;

namespace HajbiSara_MVC.Data
{
    // Crée les rôles et les comptes de démonstration au démarrage de l'application
    public static class SeedData
    {
        public static async Task InitialiserAsync(IServiceProvider services)
        {
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();
            var context = services.GetRequiredService<ApplicationDbContext>();

            // 1. Les 3 rôles de l'application
            foreach (var role in new[] { "Admin", "Recruteur", "Etudiant" })
            {
                if (!await roleManager.RoleExistsAsync(role))
                    await roleManager.CreateAsync(new IdentityRole(role));
            }

            // 2. Compte administrateur
            await CreerUtilisateurAsync(userManager, "admin@stagematch.ma", "admin2026", "Admin");

            // 3. Compte recruteur de démonstration + son entreprise
            var recruteurUser = await CreerUtilisateurAsync(userManager, "recruteur@stagematch.ma", "recrut2026", "Recruteur");

            if (!context.Recruteurs.Any(r => r.UserId == recruteurUser.Id))
            {
                var entreprise = context.Entreprises.FirstOrDefault(e => e.Nom == "TechNova");
                if (entreprise == null)
                {
                    entreprise = new Entreprise
                    {
                        Nom = "TechNova",
                        Ville = "Casablanca",
                        Description = "Entreprise de services numériques (compte de démonstration).",
                        EstValidee = true,
                        SecteurId = 1
                    };
                    context.Entreprises.Add(entreprise);
                    await context.SaveChangesAsync();
                }

                context.Recruteurs.Add(new Recruteur
                {
                    Nom = "Alami",
                    Prenom = "Youssef",
                    Poste = "Responsable RH",
                    UserId = recruteurUser.Id,
                    EntrepriseId = entreprise.Id
                });
                await context.SaveChangesAsync();
            }
        }

        // Crée l'utilisateur s'il n'existe pas et lui attribue le rôle
        private static async Task<IdentityUser> CreerUtilisateurAsync(
            UserManager<IdentityUser> userManager, string email, string motDePasse, string role)
        {
            var user = await userManager.FindByEmailAsync(email);
            if (user == null)
            {
                user = new IdentityUser { UserName = email, Email = email, EmailConfirmed = true };
                var result = await userManager.CreateAsync(user, motDePasse);
                if (!result.Succeeded)
                    throw new Exception($"Création de {email} impossible : " +
                                        string.Join(", ", result.Errors.Select(e => e.Description)));
            }

            if (!await userManager.IsInRoleAsync(user, role))
                await userManager.AddToRoleAsync(user, role);

            return user;
        }
    }
}
