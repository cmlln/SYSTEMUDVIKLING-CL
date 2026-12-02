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
        public DateOnly Birthdate { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Username { get; set; }
        [Required]
        [Range(8, 10, ErrorMessage = "Kredit info skal være mellem 8 og 10")]
        public int Creditinfo { get; set; }
    }
}
