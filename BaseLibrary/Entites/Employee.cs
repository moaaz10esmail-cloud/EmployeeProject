
using System.ComponentModel.DataAnnotations;

namespace BaseLibrary.Entites
{
    public class Employee:BaseEntity
    {
        [Required]
        public string? CivilId { get; set; }
        [Required]
        public string? FileNumber { get; set; }
        [Required]
        public string? FullName { get; set; }
        [Required]
        public string? JobName { get; set; }
        [Required]
        public string? Address { get; set; }
        [Required,DataType(DataType.PhoneNumber)]
        public string? TelephoneNumber { get; set; }
        [Required]
        public string? Photo { get; set; }
        public string? Other { get; set; }

      

        // Many to one relationship with Branch
        public Branch? Branch { get; set; }
        public int BranchId { get; set; }
        public Town? Town { get; set; }
        public int TownId { get; set; }
         
    }
}
