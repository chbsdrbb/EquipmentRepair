using System.Text.Json.Serialization;

namespace EquipmentRepairApi.Models
{
    public class EquipmentEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly ReleaseDate { get; set; }
        public DateOnly? LastRepairDate { get; set; }
        
        [JsonIgnore]
        public List<RequestEntity> Requests { get; set; } = [];

    }
}
