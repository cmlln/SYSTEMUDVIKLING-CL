using System.ComponentModel.DataAnnotations;

namespace Himmelbar.Models
{
    public class Warehouse
    {
        [Required]
        public int WarehouseId { get; set; }
        [Required]
        public int Stock { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public int IngredientId { get; set; }
    }
}
