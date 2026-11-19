
using System.ComponentModel.DataAnnotations;

namespace TraSuaMVC.ViewModels
{
    public class DangNhapViewModel
    {
        [Required]
        public string TenDangNhap { get; set; }

        [Required]
        public string MatKhau { get; set; }
    }
}
