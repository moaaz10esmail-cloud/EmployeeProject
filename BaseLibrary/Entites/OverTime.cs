
using System.ComponentModel.DataAnnotations;

namespace BaseLibrary.Entites
{
    public class OverTime:  OtherBaseEntity
    {
        [Required]
        public DateTime StartDate { get; set; }
        [Required]
        public DateTime EndDate { get; set; }
        public int NumberOfDays => (EndDate - StartDate).Days;
        //Many to one relationship with vacation type
        public OverTimeType? OverTimeType { get; set; }
        [Required]
        public int OverTimeTypeId { get; set; }

    }
}
