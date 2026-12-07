using System.ComponentModel.DataAnnotations;

namespace HajbiSara_MVC.Entity
{
    public class Secteur
    {
        public int Id { get; set; }

        [Required, StringLength(100)]
        public string Nom { get; set; } = string.Empty;

        // 1-N : un secteur regroupe plusieurs entreprises
        public ICollection<Entreprise> Entreprises { get; set; } = new List<Entreprise>();
    }
}
