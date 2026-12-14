using System.ComponentModel.DataAnnotations;

namespace Himmelbar.Models
{
    public class Food
    {
        [Required]
        public int FoodId { get; set; }

        [Required(ErrorMessage = "Navnet må ikke være tomt.")]
        public string Name { get; set; } = string.Empty;

        [Range(typeof(decimal), "10.00", "500.00", ErrorMessage = "Prisen skal være mellem 10,00 og 500,00 kr.")]
        public decimal Price { get; set; }

        [Required(ErrorMessage = "Beskrivelsen må ikke være tom.")]
        [StringLength(500, MinimumLength = 5, ErrorMessage = "Beskrivelsen skal være mellem 5 og 500 tegn.")]
        public string Description { get; set; } = string.Empty;

        public bool IsHidden { get; set; }
    }
}
