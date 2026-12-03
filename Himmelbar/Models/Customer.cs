using System.ComponentModel.DataAnnotations;

namespace Himmelbar.Models
{
    public class Customer
    {
        [Required]
        public int CustomerId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Birthdate { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        [StringLength(10, MinimumLength = 8, ErrorMessage = "Kredit info skal være mellem 8 og 10 tegn")]
        public string Creditinfo { get; set; }
    }
}
