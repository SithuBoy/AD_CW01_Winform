using AD_CW01_Winform.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace AD_CW01_Winform.Infrastructure.Persistence
{
    internal class HotelDbContext : DbContext
    {
        public HotelDbContext(DbContextOptions<HotelDbContext> options) : base(options){}
        public DbSet<UserAccount> UserAccounts => Set<UserAccount>();
        public DbSet<Customer> Customers => Set<Customer>();
        public DbSet<CustomerContact> CustomerContacts => Set<CustomerContact>();
        public DbSet<Administrator> Administrators => Set<Administrator>();
        public DbSet<RoomType> RoomTypes => Set<RoomType>();
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfigurationsFromAssembly(typeof(HotelDbContext).Assembly);
        }
    }
}
