using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data.SqlClient;
using System.Data;

namespace DAL
{
    public class DAL_employee 
    {

        QLThuCungEntities1 db = new QLThuCungEntities1();

        public List<NhanVien> GetAll()
        {
            try
            {
                return db.NhanViens.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
        public bool Add(NhanVien nv)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    // Gọi stored procedure để lấy mã nhân viên mới
                    var result = db.Database.SqlQuery<string>("EXEC GetNextEmployeeCode").FirstOrDefault();

                    if (string.IsNullOrEmpty(result))
                    {
                        throw new Exception("Không thể sinh mã nhân viên mới. Vui lòng thử lại.");
                    }

                    nv.MaNhanVien = result;

                    db.NhanViens.Add(nv);
                    db.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm nhân viên: " + ex.Message);
            }
        }

        public bool Update(NhanVien nv)
        {
            try
            {
                var existingNV = db.NhanViens.Find(nv.MaNhanVien);
                if (existingNV != null)
                {
                    existingNV.HoTen = nv.HoTen;
                    existingNV.GioiTinh = nv.GioiTinh;
                    existingNV.NgaySinh = nv.NgaySinh;
                    existingNV.SoDienThoai = nv.SoDienThoai;
                    existingNV.Email = nv.Email;
                    existingNV.DiaChi = nv.DiaChi;         
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật nhân viên: " + ex.Message);
            }
        }

        public bool Delete(string maNV)
        {
            try
            {
                var nv = db.NhanViens.FirstOrDefault(n => n.MaNhanVien == maNV);
                if (nv != null)
                {
                    db.NhanViens.Remove(nv);
                    db.SaveChanges();
                    return true;
                }
                else
                {
                    throw new Exception("Mã nhân viên không tồn tại trong cơ sở dữ liệu.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa nhân viên: " + ex.Message);
            }
        }

        public List<NhanVien> SearchByName(string keyword)
        {
            try
            {
                return db.NhanViens
                         .Where(nv => nv.HoTen.ToLower().Contains(keyword.ToLower()))
                         .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm nhân viên: " + ex.Message);
            }
        }
    }
}
