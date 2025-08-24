using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_InvoiceDetails
    {
        public string MaHoaDon { get; set; }
        public string MaChuNuoi { get; set; }
        public string MaKhuyenMai { get; set; }
        public string HoTen { get; set; }
        public string TenNhanVien { get; set; }
        public DateTime NgayLap { get; set; }
        public List<DTO_BookingService> DanhSachDichVu { get; set; }
        public List<DTO_product> DanhSachSanPham { get; set; }
        public double TongTienDV { get; set; }
        public double TongTienSP { get; set; }
        public double PhanTramGiam { get; set; }
    }
}
