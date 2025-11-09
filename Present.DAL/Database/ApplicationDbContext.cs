using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Present.DAL.Entities;

namespace Present.DAL.Database
{
    public class ApplicationDbContext : IdentityDbContext<Kada>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Kada> Kada { get; set; }
        public DbSet<Kashaf> Kashaf { get; set; }
        public DbSet<We7da> We7da { get; set; }
        public DbSet<AttendenceSession> Sessions { get; set; }
        public DbSet<AttendenceRecord> Records { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<AttendenceRecord>()
                .HasOne(r => r.Session)
                .WithMany(s => s.Records)
                .HasForeignKey(r => r.SessionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<AttendenceRecord>()
                .HasOne(r => r.Kashaf)
                .WithMany()
                .HasForeignKey(r => r.KashafId)
                .OnDelete(DeleteBehavior.Restrict);
        }

    }
}
