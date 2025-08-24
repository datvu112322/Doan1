using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using DTO;

namespace DAL
{
    public class DAL_invoice
    {
        public bool Add(HoaDon hd)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    db.HoaDons.Add(hd);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception("Lỗi khi thêm hóa đơn: " + message, ex);
            }
        }       
        public bool Delete(string maHoaDon)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var chiTietList = db.ChiTietHoaDons.Where(ct => ct.MaHoaDon == maHoaDon).ToList();
                    db.ChiTietHoaDons.RemoveRange(chiTietList);
                    var hd = db.HoaDons.FirstOrDefault(h => h.MaHoaDon == maHoaDon);
                    if (hd != null)
                    {
                        db.HoaDons.Remove(hd);
                        db.SaveChanges();
                        return true;
                    }
                    return false; // Không tìm thấy hóa đơn
                }
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception("Lỗi khi xóa hóa đơn: " + message, ex);
            }
        }
        public List<DTO_Invoice> GetInvoicesByDateRange(DateTime fromDate, DateTime toDate)
        {
            using (var db = new QLThuCungEntities1())
            {
                return db.HoaDons
                    .Include(hd => hd.NhanVien)
                    .Include(hd => hd.ChuNuoi)
                    .Where(hd => hd.TrangThaiThanhToan == 1 &&
                                 DbFunctions.TruncateTime(hd.NgayLap) >= fromDate.Date &&
                                 DbFunctions.TruncateTime(hd.NgayLap) <= toDate.Date)
                    .OrderByDescending(hd => hd.NgayLap)
                    .Select(hd => new DTO_Invoice
                    {
                        MaHD = hd.MaHoaDon,
                        MaChuNuoi = hd.MaChuNuoi,
                        TenChuNuoi = hd.ChuNuoi != null ? hd.ChuNuoi.HoTen : "",
                        MaNhanVien = hd.MaNhanVien,
                        TenNhanVien = hd.NhanVien != null ? hd.NhanVien.HoTen : "",
                        NgayLap = hd.NgayLap,
                        ThanhTien = hd.ThanhTien,
                        MaKhuyenMai = hd.MaKhuyenMai,
                        TrangThaiThanhToan = hd.TrangThaiThanhToan
                    })
                    .ToList();
            }
        }
        public List<DTO_Invoice> SearchInvoices(string keyword)
        {
            using (var db = new QLThuCungEntities1())
            {
                keyword = keyword.ToLower();

                return db.HoaDons
                    .Include(hd => hd.NhanVien)
                    .Include(hd => hd.ChuNuoi)
                    .Where(hd => hd.TrangThaiThanhToan == 1 &&
                        (hd.NhanVien.HoTen.ToLower().Contains(keyword)
                         || hd.ChuNuoi.HoTen.ToLower().Contains(keyword)
                         ))
                    .OrderByDescending(hd => hd.NgayLap)
                    .Select(hd => new DTO_Invoice
                    {
                        MaHD = hd.MaHoaDon,
                        NgayLap = hd.NgayLap,
                        MaNhanVien = hd.MaNhanVien,
                        TenNhanVien = hd.NhanVien != null ? hd.NhanVien.HoTen : "",
                        MaChuNuoi = hd.MaChuNuoi,
                        TenChuNuoi = hd.ChuNuoi != null ? hd.ChuNuoi.HoTen : "",
                        ThanhTien = hd.ThanhTien,
                        MaKhuyenMai = hd.MaKhuyenMai,
                        TrangThaiThanhToan = hd.TrangThaiThanhToan
                    })
                    .ToList();
            }
        }

        public List<DTO_Invoice> GetAll()
        {
            using (var db = new QLThuCungEntities1())
            {
                return db.HoaDons
                    .Include(h => h.NhanVien)
                    .Include(h => h.ChuNuoi)
                    .Where(hd => hd.TrangThaiThanhToan == 1)
                    .OrderByDescending(hd => hd.NgayLap)
                    .Select(hd => new DTO_Invoice
                    {
                        MaHD = hd.MaHoaDon,
                        NgayLap = hd.NgayLap,
                        TenNhanVien = hd.NhanVien != null ? hd.NhanVien.HoTen : "",
                        TenChuNuoi = hd.ChuNuoi != null ? hd.ChuNuoi.HoTen : "",
                        ThanhTien = hd.ThanhTien,
                        MaKhuyenMai = hd.MaKhuyenMai
                    })
                    .ToList();
            }
        }
    }
}
