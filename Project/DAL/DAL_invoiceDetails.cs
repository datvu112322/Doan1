using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_invoiceDetails
    {
        public bool Add(ChiTietHoaDon cthd)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    db.ChiTietHoaDons.Add(cthd);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm chi tiết hóa đơn: " + ex.Message);
            }
        }
        public DTO_InvoiceDetails GetInvoiceDetails(string maHoaDon)
        {
            using (var db = new QLThuCungEntities1())
            {
                var hd = db.HoaDons.FirstOrDefault(h => h.MaHoaDon == maHoaDon);
                if (hd == null) return null;

                // Lấy danh sách dịch vụ đặt theo MaHoaDon
                var dichVuList = db.ChiTietHoaDons
                    .Where(ct => ct.MaHoaDon == maHoaDon && ct.Loai == 1)
                    .Select(ct => new DTO_BookingService
                    {
                        MaDichVuDat = ct.MaDichVuDat,
                        TenLoai = ct.DichVuDat.DichVu.LoaiDichVu.TenLoai,
                        TenDichVu = ct.DichVuDat.DichVu.TenDichVu,
                        NgayDat = ct.DichVuDat.NgayDat,
                        GiaTien = ct.DonGia
                    }).ToList();

                // Lấy danh sách sản phẩm theo MaHoaDon
                var sanPhamList = db.ChiTietHoaDons
                    .Where(ct => ct.MaHoaDon == maHoaDon && ct.Loai == 0)
                    .Select(ct => new DTO_product
                    {
                        MaSanPham = ct.MaSanPham,
                        TenSanPham = ct.SanPham.TenSanPham,
                        SoLuongBan = ct.SoLuong,
                        DonGia = ct.DonGia
                    }).ToList();

                // Tính tổng tiền dịch vụ
                double tongTienDV = dichVuList.Sum(dv => dv.GiaTien);
                // Tính tổng tiền sản phẩm
                double tongTienSP = sanPhamList.Sum(sp => sp.DonGia * sp.SoLuongBan);

                // Lấy phần trăm giảm giá nếu có
                double phanTramGiam = 0;
                if (hd.MaKhuyenMai != null)
                    phanTramGiam = hd.KhuyenMai != null ? hd.KhuyenMai.PhanTramKhuyenMai : 0;

                var invoiceDetails = new DTO_InvoiceDetails
                {
                    MaHoaDon = hd.MaHoaDon,
                    MaChuNuoi = hd.MaChuNuoi,
                    MaKhuyenMai = hd.MaKhuyenMai,
                    HoTen = hd.ChuNuoi.HoTen,
                    TenNhanVien = hd.NhanVien.HoTen,
                    NgayLap = hd.NgayLap,
                    DanhSachDichVu = dichVuList,
                    DanhSachSanPham = sanPhamList,
                    TongTienDV = tongTienDV,
                    TongTienSP = tongTienSP,
                    PhanTramGiam = phanTramGiam
                };

                return invoiceDetails;
            }
        }
    }
}
