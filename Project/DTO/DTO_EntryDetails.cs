using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_EntryDetails
    {
        public string MaPhieuNhap { get; set; }
        public string MaNhanVien { get; set; }
        public string TenNhanVien { get; set; }
        public DateTime NgayNhap { get; set; }
        public double TongTienSP { get; set; }
        public List<DTO_product> DanhSachNhap { get; set; }
    }
}
