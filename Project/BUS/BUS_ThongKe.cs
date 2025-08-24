using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;


namespace BUS
{
    public class BUS_ThongKe
    {
        DAL_ThongKe dal_thongKe = new DAL_ThongKe();
        public List<DTO_ThongKe> ThongKeDoanhThu(DateTime from, DateTime to, string kieuThongKe) 
            => dal_thongKe.ThongKeDoanhThu(from, to, kieuThongKe);
        public List<DTO_ThongKe> ThongKeDoanhThuNhapSanPham(DateTime from, DateTime to, string kieuThongKe)
            => dal_thongKe.ThongKeNhapHang(from, to, kieuThongKe);
        public DateTime? DoanhThuHoaDonBan()
            => dal_thongKe.GetNgayHoaDonDauTien();
        public List<DTO_ThongKe> LayTop5NhanVien()
            => dal_thongKe.GetTop5NhanVien();
        public List<DTO_ThongKe> LayTop5DichVu()
            => dal_thongKe.GetTop5DichVu();
        public List<DTO_ThongKe> LayDanhSachSanPhamTieuThu()
            => dal_thongKe.GetTopSanPhamBanChay();
    }
}
