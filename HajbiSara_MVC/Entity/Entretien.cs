using System.ComponentModel.DataAnnotations;

namespace HajbiSara_MVC.Entity
{
    public class Entretien
    {
        public int Id { get; set; }

        public DateTime DateHeure { get; set; }

        public ModeEntretien Mode { get; set; } = ModeEntretien.Presentiel;

        [StringLength(300)]
        public string? LieuOuLien { get; set; }

        [StringLength(2000)]
        public string? CompteRendu { get; set; }

        public int CandidatureId { get; set; }
        public Candidature Candidature { get; set; } = null!;
    }
}
