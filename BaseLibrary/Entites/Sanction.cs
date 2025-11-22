

using System.ComponentModel.DataAnnotations;

namespace BaseLibrary.Entites
{
    public class Sanction:BaseEntity
    {
        public int Id { get; set; }

        [Required]
        public DateTime Date { get; set; }
        [Required]
        public string Punishment { get; set; } = string.Empty;
        [Required]
        public DateTime PunishmentDate { get; set; }

        // Many to one relationship with SanctionType
        public SanctionType? SanctionType { get; set; }
        [Required]
        public int SanctionTypeId { get; set; }

        // Many to one relationship with Employee
        public Employee? Employee { get; set; }
        [Required]
        public int EmployeeId { get; set; }
    }
}
