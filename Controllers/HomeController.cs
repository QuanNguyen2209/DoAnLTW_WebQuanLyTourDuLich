using DoAnLTW_WebQuanLyTourDuLich.Models;
using System;
using System.Web.Mvc;

namespace DoAnLTW_WebQuanLyTourDuLich.Controllers
{
    public class HomeController : Controller
    {
        private Model1 db = new Model1(); // DbContext gắn kết database

        public ActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Register(string fullName, string email, string phone, string password, string confirm)
        {
            if (password != confirm)
            {
                TempData["RegisterError"] = "Mật khẩu không khớp.";
                return RedirectToAction("Index");
            }

            // Kiểm tra trùng email hoặc tên người dùng nếu cần (có thể mở rộng)

            // Tạo user mới
            var newUser = new User_tour
            {
                ID_user = Guid.NewGuid().ToString("N").Substring(0, 10), // ID random 10 ký tự
                Full_name = fullName,
                Email = email,
                Phone = int.TryParse(phone, out int p) ? p : 0,
                Username = email.Split('@')[0], // Tạo username từ email
                Pass_word = password // ❗ Có thể mã hóa SHA256 ở đây
            };

            db.User_tour.Add(newUser);
            db.SaveChanges();

            TempData["RegisterSuccess"] = "Đăng ký thành công! Hãy đăng nhập.";
            return RedirectToAction("Index");
        }

        public ActionResult About()
        {
            ViewBag.Message = "Your application description page.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Your contact page.";
            return View();
        }
    }
}
