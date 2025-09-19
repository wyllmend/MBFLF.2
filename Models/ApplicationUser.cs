using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace MBFLF.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required, StringLength(100)]
        public string Nome { get; set; } = string.Empty;

    }
}
