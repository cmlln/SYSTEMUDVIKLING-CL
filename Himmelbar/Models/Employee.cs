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

//Object til at repræsentere en employee profile, med employeeId og name
public sealed record EmployeeProfile(int EmployeeId, string Name);

//Object til at repræsentere en entry i employee directory, med employeeId, name og username
public sealed record EmployeeDirectoryEntry(int EmployeeId, string Name, string Username);