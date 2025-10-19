using DoAnLTW_WebQuanLyTourDuLich.Models;
using System;
using System.Linq;
using System.Web.Mvc;
using System.Web.Security; // Cần cho FormsAuthentication
using Newtonsoft.Json; // Cần để SerializeObject (đã được sử dụng trong mã gốc)

namespace DoAnLTW_WebQuanLyTourDuLich.Controllers
{
    public class HomeController : Controller
    {
        private Model1 db = new Model1(); // DbContext gắn kết database

        // Action mặc định hiển thị trang chủ
        public ActionResult Index()
        {
            // ... (Giữ nguyên logic kiểm tra TempData) ...
            if (TempData["RegisterError"] != null)
            {
                ViewBag.RegisterError = TempData["RegisterError"].ToString();
            }
            if (TempData["LoginError"] != null)
            {
                ViewBag.LoginError = TempData["LoginError"].ToString();
            }
            return View();
        }

        // 1. ACTION ĐĂNG KÝ (Register)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(string fullName, string email, string phone, string password, string confirm)
        {
            // ... (Giữ nguyên logic Register) ...
            if (password != confirm)
            {
                TempData["RegisterError"] = "Mật khẩu xác nhận không khớp.";
                return RedirectToAction("Index");
            }
            if (db.User_tour.Any(u => u.Email == email))
            {
                TempData["RegisterError"] = "Email này đã được sử dụng. Vui lòng đăng nhập.";
                return RedirectToAction("Index");
            }

            var newUser = new User_tour
            {
                ID_user = Guid.NewGuid().ToString("N").Substring(0, 10),
                Full_name = fullName,
                Email = email,
                // Phone: Đảm bảo số điện thoại không vượt quá giới hạn int (10 số là ổn)
                Phone = int.TryParse(phone, out int p) ? p : 0,
                Username = email.Split('@')[0],
                // RẤT QUAN TRỌNG: MÃ HÓA MẬT KHẨU
                Pass_word = System.Web.Helpers.Crypto.HashPassword(password) // Đã sửa
            };

            db.User_tour.Add(newUser);
            db.SaveChanges();

            TempData["RegisterSuccess"] = "Đăng ký thành công! Hãy đăng nhập.";
            return RedirectToAction("Index");
        }


        // --- SỬA ĐỔI: 2. ACTION ĐĂNG NHẬP (Login) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string username, string password)
        {
            // Bước 1: Tìm người dùng bằng email HOẶC username trước.
            var user = db.User_tour.FirstOrDefault(u => u.Email == username || u.Username == username);

            // Bước 2: Kiểm tra xem người dùng có tồn tại KHÔNG, VÀ mật khẩu nhập vào có đúng không.
            // Dùng Crypto.VerifyHashedPassword để so sánh mật khẩu thô với chuỗi đã mã hóa.
            if (user != null && System.Web.Helpers.Crypto.VerifyHashedPassword(user.Pass_word, password))
            {
                // Đăng nhập thành công!
                FormsAuthentication.SetAuthCookie(user.Username, false);
                Session["Username"] = user.Username;
                Session["FullName"] = user.Full_name;

                // ... (phần còn lại của code xử lý đăng nhập thành công) ...

                return RedirectToAction("Index");
            }
            else
            {
                // Đăng nhập thất bại.
                TempData["LoginError"] = "Tên đăng nhập hoặc mật khẩu không đúng.";
                return RedirectToAction("Index");
            }
        }

        // --- SỬA ĐỔI: 3. ACTION ĐĂNG XUẤT (Logout) ---
        [HttpPost]
        [ValidateAntiForgeryToken] // Bổ sung bảo mật
        public ActionResult Logout()
        {
            // 1. Xóa Forms Authentication Session/Cookie
            FormsAuthentication.SignOut();

            // 2. Xóa các Session tùy chỉnh đã lưu
            Session.Clear();
            Session.Abandon(); // Chấm dứt phiên làm việc

            // 3. Xóa TempData (Đảm bảo dọn dẹp)
            TempData.Clear();

            // Chuyển hướng về trang chủ
            return RedirectToAction("Index");
        }


        // Các Action khác...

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