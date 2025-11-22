
using System.Text.Json.Serialization;

namespace BaseLibrary.Entites
{
    public class OverTimeType:BaseEntity
    {
        [JsonIgnore]
        public List<OverTime>? overTimes {  get; set; }



    }
}
