using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TraSuaMVC.Models
{
    [Table("DonHang")]
    public class DonHang
    {
        [Key]
        public int MaDH { get; set; }

        public int MaTK { get; set; }

        public DateTime? NgayDat { get; set; }

        public decimal TongTien { get; set; }

        public string TrangThai { get; set; }
    }
}