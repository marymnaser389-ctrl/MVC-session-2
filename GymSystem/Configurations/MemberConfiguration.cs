using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_session_2.Models;

namespace MVC_session_2.Configurations
{
    public class MemberConfiguration : GymUserConfiguration<Member> ,IEntityTypeConfiguration<Member>
    {
        public new void Configure(EntityTypeBuilder<Member> builder)
        {

            base.Configure(builder);


            builder.Property(x => x.CreatedAt)
           .HasDefaultValueSql("GETDATE()");

           



        }
    }
}
