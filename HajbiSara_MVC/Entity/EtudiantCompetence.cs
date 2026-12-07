namespace HajbiSara_MVC.Entity
{
    // Table d'association N-N Etudiant <-> Competence (clé composée)
    public class EtudiantCompetence
    {
        public int EtudiantId { get; set; }
        public Etudiant Etudiant { get; set; } = null!;

        public int CompetenceId { get; set; }
        public Competence Competence { get; set; } = null!;

        public NiveauCompetence Niveau { get; set; } = NiveauCompetence.Debutant;
    }
}
