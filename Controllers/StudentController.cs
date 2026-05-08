using Microsoft.AspNetCore.Mvc;
using MyWebApp.Models;
using System.Collections.Generic;
using System.Linq;

public class StudentController : Controller
{
    // Biến static để lưu danh sách sinh viên tạm thời trong bộ nhớ
    private static List<Student> RegisteredStudents = new List<Student>();

    // Action GET: Hiển thị trang đăng ký
    [HttpGet]
    public IActionResult Index()
    {
        return View();
    }

    // Action POST: Xử lý dữ liệu khi nhấn "Đăng ký"
    [HttpPost]
    public IActionResult ShowKQ(Student student)
    {
        // 1. Thêm sinh viên mới vào danh sách
        RegisteredStudents.Add(student);

        // 2. Đếm số lượng sinh viên cùng chuyên ngành
        int sameMajorCount = RegisteredStudents.Count(s => s.ChuyenNganh == student.ChuyenNganh);

        // 3. Truyền dữ liệu sang View kết quả qua ViewBag
        ViewBag.MSSV = student.MSSV;
        ViewBag.HoTen = student.HoTen;
        ViewBag.ChuyenNganh = student.ChuyenNganh;
        ViewBag.SameMajorCount = sameMajorCount;

        return View();
    }
}