using System.ComponentModel.DataAnnotations;

namespace Himmelbar.Models
{
    public class Beverage
    {
        [Required]
        public int BeverageId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string Description { get; set; }
        public bool IsHidden { get; set; }
    }
}
