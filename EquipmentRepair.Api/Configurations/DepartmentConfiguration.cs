using EquipmentRepairApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRepairApi.Configurations
{
    public class DepartmentConfiguration : IEntityTypeConfiguration<DepartmentEntity>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<DepartmentEntity> builder)
        {
            builder.HasKey(d => d.Id);
        }

    }
}
