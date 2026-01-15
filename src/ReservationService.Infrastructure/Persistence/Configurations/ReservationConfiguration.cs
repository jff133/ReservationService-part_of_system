using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ReservationService.Domain.Entities;

namespace ReservationService.Infrastructure.Persistence.Configurations;

public class ReservationConfiguration : IEntityTypeConfiguration<Reservation>
{
    public void Configure(EntityTypeBuilder<Reservation> builder)
    {
        builder.ToTable("reservations");

        builder.HasKey(r => r.Id);

        builder.Property(r => r.Id)
            .HasColumnName("id");

        builder.Property(r => r.UserId)
            .HasColumnName("user_id")
            .IsRequired();

        builder.Property(r => r.ItemType)
            .HasColumnName("item_type")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.Property(r => r.ItemId)
            .HasColumnName("item_id")
            .IsRequired();

        builder.Property(r => r.StartTime)
            .HasColumnName("start_time")
            .IsRequired();

        builder.Property(r => r.EndTime)
            .HasColumnName("end_time");

        builder.Property(r => r.OrderId)
            .HasColumnName("order_id");

        builder.Property(r => r.Status)
            .HasColumnName("status")
            .HasConversion<string>()
            .HasMaxLength(50)
            .IsRequired();

        builder.HasIndex(r => new { r.ItemType, r.ItemId, r.Status });
    }
}
