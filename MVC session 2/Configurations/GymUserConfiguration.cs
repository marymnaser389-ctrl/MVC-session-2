using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using MVC_session_2.Models;

namespace MVC_session_2.Configurations
{
    public class GymUserConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : GymUser
    {
        public void Configure(EntityTypeBuilder<TEntity> builder)
        {
            builder.ComplexProperty(
                x => x.Address);
        }
    }
}