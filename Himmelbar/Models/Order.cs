using System.ComponentModel.DataAnnotations;

namespace Himmelbar.Models
{
    public class Order
    {
        [Required]
        public int OrderNumber { get; set; }
        [Required]
        [Range(1, 100)]
        public int TableNumber { get; set; }
        [Required]
        public int CustomerId { get; set; }
        
        public int? EmployeeId { get; set; }

        public int? CocktailId { get; set; }

        public int? FoodId { get; set; }

        public int OrderGroupId { get; set; }

        public string CustomerName { get; set; } = "";

        public bool IsCompleted { get; set; }

        public List<OrderLine> Items { get; set; } = new();
    }
}
