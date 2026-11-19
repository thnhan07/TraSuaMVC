using System.Linq;
using System.Web.Mvc;
using TraSuaMVC.Models;
using TraSuaMVC.ViewModels;

namespace TraSuaMVC.Controllers
{
    public class AdminController : Controller
    {
        private bool LaAdmin()
        {
            return Session["VaiTro"] != null
                && Session["VaiTro"].ToString() == "Admin";
        }

        public ActionResult Index()
        {
            if (!LaAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            using (TraSuaContext db = new TraSuaContext())
            {
                ThongKeViewModel thongKe = new ThongKeViewModel();

                thongKe.TongSanPham = db.SanPhams.Count();

                thongKe.TongDonHang = db.DonHangs.Count();

                thongKe.TongDoanhThu = db.DonHangs
                    .Where(x => x.TrangThai == "Đã hoàn thành")
                    .Select(x => (decimal?)x.TongTien)
                    .Sum() ?? 0;

                thongKe.DonChoXacNhan = db.DonHangs
                    .Count(x => x.TrangThai == "Chờ xác nhận");

                thongKe.DonDangGiao = db.DonHangs
                    .Count(x => x.TrangThai == "Đang giao");

                thongKe.DonHoanThanh = db.DonHangs
                    .Count(x => x.TrangThai == "Đã hoàn thành");

                thongKe.DonDaHuy = db.DonHangs
                    .Count(x => x.TrangThai == "Đã hủy");

                thongKe.DonHangMoiNhat = db.DonHangs
                    .OrderByDescending(x => x.NgayDat)
                    .Take(5)
                    .ToList();

                return View(thongKe);
            }
        }
    }
}