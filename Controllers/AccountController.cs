using System.Linq;
using System.Web.Mvc;
using DoAnLTW_WebQuanLyTourDuLich.Models;

namespace DoAnLTW_WebQuanLyTourDuLich.Controllers
{
    public class AccountController : Controller
    {
        private Model1 db = new Model1();

        // GET: /Account/Login
        public ActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public ActionResult Login(User_tour model)
        {
            if (ModelState.IsValid)
            {
                var user = db.User_tour.FirstOrDefault(u => u.Username == model.Username && u.Pass_word == model.Pass_word);

                if (user != null)
                {
                    // Đăng nhập thành công
                    Session["Username"] = user.Username;
                    return RedirectToAction("Index", "Home");
                }

                ViewBag.Error = "Sai tên đăng nhập hoặc mật khẩu";
            }

            return View(model);
        }
    }
}
