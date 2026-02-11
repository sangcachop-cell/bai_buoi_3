using System.ComponentModel.DataAnnotations;

namespace buoi_3.Models
{
    public class Student
    {
        [Required]
        public string MSSV { get; set; } = "";

        [Required]
        public string HoTen { get; set; } = "";

        public double DiemTB { get; set; }

        [Required]
        public string ChuyenNganh { get; set; } = "";
    }
}
