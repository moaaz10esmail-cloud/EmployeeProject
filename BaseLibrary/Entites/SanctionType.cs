

using System.Text.Json.Serialization;

namespace BaseLibrary.Entites
{
    public class SanctionType:BaseEntity
    {

        // Many to one relationship with vaction
        [JsonIgnore]
        public List<Sanction>? Sanctions { get; set; }
    }
}
