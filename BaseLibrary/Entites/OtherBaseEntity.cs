

using System.ComponentModel.DataAnnotations;

namespace BaseLibrary.Entites
{
    public class OtherBaseEntity
    {
        public int Id { get; set; }
        [Required]
        public string CivilId { get; set; } = string.Empty;
        [Required]
        public string FileNumber { get; set; } = string.Empty;
        public string? Ohter { get; set; }

        // Many to one relationship with Employee
        public Employee? Employee { get; set; }
        [Required]
        public int EmployeeId { get; set; }
    }
}
