using Microsoft.AspNetCore.Mvc;
using buoi_3.Models;
using System.Collections.Generic;
using System.Linq;

namespace buoi_3.Controllers
{
    public class StudentController : Controller
    {
        public static List<Student> dsSV = new List<Student>();
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult ShowKQ(Student sv)
        {
            dsSV.Add(sv);

            int soLuong = dsSV.Count(x => x.ChuyenNganh == sv.ChuyenNganh);
            ViewBag.SoLuong = soLuong;

            return View(sv);
        }
    }
}
