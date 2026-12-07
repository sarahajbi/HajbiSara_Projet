using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace HajbiSara_MVC.Entity
{
    public class Notification
    {
        public int Id { get; set; }

        [Required, StringLength(500)]
        public string Message { get; set; } = string.Empty;

        public DateTime DateCreation { get; set; } = DateTime.Now;

        public bool EstLue { get; set; }

        [Required]
        public string UserId { get; set; } = string.Empty;
        public IdentityUser User { get; set; } = null!;
    }
}
