using System.ComponentModel.DataAnnotations;

namespace Himmelbar.Models
{
    public class Food
    {
        [Required]
        public int FoodId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public decimal Price { get; set; }
        [Required]
        public string Description { get; set; }
        public bool IsHidden { get; set; }
    }
}
