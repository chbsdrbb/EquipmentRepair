namespace EquipmentRepairApi.Models
{
    public class RequestEntity
    {
        public Guid Id { get; set; }
        public DateTimeOffset DateTime { get; set; } = DateTimeOffset.UtcNow;
        public string Description { get; set; } = string.Empty;
        public Guid EquipmentId { get; set; }
        public EquipmentEntity Equipment { get; set; } = null!;
        public Guid? EmployeeId { get; set; }
        public EmployeeEntity? Employee { get; set; } = null!;

    }
}
