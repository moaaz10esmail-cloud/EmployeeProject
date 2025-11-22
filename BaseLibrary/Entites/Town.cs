

using System.Text.Json.Serialization;

namespace BaseLibrary.Entites
{
    public class Town:BaseEntity
    {
        // Relationship : One to many with Employee
        [JsonIgnore]
        public List<Employee>? Employees { get; set; }

        //Many to One relationship with city
        public City? City { get; set; }
        public int CityId { get; set; }
    }
}
