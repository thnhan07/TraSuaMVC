
using System.ComponentModel.DataAnnotations;

namespace TraSuaMVC.ViewModels
{
    public class DangKyViewModel
    {
        [Required]
        [StringLength(50)]
        public string TenDangNhap { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }

        [Required]
        [StringLength(100, MinimumLength = 6)]
        public string MatKhau { get; set; }

        [Required]
        [Compare("MatKhau")]
        public string NhapLaiMatKhau { get; set; }
    }
}
