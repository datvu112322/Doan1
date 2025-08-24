using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace DAL
{
    public class DAL_bookSV
    {
        public List<DichVuDat> GetAll()
        {
            try
            {
                using(var db = new QLThuCungEntities1())
                {
                    return db.DichVuDats.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
        public List<DTO_BookingService> GetDichVuDangLamByChuNuoi(string maChuNuoi)
        {
            using (var db = new QLThuCungEntities1())
            {
                return db.DichVuDats
                    .Where(dvdat => dvdat.TrangThai == 1 && dvdat.ThuCung.MaChuNuoi == maChuNuoi)
                    .Select(dvdat => new DTO_BookingService
                    {
                        MaDichVuDat = dvdat.MaDichVuDat,
                        TenDichVu = dvdat.DichVu.TenDichVu,
                        GiaTien = dvdat.DichVu.GiaTien,
                        TenLoai = dvdat.ThuCung.LoaiThuCung.TenLoai,
                        TenThuCung = dvdat.ThuCung.TenThuCung,
                        HoTen = dvdat.ThuCung.ChuNuoi.HoTen,
                        NgayDat = dvdat.NgayDat,
                        TrangThai = dvdat.TrangThai
                    })
                    .ToList();
            }
        }

        public string GenerateBookSVCode()
        {
            using (var db = new QLThuCungEntities1())
            {
                try
                {
                    var result = db.Database.SqlQuery<string>("EXEC sp_CreateServiceOrdeID").FirstOrDefault();

                    // Kiểm tra nếu kết quả là null hoặc có lỗi
                    if (result == null)
                    {
                        throw new Exception("Không thể sinh mã mới. Vui lòng thử lại.");
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    // Bắt lỗi từ thủ tục SQL
                    throw new Exception("Lỗi khi lấy mã đặt dịch vụ: " + ex.Message);
                }
            }
        }
        public List<DTO_BookingService> GetChiTietDichVuDat(string maChuNuoi, DateTime? ngayDat = null, string timKiem = null)
        {
            using (var db = new QLThuCungEntities1())
            {
                try
                {
                    // Bảo vệ ngày không hợp lệ cho SQL Server
                    if (ngayDat.HasValue && ngayDat.Value < new DateTime(1753, 1, 1))
                        ngayDat = new DateTime(1753, 1, 1);

                    string sql = "EXEC sp_GetChiTietDichVuDat @MaChuNuoi, @NgayDat, @TimKiem";

                    var paramMaChuNuoi = new SqlParameter("@MaChuNuoi", maChuNuoi ?? (object)DBNull.Value);
                    var paramNgayDat = new SqlParameter("@NgayDat", ngayDat.HasValue ? (object)ngayDat.Value : DBNull.Value);
                    var paramTimKiem = new SqlParameter("@TimKiem", !string.IsNullOrWhiteSpace(timKiem) ? (object)timKiem : DBNull.Value);

                    return db.Database.SqlQuery<DTO_BookingService>(
                        sql, paramMaChuNuoi, paramNgayDat, paramTimKiem
                    ).ToList();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Lỗi DAL_BookSV.GetChiTietDichVuDat: " + ex.Message);
                    return new List<DTO_BookingService>();
                }
            }
        }

        public bool Add(DichVuDat dichVuDat)
        {
            if (dichVuDat == null)
                throw new ArgumentNullException(nameof(dichVuDat));

            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    // Kiểm tra nếu thú cưng đã có dịch vụ trùng tên và trạng thái khác 2
                    bool isDuplicate = db.DichVuDats.Any(d =>
                        d.MaThuCung == dichVuDat.MaThuCung && d.MaDichVu == dichVuDat.MaDichVu && d.TrangThai != 2);

                    if (isDuplicate)
                        throw new Exception("Thú cưng này đã có dịch vụ trùng tên và chưa hoàn thành (TrangThai khác 2).");

                    // Gán mã và trạng thái mặc định
                    dichVuDat.MaDichVuDat = GenerateBookSVCode();
                    dichVuDat.TrangThai = 0;  // Trạng thái 'đang chờ'

                    db.DichVuDats.Add(dichVuDat);
                    db.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi đặt dịch vụ: " + ex.Message);
            }
        }

        public bool UpdateTrangThai(string maDVD, int trangThaiMoi)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var dv = db.DichVuDats.FirstOrDefault(d => d.MaDichVuDat == maDVD);
                    if (dv != null)
                    {
                        dv.TrangThai = trangThaiMoi;
                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }

        public bool Delete(string maDVD)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var dvd = db.DichVuDats.FirstOrDefault(ddv => ddv.MaDichVuDat == maDVD);
                    if (dvd != null)
                    {
                        db.DichVuDats.Remove(dvd);
                        db.SaveChanges();
                        return true;
                    }
                    else
                    {
                        throw new Exception("Mã đặt dịch vụ không tồn tại trong cơ sở dữ liệu.");
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa: " + ex.Message);
            }
        }
    }
}
