using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_BookingService
    {
        public string MaDichVuDat { get; set; }
        public string TenDichVu { get; set; }
        public double GiaTien { get; set; }
        public string TenLoai { get; set; }
        public string TenThuCung { get; set; }
        public string HoTen { get; set; }
        public DateTime NgayDat { get; set; }
        public int TrangThai { get; set; }
        public DTO_BookingService() { }
        public DTO_BookingService(string maDichVuDat, string tenDichVu, double giaTien, string tenLoai, string tenThuCung, string hoTen, DateTime ngayDat, int trangThai)
        => (MaDichVuDat, TenDichVu, GiaTien, TenLoai, TenThuCung, HoTen, NgayDat, TrangThai) = (maDichVuDat, tenDichVu, giaTien, tenLoai, tenThuCung, hoTen, ngayDat, trangThai);
    }
}
