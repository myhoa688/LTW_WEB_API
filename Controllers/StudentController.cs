using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using VuongThiMyHoa_2380600688.Models;

namespace VuongThiMyHoa_2380600688.Controllers
{
    public class StudentController : Controller
    {
        // Sử dụng static để dữ liệu không bị mất khi chuyển trang trong cùng một phiên làm việc
        private static List<StudentViewModel> students = new List<StudentViewModel>
        {
            new StudentViewModel {
                Id = 1,
                HoTen = "Vương Thị Mỹ Hoa",
                MSSV = "2380600688",
                Lop = "23DIT...",
                HinhAnh = "myhoa.jpg",
                GioiThieu = "Em là sinh viên ngành Công nghệ thông tin."
            }
        };

        // 1. Trang danh sách sinh viên
        public IActionResult List()
        {
            return View(students);
        }

        // 2. Trang Thêm mới (Giao diện)
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // 3. Xử lý Thêm mới (Lưu dữ liệu)
        [HttpPost]
        public IActionResult Add(StudentViewModel newStudent)
        {
            newStudent.Id = students.Max(s => s.Id) + 1;
            students.Add(newStudent);
            return RedirectToAction("List");
        }

        // 4. Trang Chỉnh sửa (Giao diện hiển thị dữ liệu cũ)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student == null) return NotFound();
            return View(student);
        }

        // 5. Xử lý Cập nhật (Lưu dữ liệu đã sửa)
        [HttpPost]
        public IActionResult Edit(StudentViewModel updatedStudent)
        {
            var student = students.FirstOrDefault(s => s.Id == updatedStudent.Id);
            if (student != null)
            {
                student.HoTen = updatedStudent.HoTen;
                student.MSSV = updatedStudent.MSSV;
                student.Lop = updatedStudent.Lop;
                student.GioiThieu = updatedStudent.GioiThieu;
                student.HinhAnh = updatedStudent.HinhAnh;
            }
            return RedirectToAction("List");
        }

        // 6. Xử lý Xóa
        public IActionResult Delete(int id)
        {
            var student = students.FirstOrDefault(s => s.Id == id);
            if (student != null)
            {
                students.Remove(student);
            }
            return RedirectToAction("List");
        }
    }
}