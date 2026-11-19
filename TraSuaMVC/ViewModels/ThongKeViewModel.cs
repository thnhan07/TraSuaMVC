using System.Collections.Generic;
using TraSuaMVC.Models;

namespace TraSuaMVC.ViewModels
{
    public class ThongKeViewModel
    {
        public int TongSanPham { get; set; }
        public int TongDonHang { get; set; }
        public decimal TongDoanhThu { get; set; }

        public int DonChoXacNhan { get; set; }
        public int DonDangGiao { get; set; }
        public int DonHoanThanh { get; set; }
        public int DonDaHuy { get; set; }

        public List<DonHang> DonHangMoiNhat { get; set; }
    }
}