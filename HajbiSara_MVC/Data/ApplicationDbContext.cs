using HajbiSara_MVC.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace HajbiSara_MVC.Data
{
    // IdentityDbContext ajoute les tables AspNetUsers, AspNetRoles, AspNetUserRoles...
    public class ApplicationDbContext : IdentityDbContext<IdentityUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Secteur> Secteurs => Set<Secteur>();
        public DbSet<Entreprise> Entreprises => Set<Entreprise>();
        public DbSet<Recruteur> Recruteurs => Set<Recruteur>();
        public DbSet<Etudiant> Etudiants => Set<Etudiant>();
        public DbSet<Competence> Competences => Set<Competence>();
        public DbSet<EtudiantCompetence> EtudiantCompetences => Set<EtudiantCompetence>();
        public DbSet<Offre> Offres => Set<Offre>();
        public DbSet<OffreCompetence> OffreCompetences => Set<OffreCompetence>();
        public DbSet<Candidature> Candidatures => Set<Candidature>();
        public DbSet<Entretien> Entretiens => Set<Entretien>();
        public DbSet<Notification> Notifications => Set<Notification>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            // Obligatoire en premier : configure les tables Identity
            base.OnModelCreating(builder);

            // ---------- Secteur 1-N Entreprise ----------
            builder.Entity<Entreprise>()
                .HasOne(e => e.Secteur)
                .WithMany(s => s.Entreprises)
                .HasForeignKey(e => e.SecteurId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Entreprise 1-N Recruteur ----------
            builder.Entity<Recruteur>()
                .HasOne(r => r.Entreprise)
                .WithMany(e => e.Recruteurs)
                .HasForeignKey(r => r.EntrepriseId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Utilisateur 1-1 Recruteur ----------
            builder.Entity<Recruteur>()
                .HasOne(r => r.User)
                .WithOne()
                .HasForeignKey<Recruteur>(r => r.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- Utilisateur 1-1 Etudiant ----------
            builder.Entity<Etudiant>()
                .HasOne(e => e.User)
                .WithOne()
                .HasForeignKey<Etudiant>(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- Entreprise 1-N Offre ----------
            builder.Entity<Offre>()
                .HasOne(o => o.Entreprise)
                .WithMany(e => e.Offres)
                .HasForeignKey(o => o.EntrepriseId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Offre>().Property(o => o.Type).HasConversion<string>().HasMaxLength(20);
            builder.Entity<Offre>().Property(o => o.Statut).HasConversion<string>().HasMaxLength(20);

            // ---------- Etudiant N-N Competence (EtudiantCompetence) ----------
            builder.Entity<EtudiantCompetence>()
                .HasKey(ec => new { ec.EtudiantId, ec.CompetenceId });

            builder.Entity<EtudiantCompetence>()
                .HasOne(ec => ec.Etudiant)
                .WithMany(e => e.Competences)
                .HasForeignKey(ec => ec.EtudiantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<EtudiantCompetence>()
                .HasOne(ec => ec.Competence)
                .WithMany(c => c.EtudiantCompetences)
                .HasForeignKey(ec => ec.CompetenceId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<EtudiantCompetence>().Property(ec => ec.Niveau).HasConversion<string>().HasMaxLength(20);

            // ---------- Offre N-N Competence (OffreCompetence) ----------
            builder.Entity<OffreCompetence>()
                .HasKey(oc => new { oc.OffreId, oc.CompetenceId });

            builder.Entity<OffreCompetence>()
                .HasOne(oc => oc.Offre)
                .WithMany(o => o.Competences)
                .HasForeignKey(oc => oc.OffreId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<OffreCompetence>()
                .HasOne(oc => oc.Competence)
                .WithMany(c => c.OffreCompetences)
                .HasForeignKey(oc => oc.CompetenceId)
                .OnDelete(DeleteBehavior.Restrict);

            // ---------- Etudiant N-N Offre (Candidature) ----------
            builder.Entity<Candidature>()
                .HasOne(c => c.Etudiant)
                .WithMany(e => e.Candidatures)
                .HasForeignKey(c => c.EtudiantId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Candidature>()
                .HasOne(c => c.Offre)
                .WithMany(o => o.Candidatures)
                .HasForeignKey(c => c.OffreId)
                .OnDelete(DeleteBehavior.Restrict); // évite les chemins de cascade multiples dans SQL Server

            // Un étudiant ne peut postuler qu'une seule fois à une offre
            builder.Entity<Candidature>()
                .HasIndex(c => new { c.EtudiantId, c.OffreId })
                .IsUnique();

            builder.Entity<Candidature>().Property(c => c.Statut).HasConversion<string>().HasMaxLength(20);

            // ---------- Candidature 1-N Entretien ----------
            builder.Entity<Entretien>()
                .HasOne(en => en.Candidature)
                .WithMany(c => c.Entretiens)
                .HasForeignKey(en => en.CandidatureId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Entretien>().Property(en => en.Mode).HasConversion<string>().HasMaxLength(20);

            // ---------- Utilisateur 1-N Notification ----------
            builder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // ---------- Données initiales ----------
            builder.Entity<Secteur>().HasData(
                new { Id = 1, Nom = "Informatique et numérique" },
                new { Id = 2, Nom = "Banque et assurance" },
                new { Id = 3, Nom = "Industrie" },
                new { Id = 4, Nom = "Conseil" },
                new { Id = 5, Nom = "Télécommunications" }
            );

            builder.Entity<Competence>().HasData(
                new { Id = 1, Nom = "C#", Categorie = "Langage" },
                new { Id = 2, Nom = "ASP.NET Core", Categorie = "Framework" },
                new { Id = 3, Nom = "SQL Server", Categorie = "Base de données" },
                new { Id = 4, Nom = "Python", Categorie = "Langage" },
                new { Id = 5, Nom = "Java", Categorie = "Langage" },
                new { Id = 6, Nom = "JavaScript", Categorie = "Langage" },
                new { Id = 7, Nom = "Machine Learning", Categorie = "Data / IA" },
                new { Id = 8, Nom = "Git", Categorie = "Outil" },
                new { Id = 9, Nom = "Docker", Categorie = "Outil" },
                new { Id = 10, Nom = "Anglais", Categorie = "Langue" }
            );
        }
    }
}
