using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using WarehouseWeb.Data.Models.Entities;

namespace WarehouseWeb.Data.Configurations;

public class DeliveryConfiguration : IEntityTypeConfiguration<DeliveryEntity>
{
    public void Configure(EntityTypeBuilder<DeliveryEntity> builder)
    {
        builder.HasKey(d => d.Id);

        builder.HasOne(d => d.Order)
            .WithOne(o => o.Delivery)
            .HasForeignKey<DeliveryEntity>(d => d.OrderId);
    }
}