namespace HajbiSara_MVC.Entity
{
    public enum TypeOffre
    {
        Stage = 0,
        Alternance = 1
    }

    public enum StatutOffre
    {
        Brouillon = 0,
        Publiee = 1,
        Fermee = 2,
        Archivee = 3
    }

    public enum StatutCandidature
    {
        Recue = 0,
        EnEtude = 1,
        Entretien = 2,
        Acceptee = 3,
        Refusee = 4
    }

    public enum NiveauCompetence
    {
        Debutant = 1,
        Intermediaire = 2,
        Avance = 3
    }

    public enum ModeEntretien
    {
        Presentiel = 0,
        EnLigne = 1
    }
}
