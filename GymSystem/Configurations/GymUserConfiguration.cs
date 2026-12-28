using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_session_2.Models;

namespace MVC_session_2.Configurations
{
    public class GymUserConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : GymUser
    {
        public void Configure(EntityTypeBuilder<TEntity> builder)
        {

            builder.Property(x => x.Name).HasColumnType("varchar").HasMaxLength(50);

            builder.Property(x => x.Phone).HasColumnType("varchar").HasMaxLength(11);

            builder.HasIndex(x => x.Phone).IsUnique();
            builder.HasIndex(x => x.Email).IsUnique();
            builder.Property(x => x.Email).HasColumnType("varchar").HasMaxLength(100);

            builder.ComplexProperty(
                x => x.Address);





            builder.ToTable(tb =>
            {
                tb.HasCheckConstraint($"{typeof(TEntity).Name}_CheckEmail",
                    "Email LIKE '_%@_%._%'");

                tb.HasCheckConstraint($"{typeof(TEntity).Name}_CheckPhone",
                    "LEN(Phone) = 11 AND Phone LIKE '01[0125]%' AND Phone NOT LIKE '%[^0-9]%'");
            });
        }
    }
}






