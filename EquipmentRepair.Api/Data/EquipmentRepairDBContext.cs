using EquipmentRepairApi.Configurations;
using EquipmentRepairApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRepairApi.Data;

public class EquipmentRepairDBContext(DbContextOptions<EquipmentRepairDBContext> options)
        : DbContext(options)
{
    public DbSet<EmployeeEntity> Employees { get; set; }
    public DbSet<EquipmentEntity> Equipments { get; set; }
    public DbSet<DepartmentEntity> Departments { get; set; }
    public DbSet<RequestEntity> Requests { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new EmployeeConfiguration());
        modelBuilder.ApplyConfiguration(new EquipmentConfiguration());
        modelBuilder.ApplyConfiguration(new DepartmentConfiguration());
        base.OnModelCreating(modelBuilder);
    }
}
