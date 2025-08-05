using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseWeb.Data.Models.Entities;

namespace WarehouseWeb.Data.Configurations;

public class WarehouseConfiguration : IEntityTypeConfiguration<WarehouseEntity>
{
    public void Configure(EntityTypeBuilder<WarehouseEntity> builder)
    {
        builder.HasKey(x => x.Id);
        
        builder.ComplexProperty(
            w => w.Coordinates,
            builder =>
            {
                builder.Property(c => c.Latitude).HasColumnName("Latitude");
                builder.Property(c => c.Longitude).HasColumnName("Longitude");
            });
        
        builder.ComplexProperty(
            w => w.Capacity,
            builder =>
            {
                builder.Property(c => c.Volume).HasColumnName("WholeVolume");
                builder.Property(c => c.Weight).HasColumnName("WholeWeight");
            });
    }
}