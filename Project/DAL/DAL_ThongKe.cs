using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using DTO;

namespace DAL
{
    public class DAL_ThongKe
    {
        public List<DTO_ThongKe> ThongKeDoanhThu(DateTime from, DateTime to, string kieuThongKe)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var result = db.Database.SqlQuery<DTO_ThongKe>(
                        "EXEC sp_ThongKeDoanhThu @FromDate = {0}, @ToDate = {1}, @Kieu = {2}",
                        from, to, kieuThongKe
                    ).ToList();

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
        public List<DTO_ThongKe> ThongKeNhapHang(DateTime from, DateTime to, string kieuThongKe)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var result = db.Database.SqlQuery<DTO_ThongKe>(
                        "EXEC sp_ThongKeNhapHang @FromDate = {0}, @ToDate = {1}, @Kieu = {2}",
                        from, to, kieuThongKe
                    ).ToList();

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn thống kê nhập hàng: " + ex.Message);
            }
        }

        public DateTime? GetNgayHoaDonDauTien()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    return db.HoaDons
                             .OrderBy(hd => hd.NgayLap)
                             .Select(hd => (DateTime?)hd.NgayLap)
                             .FirstOrDefault();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }

        public List<DTO_ThongKe> GetTop5NhanVien()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var result = db.HoaDons
                        .GroupBy(hd => new { hd.MaNhanVien, hd.NhanVien.HoTen })
                        .Select(g => new DTO_ThongKe
                        {
                            MaNhanVien = g.Key.MaNhanVien,
                            HoTen = g.Key.HoTen,
                            SoHoaDon = g.Count(),
                            LoaiThongKe = "NhanVien"
                        })
                        .OrderByDescending(x => x.SoHoaDon)
                        .Take(5)
                        .ToList();

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
        public List<DTO_ThongKe> GetTop5DichVu()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var result = db.ChiTietHoaDons
                        .Where(cthd => cthd.Loai == 1 && cthd.MaDichVuDat != null)
                        .GroupBy(cthd => new
                        {
                            maDichVu = cthd.DichVuDat.DichVu.MaDichVu,
                            tenDichVu = cthd.DichVuDat.DichVu.TenDichVu
                        })
                        .Select(g => new DTO_ThongKe
                        {
                            MaDichVu = g.Key.maDichVu,
                            TenDichVu = g.Key.tenDichVu,
                            SoLanSuDung = g.Sum(x => x.SoLuong),
                            LoaiThongKe = "DichVu"
                        })
                        .OrderByDescending(x => x.SoLanSuDung)
                        .Take(5)
                        .ToList();

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }

        public List<DTO_ThongKe> GetTopSanPhamBanChay()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var result = db.ChiTietHoaDons
                        .Where(cthd => cthd.Loai == 0 && cthd.MaSanPham != null)
                        .GroupBy(cthd => new { cthd.MaSanPham, cthd.SanPham.TenSanPham })
                        .Select(g => new DTO_ThongKe
                        {
                            MaSanPham = g.Key.MaSanPham,
                            TenSanPham = g.Key.TenSanPham,
                            SoLuongBan = g.Sum(x => x.SoLuong),
                            LoaiThongKe = "SanPham"
                        })
                        .Where(x => x.SoLuongBan > 0) // Chỉ lấy sản phẩm đã bán
                        .OrderByDescending(x => x.SoLuongBan)
                        .ToList();

                    return result;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
    }
}
