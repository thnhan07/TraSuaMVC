
using System.Linq;
using System.Web.Mvc;
using TraSuaMVC.Models;

namespace TraSuaMVC.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            using (TraSuaContext db = new TraSuaContext())
            {
                var sanPham = db.SanPhams.ToList();

                return View(sanPham);
            }
        }

        public ActionResult About()
        {
            ViewBag.Message = "Giới thiệu về cửa hàng trà sữa.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Thông tin liên hệ cửa hàng.";
            return View();
        }
    }
}
