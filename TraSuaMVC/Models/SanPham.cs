using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TraSuaMVC.Models
{
    [Table("SanPham")]
    public class SanPham
    {
        [Key]
        public int MaSP { get; set; }

        [Required]
        [StringLength(100)]
        public string TenSP { get; set; }

        public decimal Gia { get; set; }

        [StringLength(500)]
        public string MoTa { get; set; }

        [StringLength(255)]
        public string HinhAnh { get; set; }
    }
}