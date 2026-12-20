using Lojistik.Entities;
using Microsoft.EntityFrameworkCore;

namespace Lojistik.Infrastructure
{
    public class LojistikDbContext : DbContext
    {
        public LojistikDbContext()
        {
        }

        public LojistikDbContext(DbContextOptions<LojistikDbContext> options)
            : base(options)
        {
        }

        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Arac> Araclar { get; set; }
        public DbSet<Sofor> Soforler { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Sevkiyat> Sevkiyatlar { get; set; }

        public DbSet<SystemLog> SystemLogs { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // .env dosyasından okuma
                string connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION");
                
                // Eğer .env okunamazsa veya boşsa varsayılan (hardcoded) değeri kullan (Fallback)
                if (string.IsNullOrEmpty(connectionString))
                {
                    connectionString = "Server=localhost\\SQLEXPRESS;Database=LojistikDb;Trusted_Connection=True;TrustServerCertificate=True;";
                }

                optionsBuilder.UseSqlServer(connectionString);
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Tablo isimlerini tekil/çoğul ayarlamaları
            modelBuilder.Entity<Kullanici>().ToTable("kullanici");
            modelBuilder.Entity<Arac>().ToTable("arac");
            modelBuilder.Entity<Sofor>().ToTable("sofor");
            modelBuilder.Entity<Musteri>().ToTable("musteri");
            modelBuilder.Entity<Sevkiyat>().ToTable("sevkiyat");
            // Primary Key tanımları (EF Core Convention ile zaten algılanır ama garanti olsun)
            modelBuilder.Entity<Kullanici>().HasKey(k => k.KullaniciId);
            modelBuilder.Entity<Arac>().HasKey(a => a.AracId);
            modelBuilder.Entity<Sofor>().HasKey(s => s.SoforId);
            modelBuilder.Entity<Musteri>().HasKey(m => m.MusteriId);
            modelBuilder.Entity<Sevkiyat>().HasKey(s => s.SevkiyatId);

            // İlişkiler
            modelBuilder.Entity<Sevkiyat>()
                .HasOne(s => s.Musteri)
                .WithMany()
                .HasForeignKey(s => s.MusteriId);

            modelBuilder.Entity<Sevkiyat>()
                .HasOne(s => s.Arac)
                .WithMany()
                .HasForeignKey(s => s.AracId);

            modelBuilder.Entity<Sevkiyat>()
                .HasOne(s => s.Sofor)
                .WithMany()
                .HasForeignKey(s => s.SoforId);

            modelBuilder.Entity<Kullanici>()
                .HasOne(k => k.Sofor)
                .WithMany()
                .HasForeignKey(k => k.SoforId);

            modelBuilder.Entity<SystemLog>().ToTable("system_log");
            modelBuilder.Entity<SystemLog>().HasKey(l => l.SystemLogId);
        }
    }
}
