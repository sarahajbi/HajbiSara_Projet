namespace HajbiSara_MVC.Entity
{
    // Table d'association N-N Offre <-> Competence (clé composée)
    public class OffreCompetence
    {
        public int OffreId { get; set; }
        public Offre Offre { get; set; } = null!;

        public int CompetenceId { get; set; }
        public Competence Competence { get; set; } = null!;

        public bool EstObligatoire { get; set; } = true;
    }
}
