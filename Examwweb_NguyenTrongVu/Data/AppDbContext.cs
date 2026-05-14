using Examwweb_NguyenTrongVu.Models;
using Microsoft.EntityFrameworkCore;

namespace Examwweb_NguyenTrongVu.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<DiaNhac> DiaNhacs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DiaNhac>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.TuaCD).IsRequired().HasMaxLength(250);
                entity.Property(e => e.NgheSi).IsRequired().HasMaxLength(50);
                entity.Property(e => e.GiaBan).IsRequired();
                entity.Property(e => e.SoLuong).IsRequired();
            });
        }
    }
}
