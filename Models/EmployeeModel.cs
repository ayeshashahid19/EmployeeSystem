using System.ComponentModel.DataAnnotations;

namespace Lfinalllleave.Models
{
    public class EmployeeModel
    {
        [Key]
        public int EmployeeId { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public string CNIC { get; set; }

        [Required, EmailAddress]
        public string Email { get; set; }

        public string Department { get; set; }
        public string Designation { get; set; }

        public bool IsActive { get; set; }

        public string IdentityUserId { get; set; }
    }
}
