
using System;
using System.Linq;
using System.Security.Cryptography;
using System.Web.Mvc;
using TraSuaMVC.Models;
using TraSuaMVC.ViewModels;

namespace TraSuaMVC.Controllers
{
    public class TaiKhoanController : Controller
    {
        private string TaoMatKhauHash(string matKhau)
        {
            byte[] salt = new byte[16];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            using (var pbkdf2 = new Rfc2898DeriveBytes(
                matKhau, salt, 100000))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                return Convert.ToBase64String(salt)
                    + "."
                    + Convert.ToBase64String(hash);
            }
        }

        private bool KiemTraMatKhau(
            string matKhau, string matKhauHash)
        {
            try
            {
                string[] parts = matKhauHash.Split('.');

                if (parts.Length != 2)
                    return false;

                byte[] salt =
                    Convert.FromBase64String(parts[0]);

                byte[] hashCu =
                    Convert.FromBase64String(parts[1]);

                using (var pbkdf2 = new Rfc2898DeriveBytes(
                    matKhau, salt, 100000))
                {
                    byte[] hashMoi = pbkdf2.GetBytes(32);

                    return
                        System.Linq.Enumerable.SequenceEqual(
                            hashCu, hashMoi);
                }
            }
            catch
            {
                return false;
            }
        }

        public ActionResult DangKy()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(DangKyViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (TraSuaContext db = new TraSuaContext())
            {
                bool daTonTai = db.TaiKhoans.Any(
                    x => x.TenDangNhap == model.TenDangNhap);

                if (daTonTai)
                {
                    ModelState.AddModelError(
                        "TenDangNhap",
                        "Tên đăng nhập đã tồn tại.");

                    return View(model);
                }

                TaiKhoan taiKhoan = new TaiKhoan
                {
                    TenDangNhap = model.TenDangNhap,
                    HoTen = model.HoTen,
                    MatKhau = TaoMatKhauHash(model.MatKhau),
                    VaiTro = "KhachHang"
                };

                db.TaiKhoans.Add(taiKhoan);
                db.SaveChanges();
            }

            return RedirectToAction("DangNhap");
        }

        public ActionResult DangNhap()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(DangNhapViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            using (TraSuaContext db = new TraSuaContext())
            {
                var taiKhoan = db.TaiKhoans.FirstOrDefault(
                    x => x.TenDangNhap == model.TenDangNhap);

                if (taiKhoan == null ||
                    !KiemTraMatKhau(
                        model.MatKhau, taiKhoan.MatKhau))
                {
                    ModelState.AddModelError(
                        "",
                        "Tên đăng nhập hoặc mật khẩu không đúng.");

                    return View(model);
                }

                Session["MaTK"] = taiKhoan.MaTK;
                Session["HoTen"] = taiKhoan.HoTen;
                Session["VaiTro"] = taiKhoan.VaiTro;
            }

            return RedirectToAction("Index", "Home");
        }

        public ActionResult DangXuat()
        {
            Session.Clear();

            return RedirectToAction("Index", "Home");
        }
    }
}
