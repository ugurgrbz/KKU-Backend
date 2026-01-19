using Microsoft.EntityFrameworkCore;
using KampusApi.Models;

namespace KampusApi
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {

        }
        public DbSet<Ogrenci> Ogrenciler { get; set; }
        public DbSet<Esya> Esyalar { get; set; }
        public DbSet<Talep> Talepler { get; set; }
        public DbSet<Duyuru> Duyurular { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Talep>()
                .HasOne(t => t.Esya)
                .WithMany()
                .HasForeignKey(t => t.EsyaId);
        }

    }
}
