using Microsoft.AspNetCore.Mvc;
using NgoGiaHuy_BT3.Models;

namespace NgoGiaHuy_BT3.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        // 2. Xử lý khi nhấn nút Đăng ký (POST)
        [HttpPost]
        public IActionResult Index(StudentViewModel sv)
        {
            // Chuyển hướng sang trang ShowKQ và gửi kèm dữ liệu sinh viên
            return RedirectToAction("ShowKQ", sv);
        }

        // 3. Trang hiển thị kết quả
        public IActionResult ShowKQ(StudentViewModel sv)
        {
            // Giả lập số lượng SV cùng ngành (vì chưa học Database nên mình giả định 1 con số)
            ViewBag.SoLuongCungNganh = new Random().Next(10, 50);
            return View(sv);
        }
    }
}
