
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;
using TraSuaMVC.Models;

namespace TraSuaMVC.Controllers
{
    public class GioHangController : Controller
    {
        private List<GioHang> LayGioHang()
        {
            if (Session["GioHang"] == null)
            {
                Session["GioHang"] = new List<GioHang>();
            }

            return (List<GioHang>)Session["GioHang"];
        }

        public ActionResult Index()
        {
            return View(LayGioHang());
        }

        public ActionResult ThemVaoGio(int id)
        {
            using (TraSuaContext db = new TraSuaContext())
            {
                var sanPham = db.SanPhams
                    .FirstOrDefault(x => x.MaSP == id);

                if (sanPham == null)
                {
                    return HttpNotFound();
                }

                var gioHang = LayGioHang();

                var item = gioHang.FirstOrDefault(
                    x => x.MaSP == id
                );

                if (item == null)
                {
                    gioHang.Add(new GioHang
                    {
                        MaSP = sanPham.MaSP,
                        TenSP = sanPham.TenSP,
                        Gia = sanPham.Gia,
                        SoLuong = 1
                    });
                }
                else
                {
                    item.SoLuong++;
                }

                return RedirectToAction("Index");
            }
        }


        [HttpPost]
        public ActionResult DatHang()
        {
            var gioHang = Session["GioHang"] as List<GioHang>;

            if (gioHang == null || !gioHang.Any())
            {
                return RedirectToAction("Index");
            }

            using (TraSuaContext db = new TraSuaContext())
            {
                if (Session["MaTK"] == null)
                {
                    return RedirectToAction("DangNhap", "TaiKhoan");
                }

                int maTK = (int)Session["MaTK"];

                var taiKhoan = db.TaiKhoans
                    .FirstOrDefault(x => x.MaTK == maTK);

                if (taiKhoan == null)
                {
                    return Content("Khong tim thay tai khoan.");
                }

                DonHang donHang = new DonHang
                {
                    MaTK = maTK,
                    NgayDat = System.DateTime.Now,
                    TongTien = gioHang.Sum(x => x.ThanhTien)
                };

                db.DonHangs.Add(donHang);

                db.SaveChanges();

                foreach (var item in gioHang)
                {
                    ChiTietDonHang chiTiet = new ChiTietDonHang
                    {
                        MaDH = donHang.MaDH,
                        MaSP = item.MaSP,
                        SoLuong = item.SoLuong,
                        DonGia = item.Gia
                    };

                    db.ChiTietDonHangs.Add(chiTiet);
                }

                db.SaveChanges();

                Session["GioHang"] = null;
            }

            return RedirectToAction("DatHangThanhCong");
        }


        public ActionResult DatHangThanhCong()
        {
            return View();
        }

        public ActionResult Xoa(int id)
        {
            var gioHang = LayGioHang();

            var item = gioHang.FirstOrDefault(
                x => x.MaSP == id
            );

            if (item != null)
            {
                gioHang.Remove(item);
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult CapNhat(int id, int soLuong)
        {
            var gioHang = LayGioHang();

            var item = gioHang.FirstOrDefault(
                x => x.MaSP == id
            );

            if (item != null)
            {
                if (soLuong > 0)
                {
                    item.SoLuong = soLuong;
                }
                else
                {
                    gioHang.Remove(item);
                }
            }

            return RedirectToAction("Index");
        }
    }
}
