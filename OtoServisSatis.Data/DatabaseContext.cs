using Microsoft.EntityFrameworkCore;
using OtoServisSatis.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OtoServisSatis.Data
{
    public class DatabaseContext : DbContext
    {
        public DbSet<Arac> Araclar { get; set; }
        public DbSet<Kullanici> Kullanicilar { get; set; }
        public DbSet<Marka> Markalar { get; set; }
        public DbSet<Musteri> Musteriler { get; set; }
        public DbSet<Randevu> Randevular { get; set; }
        public DbSet<Rol> Roller { get; set; }
        public DbSet<Talep> Talepler { get; set; }
        public DbSet<Satis> Satislar { get; set; }
        public DbSet<Servis> Servisler { get; set; }
        public DbSet<Slider> Sliders { get; set; }
        public DatabaseContext(DbContextOptions<DatabaseContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Fluent API (Genellikle bir nesnenin veya işlemin özelliklerini veya ayarlarını zincirleme(method chaining)
            //bir şekilde yapılandırmanıza olanak tanır.
            //Yapılandırma ve sorgu oluşturma işlemlerinde, özellikle nesne yönelimli dillerde ve veri erişim
            //teknolojilerinde yaygın olarak kullanılır)
            modelBuilder.Entity<Marka>().
                Property(m=>m.Adi).
                IsRequired().
                HasColumnType("varchar(50)");
            modelBuilder.Entity<Rol>().
                Property(m => m.Adi).
                IsRequired().
                HasColumnType("varchar(50)");
            modelBuilder.Entity<Rol>().HasData(new Rol{
                Id = 1,
                Adi = "Admin"
            });
            // Aynı saate iki geçerli randevuyu veritabanı da engeller.
            // 0: Bekliyor, 1: Onaylandi, 4: ServiseAlindi. Reddedilen ve iptal edilenler saati boşaltır.
            modelBuilder.Entity<Randevu>()
                .HasIndex(r => r.Tarih)
                .IsUnique()
                .HasFilter("[Durum] IN (0, 1, 4)");
            base.OnModelCreating(modelBuilder);
        }
    }
}
