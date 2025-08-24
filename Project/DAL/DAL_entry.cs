using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using DTO;

namespace DAL
{
    public class DAL_entry
    {
        public bool Add(PhieuNhap pn)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    db.PhieuNhaps.Add(pn);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception("Lỗi khi thêm phiếu nhập: " + message, ex);
            }
        }
        public bool Delete(string maPhieuNhap)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var chiTietList = db.ChiTietPhieuNhaps.Where(ct => ct.MaPhieuNhap == maPhieuNhap).ToList();
                    db.ChiTietPhieuNhaps.RemoveRange(chiTietList);
                    var pn = db.PhieuNhaps.FirstOrDefault(p => p.MaPhieuNhap == maPhieuNhap);
                    if (pn != null)
                    {
                        db.PhieuNhaps.Remove(pn);
                        db.SaveChanges();
                        return true;
                    }
                    return false; // Không tìm thấy phiếu nhập
                }
            }
            catch (Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception("Lỗi khi xóa phiếu nhập: " + message, ex);
            }
        }
        public List<DTO_Entry> GetEntriesDateRange(DateTime fromDate, DateTime toDate)
        {
            using (var db = new QLThuCungEntities1())
            {
                return db.PhieuNhaps
                    .Include(pn => pn.NhanVien)
                    .Where(pn => DbFunctions.TruncateTime(pn.NgayNhap) >= fromDate.Date &&
                                 DbFunctions.TruncateTime(pn.NgayNhap) <= toDate.Date)
                    .OrderByDescending(pn => pn.NgayNhap)
                    .Select(pn => new DTO_Entry
                    {
                        MaPhieuNhap = pn.MaPhieuNhap,
                        NgayNhap = pn.NgayNhap,
                        MaNhanVien = pn.MaNhanVien,
                        TenNhanVien = pn.NhanVien != null ? pn.NhanVien.HoTen : ""
                    })
                    .ToList();
            }
        }
        public List<DTO_Entry> SearchEntries(string keyword)
        {
            using (var db = new QLThuCungEntities1())
            {
                keyword = keyword.ToLower();

                return db.PhieuNhaps
                    .Include(pn => pn.NhanVien)
                    .Where(pn => pn.NhanVien.HoTen.ToLower().Contains(keyword))
                    .OrderByDescending(pn => pn.NgayNhap)
                    .Select(pn => new DTO_Entry
                    {
                        MaPhieuNhap = pn.MaPhieuNhap,
                        NgayNhap = pn.NgayNhap,
                        MaNhanVien = pn.MaNhanVien,
                        TenNhanVien = pn.NhanVien != null ? pn.NhanVien.HoTen : ""
                    })
                    .ToList();
            }
        }
        public List<DTO_Entry> GetAll()
        {
            using (var db = new QLThuCungEntities1())
            {
                return db.PhieuNhaps
                    .Include(pn => pn.NhanVien)
                    .OrderByDescending(pn => pn.NgayNhap)
                    .Select(pn => new DTO_Entry
                    {
                        MaPhieuNhap = pn.MaPhieuNhap,
                        NgayNhap = pn.NgayNhap,
                        TenNhanVien = pn.NhanVien != null ? pn.NhanVien.HoTen : "",
                        MaNhanVien = pn.MaNhanVien
                    })
                    .ToList();
            }
        }
    }
}
