

using System.Text.Json.Serialization;

namespace BaseLibrary.Entites
{
    public class GeneralDepartment:BaseEntity
    {
        // One to many relationship with department 
        [JsonIgnore]
        public List<Department>? Departments { get; set; }
         
    }
}
