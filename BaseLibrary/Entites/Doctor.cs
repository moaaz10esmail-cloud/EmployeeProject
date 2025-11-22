
using System.ComponentModel.DataAnnotations;

namespace BaseLibrary.Entites
{
    public class Doctor:OtherBaseEntity
    {
        [Required]
        public DateTime Date { get; set; }
        [Required]
        public string MedicalDiagnoe { get; set; } = string.Empty;
        [Required]
        public string MedcialRecommendation {  get; set; } = string.Empty;
    }
}
