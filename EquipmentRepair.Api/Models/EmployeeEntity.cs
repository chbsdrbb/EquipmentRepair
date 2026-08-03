namespace EquipmentRepairApi.Models
{
    public class EmployeeEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateOnly BirthDate { get; set; }
        public string PhoneNumber { get; set; } = string.Empty;
        public string Position { get; set; } = string.Empty;
        public List<RequestEntity> Requests { get; set; } = [];
        public Guid DepartmentID { get; set; }
        public DepartmentEntity Department { get; set; } = null!;

    }
}
