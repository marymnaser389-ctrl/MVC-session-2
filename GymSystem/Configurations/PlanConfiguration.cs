using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_session_2.Models;

namespace GymSystemC49.Configurations
{
    public class PlanConfiguration : IEntityTypeConfiguration<Plan>
    {
        public void Configure(EntityTypeBuilder<Plan> builder)
        {
            // CreatedAt => DefaultValue
            builder.Property(x => x.CreatedAt)
                .HasDefaultValueSql("GETDATE()");

            // Plan Duration Days : Must be From 1 To 365 Days
            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("PlanDurationDays", "DurationDays between 1 and 365");
            });
        }
    }
}