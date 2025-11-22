
using System.Text.Json.Serialization;

namespace BaseLibrary.Entites
{
    public class VacationType:BaseEntity
    {
        // Many to one relationship with Vacations
        [JsonIgnore]
        public List<Vacation>? Vacations { get; set; }
    }
}
