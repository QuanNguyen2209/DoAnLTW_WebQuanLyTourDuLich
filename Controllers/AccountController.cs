// AccountController.cs
// Thêm các using này vào đầu file nếu chưa có
using Newtonsoft.Json;
using System.Linq;
using System.Web.Mvc;
using DoAnLTW_WebQuanLyTourDuLich.Models;

namespace DoAnLTW_WebQuanLyTourDuLich.Controllers
{
    public class AccountController : Controller
    {
        private Model1 db = new Model1();

        [HttpPost]
        public ActionResult Login(string username, string password)
        {
            // Tìm người dùng trong database bằng Email hoặc Username
            // Lưu ý: nên mã hóa mật khẩu trong thực tế
            var foundUser = db.User_tour.FirstOrDefault(u => (u.Email == username || u.Username == username) && u.Pass_word == password);

            if (foundUser != null)
            {
                // 1. Lưu thông tin vào Session để server ghi nhớ
                Session["Username"] = foundUser.Username;
                Session["FullName"] = foundUser.Full_name;

                // 2. Tạo đối tượng để gửi về cho JavaScript
                var userPayload = new { fullName = foundUser.Full_name, email = foundUser.Email };

                // 3. Dùng TempData để truyền dữ liệu qua một lần Redirect
                TempData["LoggedInUser"] = JsonConvert.SerializeObject(userPayload);

                return RedirectToAction("Index", "Home");
            }
            else
            {
                // Nếu sai, gửi thông báo lỗi về
                TempData["Error"] = "Sai tài khoản hoặc mật khẩu";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public ActionResult Logout()
        {
            Session.Clear();
            return RedirectToAction("Index", "Home");
        }
    }
}