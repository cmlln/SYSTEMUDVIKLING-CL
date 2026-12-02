using System.ComponentModel.DataAnnotations;

namespace Himmelbar.Models
{
    public class Owner
    {
        [Required]
        public string Password { get; set; }
        [Required]
        public string Username { get; set; }
    }
}
