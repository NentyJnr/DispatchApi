using Microsoft.EntityFrameworkCore;
using DispatchApi.Models;

namespace DispatchApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<RoadEdge> RoadEdges { get; set; }
        public DbSet<CallerRecord> CallerRecords { get; set; }  
        public DbSet<PhoneRecord> PhoneRecords { get; set; }

        public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var entries = ChangeTracker.Entries<BaseEntity>();

            foreach (var entry in entries)
            {
                if (entry.State == EntityState.Added)
                {
                    entry.Entity.CreatedAt = DateTime.UtcNow;
                }

                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.UpdatedAt = DateTime.UtcNow;
                }
            }

            return await base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(new User
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Username = "admin",
                PasswordHash = "$2a$11$QQQF/pzF0dNNdC38YXUNTOhCRJ5qHQrpmCPNgtf9U8ky3K4VbRV1W",
                Role = "Admin"
            });
        }
    }
}