using System.Linq;
using System.Web.Mvc;
using TraSuaMVC.Models;
using TraSuaMVC.ViewModels;

namespace TraSuaMVC.Controllers
{
    public class DonHangController : Controller
    {
        private bool LaAdmin()
        {
            return Session["VaiTro"] != null
                && Session["VaiTro"].ToString() == "Admin";
        }

        public ActionResult QuanLy()
        {
            if (!LaAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            using (TraSuaContext db = new TraSuaContext())
            {
                var donHang = db.DonHangs
                    .OrderByDescending(x => x.NgayDat)
                    .ToList();

                return View(donHang);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult CapNhatTrangThai(int id, string trangThai)
        {
            if (!LaAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            string[] trangThaiHopLe =
            {
                "Chờ xác nhận",
                "Đang chuẩn bị",
                "Đang giao",
                "Đã hoàn thành",
                "Đã hủy"
            };

            if (!trangThaiHopLe.Contains(trangThai))
            {
                return RedirectToAction("QuanLy");
            }

            using (TraSuaContext db = new TraSuaContext())
            {
                var donHang = db.DonHangs
                    .FirstOrDefault(x => x.MaDH == id);

                if (donHang == null)
                {
                    return HttpNotFound();
                }

                donHang.TrangThai = trangThai;
                db.SaveChanges();
            }

            return RedirectToAction("QuanLy");
        }
        public ActionResult Index()
        {
            if (Session["MaTK"] == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            int maTK = (int)Session["MaTK"];

            using (TraSuaContext db = new TraSuaContext())
            {
                var donHang = db.DonHangs
                    .Where(x => x.MaTK == maTK)
                    .OrderByDescending(x => x.NgayDat)
                    .ToList();

                return View(donHang);
            }
        }

        public ActionResult ChiTiet(int id)
        {
            if (Session["MaTK"] == null)
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            int maTK = (int)Session["MaTK"];

            using (TraSuaContext db = new TraSuaContext())
            {
                var donHang = db.DonHangs
                    .FirstOrDefault(x => x.MaDH == id && x.MaTK == maTK);

                if (donHang == null)
                {
                    return HttpNotFound();
                }

                var chiTiet = (from ct in db.ChiTietDonHangs
                               join sp in db.SanPhams
                               on ct.MaSP equals sp.MaSP
                               where ct.MaDH == id
                               select new ChiTietDonHangViewModel
                               {
                                   MaSP = sp.MaSP,
                                   TenSP = sp.TenSP,
                                   SoLuong = ct.SoLuong,
                                   DonGia = ct.DonGia
                               }).ToList();

                ViewBag.DonHang = donHang;

                return View(chiTiet);
            }
        }

        public ActionResult ChiTietAdmin(int id)
        {
            if (!LaAdmin())
            {
                return RedirectToAction("DangNhap", "TaiKhoan");
            }

            using (TraSuaContext db = new TraSuaContext())
            {
                var donHang = db.DonHangs
                    .FirstOrDefault(x => x.MaDH == id);

                if (donHang == null)
                {
                    return HttpNotFound();
                }

                var chiTiet = (from ct in db.ChiTietDonHangs
                               join sp in db.SanPhams
                               on ct.MaSP equals sp.MaSP
                               where ct.MaDH == id
                               select new ChiTietDonHangViewModel
                               {
                                   MaSP = sp.MaSP,
                                   TenSP = sp.TenSP,
                                   SoLuong = ct.SoLuong,
                                   DonGia = ct.DonGia
                               }).ToList();

                ViewBag.DonHang = donHang;

                return View("ChiTiet", chiTiet);
            }
        }
    }
}