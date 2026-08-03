using EquipmentRepairApi.Models;
using Microsoft.EntityFrameworkCore;

namespace EquipmentRepairApi.Configurations
{
    public class EquipmentConfiguration : IEntityTypeConfiguration<EquipmentEntity>
    { 
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<EquipmentEntity> builder)
        {
            builder.HasKey(eq => eq.Id);
            
            builder
                .HasMany(eq => eq.Requests)
                .WithOne(req => req.Equipment)
                .HasForeignKey(req => req.EquipmentId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    
    }
}
