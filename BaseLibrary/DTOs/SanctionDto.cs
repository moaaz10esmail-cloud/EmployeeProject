using System.ComponentModel.DataAnnotations;

namespace BaseLibrary.DTOs
{
    /// <summary>
    /// DTO for sanction records
    /// </summary>
    public class SanctionDto
    {
        public int Id { get; set; }

        [Required]
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }

        [Required]
        public DateTime Date { get; set; }

        [Required]
        [StringLength(500, ErrorMessage = "Punishment cannot exceed 500 characters")]
        public string Punishment { get; set; } = string.Empty;

        [Required]
        public DateTime PunishmentDate { get; set; }

        [Required]
        public int SanctionTypeId { get; set; }
        public string? SanctionTypeName { get; set; }
    }
}
