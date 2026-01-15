using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationService.Domain.Entities;

namespace ReservationService.Infrastructure.Persistence.Configurations;

public class HookahConfiguration : IEntityTypeConfiguration<Hookah>
{
    public void Configure(EntityTypeBuilder<Hookah> builder)
    {
        builder.ToTable("hookahs");

        builder.HasKey(h => h.Id);

        builder.Property(h => h.Id)
            .HasColumnName("id");

        builder.Property(h => h.Name)
            .HasColumnName("name")
            .HasMaxLength(256)
            .IsRequired();

        builder.HasIndex(h => h.Name)
            .IsUnique();

        builder.Property(h => h.Price)
            .HasColumnName("price")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(h => h.Type)
            .HasColumnName("type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(h => h.StockQuantity)
            .HasColumnName("stock_quantity")
            .IsRequired();

        builder.Property(h => h.HourlyRate)
            .HasColumnName("hourly_rate")
            .HasPrecision(18, 2)
            .IsRequired();

        builder.Property(h => h.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();
    }
}
