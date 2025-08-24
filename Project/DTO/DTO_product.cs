using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_product
    {
        public string MaSanPham { get; set; }
        public string MaLoaiSanPham { get; set; }
        public string TenSanPham { get; set; }
        public string TenLoai { get; set; }
        public string MoTaLoai { get; set; }
        public string DonViTinh { get; set; }
        public double DonGia { get; set; }
        public DateTime? HanSuDung { get; set; }
        public int SoLuongTon { get; set; }
        public int SoLuongMua { get; set; }
        public int SoLuongBan { get; set; }
        public string MaNhaCungCap { get; set; }
        public string TenNhaCungCap { get; set; }
    }
}
