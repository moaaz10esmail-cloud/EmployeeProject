using System.ComponentModel.DataAnnotations;

namespace BaseLibrary.DTOs
{
    /// <summary>
    /// DTO for overtime records
    /// </summary>
    public class OverTimeDto
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        public DateTime EndDate { get; set; }

        [Required]
        [Range(1, 24, ErrorMessage = "Number of days must be between 1 and 24")]
        public int NumberOfDays { get; set; }

        [Required]
        public int OverTimeTypeId { get; set; }
        public string? OverTimeTypeName { get; set; }
    }
}
