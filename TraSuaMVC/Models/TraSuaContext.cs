using System.Data.Entity;

namespace TraSuaMVC.Models
{
    public class TraSuaContext : DbContext
    {
        static TraSuaContext()
        {
            Database.SetInitializer<TraSuaContext>(null);
        }

        public TraSuaContext()
            : base("TraSuaConnection")
        {
        }

        public DbSet<TaiKhoan> TaiKhoans { get; set; }
        public DbSet<SanPham> SanPhams { get; set; }
        public DbSet<DonHang> DonHangs { get; set; }
        public DbSet<ChiTietDonHang> ChiTietDonHangs { get; set; }
    }
}