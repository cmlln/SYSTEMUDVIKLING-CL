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
        public int Creditinfo { get; set; }
    }
}
