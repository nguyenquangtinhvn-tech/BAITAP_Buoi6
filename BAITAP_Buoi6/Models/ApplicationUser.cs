using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace BAITAP_Buoi6.Models
{
    public class ApplicationUser : IdentityUser
    {
        [Required]
        [StringLength(150)]
        public string FullName { get; set; }

        [StringLength(250)]
        public string? Address { get; set; }
    }
}
