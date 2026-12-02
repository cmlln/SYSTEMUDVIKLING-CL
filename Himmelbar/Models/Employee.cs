using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

namespace Himmelbar.Models
{
    public class Employee
    {
        [Required]
        public int EmployeeId { get; set; }
        [Required]
        public string Name { get; set; }
        [Required]
        public string Password { get; set; }
        [Required]
        public string Username { get; set; }
    }
}
