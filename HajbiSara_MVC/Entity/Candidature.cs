using System.ComponentModel.DataAnnotations;

namespace HajbiSara_MVC.Entity
{
    // Association N-N Etudiant <-> Offre avec des attributs (date, statut, score)
    public class Candidature
    {
        public int Id { get; set; }

        public DateTime DateCandidature { get; set; } = DateTime.Now;

        [StringLength(2000)]
        public string? Message { get; set; }

        public StatutCandidature Statut { get; set; } = StatutCandidature.Recue;

        [Range(0, 100)]
        public double Score { get; set; }

        public int EtudiantId { get; set; }
        public Etudiant Etudiant { get; set; } = null!;

        public int OffreId { get; set; }
        public Offre Offre { get; set; } = null!;

        // 1-N : une candidature peut avoir plusieurs entretiens
        public ICollection<Entretien> Entretiens { get; set; } = new List<Entretien>();
    }
}
