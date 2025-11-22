using System.ComponentModel.DataAnnotations;

namespace BaseLibrary.DTOs
{
    /// <summary>
    /// DTO for vacation requests
    /// </summary>
    public class VacationDto
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }

        [Required]
        public DateTime StartDate { get; set; }

        [Required]
        [Range(1, 365, ErrorMessage = "Number of days must be between 1 and 365")]
        public int NumberOfDays { get; set; }

        [Required]
        public int VacationTypeId { get; set; }
        public string? VacationTypeName { get; set; }

        public DateTime? EndDate => StartDate.AddDays(NumberOfDays);
    }
}
