using System.ComponentModel.DataAnnotations;

namespace Himmelbar.Models
{
    public class Order
    {
        [Required]
        public int OrderNumber { get; set; }
        [Required]
        public int TableNumber { get; set; }
        [Required]
        public int CustomerId { get; set; }
        [Required]
        public int EmployeeId { get; set; }
    }
}
