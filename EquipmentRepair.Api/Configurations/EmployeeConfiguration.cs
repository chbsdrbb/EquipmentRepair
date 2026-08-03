using EquipmentRepairApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRepairApi.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<EmployeeEntity>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<EmployeeEntity> builder)
        {
            builder.HasKey(em => em.Id);

            builder
                .HasMany(em => em.Requests)
                .WithOne(req => req.Employee)
                .HasForeignKey(req => req.EmployeeId)
                .OnDelete(DeleteBehavior.SetNull);
        }

    }
}
