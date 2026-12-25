using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PostBox.Application.Entities;

namespace PostBox.Infrastructure.Persistence.Configurations;

public class IntegrationEventConfiguration : IEntityTypeConfiguration<IntegrationEvent>
{
    public void Configure(EntityTypeBuilder<IntegrationEvent> builder)
    {
        builder.ToTable("integration_events");
        builder.HasKey(e => e.Id);

        builder.Property(e => e.Id).HasColumnName("id");

        builder
            .Property(e => e.EventType)
            .HasColumnName("event_type")
            .IsRequired()
            .HasMaxLength(150);

        builder
            .Property(e => e.SourceSystem)
            .HasColumnName("source_system")
            .IsRequired()
            .HasMaxLength(100);

        builder
            .Property(e => e.Payload)
            .HasColumnName("payload")
            .IsRequired()
            .HasColumnType("nvarchar(max)");

        builder
            .Property(e => e.Status)
            .HasColumnName("status")
            .IsRequired()
            .HasConversion<string>()
            .HasMaxLength(32);

        builder.Property(e => e.CreatedAt).HasColumnName("created_at").IsRequired();

        builder.Property(e => e.UpdatedAt).HasColumnName("updated_at").IsRequired();
    }
}
