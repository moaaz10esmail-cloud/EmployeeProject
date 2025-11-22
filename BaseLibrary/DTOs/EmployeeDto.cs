using System.ComponentModel.DataAnnotations;

namespace BaseLibrary.DTOs
{
    /// <summary>
    /// DTO for employee data transfer
    /// </summary>
    public class EmployeeDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Civil ID is required")]
        [StringLength(50)]
        public string CivilId { get; set; } = string.Empty;

        [Required(ErrorMessage = "File Number is required")]
        [StringLength(50)]
        public string FileNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(200)]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Job Name is required")]
        [StringLength(100)]
        public string JobName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Address is required")]
        [StringLength(500)]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "Telephone Number is required")]
        [Phone(ErrorMessage = "Invalid phone number format")]
        [StringLength(20)]
        public string TelephoneNumber { get; set; } = string.Empty;

        [StringLength(500)]
        public string? Photo { get; set; }

        [StringLength(1000)]
        public string? Other { get; set; }

        [Required(ErrorMessage = "Branch is required")]
        public int BranchId { get; set; }
        public string? BranchName { get; set; }

        [Required(ErrorMessage = "Town is required")]
        public int TownId { get; set; }
        public string? TownName { get; set; }
    }
}
