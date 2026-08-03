namespace EquipmentRepairApi.Models
{
    public class DepartmentEntity
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public List<EmployeeEntity> Employees { get; set; } = [];
    }
}