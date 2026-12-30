using Microsoft.EntityFrameworkCore;
using MVC_session_2.Models;

namespace MVC_session_2.MyGymDbContext
{
    public class GymDbContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
      options.UseSqlServer("Server=.;Database=MyGymDb;Trusted_Connection=True;TrustServerCertificate=True");
        }

        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(GymDbContext).Assembly);
        }

        public DbSet<Trainer> Trainers { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Plan> Plans { get; set; }
        public DbSet<Membership> MemberShips { get; set; }
        public DbSet<Member> Members { get; set; }
    }
}
