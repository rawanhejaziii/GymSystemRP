using GymSystem.DAL.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace GymSystem.DAL.Configurations
{
    public class PlanConfigurations : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            builder.Property(n => n.Name).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(p => p.Price).HasPrecision(10, 2);
            builder.Property(n => n.Description).HasMaxLength(200);
            builder.Property(d => d.CreatedAt).HasDefaultValueSql("GetDate()");
            builder.ToTable(tb => {
                tb.HasCheckConstraint("DurationCheckValue", "DurationDays between 1 and 365");
            }
            );
        }
    }
}
