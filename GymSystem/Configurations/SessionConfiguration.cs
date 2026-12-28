using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_session_2.Models;

namespace GymSystemC49.Configurations
{
    public class SessionConfiguration : IEntityTypeConfiguration<Session>
    {
        public void Configure(EntityTypeBuilder<Session> builder)
        {
            // Session Capacity : From 1 To 25
            // Session End Date: must be after start date

            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint("SessionCapacity", "Capacity between 1 and 25");
                tb.HasCheckConstraint("SessionEndDate", "EndDate > StartDate");
            });






            builder.HasOne(x => x.Trainer)
    .WithMany(x => x.TrainerSessions)
    .HasForeignKey(x => x.TrainerId)
    .OnDelete(DeleteBehavior.Restrict);


        }
    }
}