using Microsoft.EntityFrameworkCore;
using Gym.Entities;

namespace Gym.DAL
{
    public class GymDbContext : DbContext
    {
        // --- BỔ SUNG 2 CONSTRUCTOR NÀY ĐỂ SỬA LỖI ---

        // 1. Constructor mặc định (Để BaseBLL có thể new GymDbContext() được)
        public GymDbContext()
        {
        }
        public virtual DbSet<UserAccount> UserAccounts { get; set; }
        // 2. Constructor nhận Options (Để Program.cs có thể truyền ConnectionString vào)
        public GymDbContext(DbContextOptions<GymDbContext> options) : base(options)
        {
        }

        // --------------------------------------------------

        public DbSet<UserAccount> Users { get; set; }
        public DbSet<Member> Members { get; set; }
        public DbSet<Staff> Staffs { get; set; }
        public DbSet<GymPackage> Packages { get; set; }
        public DbSet<Equipment> Equipments { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        public DbSet<Schedule> Schedules { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // KẾT NỐI VÀO DATABASE "GYMNEW" TRÊN SERVER "LocalDB"
                optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=GYMNEW;Integrated Security=True;TrustServerCertificate=True");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Transaction>()
                .HasOne(t => t.Member)
                .WithMany()
                .HasForeignKey(t => t.MemberID)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}