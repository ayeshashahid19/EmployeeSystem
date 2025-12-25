using System.ComponentModel.DataAnnotations;

namespace finalllleave.Models
{
    public class LeaveModel
    {
        [Key]
        public int LeaveId { get; set; }

        public int EmployeeId { get; set; }

        [Required]
        public string LeaveType { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        public string Reason { get; set; }

        public string Status { get; set; }

        public DateTime CreatedDate { get; set; }
    }
}
