using HaliSahaApi.Models;
using Microsoft.EntityFrameworkCore;

namespace HaliSahaApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        // =========================================================
        // 1. VERİTABANI TABLOLARI (DbSet)
        // =========================================================

        public DbSet<Kullanıcılar> Kullanıcılar { get; set; }
        public DbSet<Sahalar> Sahalar { get; set; }
        public DbSet<Rezervasyonlar> Rezervasyonlar { get; set; }
        public DbSet<MacOyuncusu> MacOyunculari { get; set; }
        public DbSet<Puanlama> Puanlamalar { get; set; }
        public DbSet<Davet> Davetler { get; set; }

        // Grup (Maç) Sohbeti
        public DbSet<MacMesaji> MacMesajlari { get; set; }

        // Birebir Mesajlaşma (DM)
        public DbSet<Mesaj> Mesajlar { get; set; }

        // *** EKLENEN KISIM: TAKİP SİSTEMİ ***
        public DbSet<Takip> Takipler { get; set; }


        // =========================================================
        // 2. İLİŞKİ VE TABLO AYARLARI
        // =========================================================
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // --- A. Tablo İsim Eşleştirmeleri ---
            modelBuilder.Entity<MacOyuncusu>().ToTable("MacOyuncusu");
            modelBuilder.Entity<Puanlama>().ToTable("Puanlama");
            modelBuilder.Entity<Davet>().ToTable("Davetler");
            modelBuilder.Entity<MacMesaji>().ToTable("MacMesajlari");

            // DM tablosu
            modelBuilder.Entity<Mesaj>().ToTable("Mesajlar");

            // Takip tablosu
            modelBuilder.Entity<Takip>().ToTable("Takipler");

            // ---------------------------------------------------------

            // --- B. Saha & Rezervasyon İlişkileri ---
            modelBuilder.Entity<Sahalar>()
                .HasOne(s => s.Kullanıcı)
                .WithMany(k => k.Sahalar)
                .HasForeignKey(s => s.kullanıcı_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rezervasyonlar>()
                .HasOne(r => r.Kullanıcı)
                .WithMany(k => k.Rezervasyonlar)
                .HasForeignKey(r => r.kullanıcı_id)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Rezervasyonlar>()
                .HasOne(r => r.Saha)
                .WithMany(s => s.Rezervasyonlar)
                .HasForeignKey(r => r.saha_id)
                .OnDelete(DeleteBehavior.Cascade);

            // --- C. Maç Kadrosu İlişkisi ---
            modelBuilder.Entity<MacOyuncusu>()
                .HasOne(mo => mo.Rezervasyon)
                .WithMany(r => r.MacOyunculari)
                .HasForeignKey(mo => mo.RezervasyonId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- D. Puanlama İlişkileri ---
            modelBuilder.Entity<Puanlama>()
                .HasOne(p => p.OyVeren)
                .WithMany()
                .HasForeignKey(p => p.OyVerenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Puanlama>()
                .HasOne(p => p.OyAlan)
                .WithMany()
                .HasForeignKey(p => p.OyAlanId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- E. Davet Sistemi İlişkileri ---
            modelBuilder.Entity<Davet>()
                .HasOne(d => d.Gonderen)
                .WithMany()
                .HasForeignKey(d => d.GonderenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Davet>()
                .HasOne(d => d.Alici)
                .WithMany()
                .HasForeignKey(d => d.AliciId)
                .OnDelete(DeleteBehavior.Cascade);

            // --- F. Birebir Mesajlaşma (DM) İlişkileri ---
            modelBuilder.Entity<Mesaj>()
                .HasOne(m => m.Gonderen)
                .WithMany()
                .HasForeignKey(m => m.GonderenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mesaj>()
                .HasOne(m => m.Alici)
                .WithMany()
                .HasForeignKey(m => m.AliciId)
                .OnDelete(DeleteBehavior.Restrict);

            // --- G. Takip Sistemi İlişkileri ---
            modelBuilder.Entity<Takip>()
                .HasOne(t => t.TakipEden)
                .WithMany()
                .HasForeignKey(t => t.TakipEdenId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Takip>()
                .HasOne(t => t.TakipEdilen)
                .WithMany()
                .HasForeignKey(t => t.TakipEdilenId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}