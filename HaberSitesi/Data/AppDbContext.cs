using HaberSitesi.Models;
using Microsoft.EntityFrameworkCore;

namespace HaberSitesi.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// buşekilde veritbanı bağlantısı yapılabilir fakat tavsiye edilmez
        /// </summary>
        //protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //{
        //    if (!optionsBuilder.IsConfigured)
        //    {
        //        optionsBuilder.UseSqlServer("Server=.;Database=HaberSitesiDb;Trusted_Connection=True;TrustServerCertificate=True;");
        //    }
        //}

        public DbSet<Haber> Haberler { get; set; } // <Haber>
        public DbSet<Kategori> Kategoriler { get; set; }
        public DbSet<Yazar> Yazarlar { get; set; }

    }
}
