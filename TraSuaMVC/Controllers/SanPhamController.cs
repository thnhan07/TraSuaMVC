
using System.Linq;
using System.Web.Mvc;
using TraSuaMVC.Models;

namespace TraSuaMVC.Controllers
{
    public class SanPhamController : Controller
    {
        private bool LaAdmin()
        {
            return Session["VaiTro"] != null
                && Session["VaiTro"].ToString() == "Admin";
        }

        public ActionResult Index()
        {
            if (!LaAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            using (TraSuaContext db = new TraSuaContext())
            {
                var sanPham = db.SanPhams.ToList();
                return View(sanPham);
            }
        }

        public ActionResult Details(int id)
        {
            using (TraSuaContext db = new TraSuaContext())
            {
                var sanPham = db.SanPhams
                    .FirstOrDefault(x => x.MaSP == id);

                if (sanPham == null)
                    return HttpNotFound();

                return View(sanPham);
            }
        }

        public ActionResult Create()
        {
            if (!LaAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SanPham sanPham)
        {
            if (!LaAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (!ModelState.IsValid)
                return View(sanPham);

            using (TraSuaContext db = new TraSuaContext())
            {
                db.SanPhams.Add(sanPham);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        public ActionResult Edit(int id)
        {
            if (!LaAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            using (TraSuaContext db = new TraSuaContext())
            {
                var sanPham = db.SanPhams
                    .FirstOrDefault(x => x.MaSP == id);

                if (sanPham == null)
                    return HttpNotFound();

                return View(sanPham);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SanPham sanPham)
        {
            if (!LaAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            if (!ModelState.IsValid)
                return View(sanPham);

            using (TraSuaContext db = new TraSuaContext())
            {
                var sp = db.SanPhams
                    .FirstOrDefault(x => x.MaSP == sanPham.MaSP);

                if (sp == null)
                    return HttpNotFound();

                sp.TenSP = sanPham.TenSP;
                sp.Gia = sanPham.Gia;
                sp.MoTa = sanPham.MoTa;
                sp.HinhAnh = sanPham.HinhAnh;

                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id)
        {
            if (!LaAdmin())
                return RedirectToAction("DangNhap", "TaiKhoan");

            using (TraSuaContext db = new TraSuaContext())
            {
                var sanPham = db.SanPhams
                    .FirstOrDefault(x => x.MaSP == id);

                if (sanPham == null)
                    return HttpNotFound();

                bool daDuocDat = db.ChiTietDonHangs
                    .Any(x => x.MaSP == id);

                if (daDuocDat)
                {
                    TempData["ThongBao"] =
                        "Không thể xóa sản phẩm đã có trong đơn hàng.";

                    return RedirectToAction("Index");
                }

                db.SanPhams.Remove(sanPham);
                db.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
