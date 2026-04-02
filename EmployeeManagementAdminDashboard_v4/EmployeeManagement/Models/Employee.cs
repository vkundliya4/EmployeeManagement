using System.ComponentModel.DataAnnotations;

namespace EmployeeManagement.Models
{
    public class Employee
    {
        public int Id { get; set; }

        [Required]
        [StringLength(500)]
        public string Name { get; set; } = string.Empty;

        [Range(5, 100)]
        public int Age { get; set; }

        [EmailAddress]
        [Required]
        public string Email { get; set; } = string.Empty;

    }
}
