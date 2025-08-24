using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_owner 
    {
        QLThuCungEntities1 db = new QLThuCungEntities1();
        public List<ChuNuoi> GetAll()
        {
            try
            {
                return db.ChuNuois.ToList();
            }
            catch(Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }

        public string GenerateOwnerID()
        {
            using (var db = new QLThuCungEntities1())
            {
                try
                {
                    // Gọi thủ tục sp_CreateOwnerID
                    var result = db.Database.SqlQuery<string>("EXEC sp_CreateOwnerID").FirstOrDefault();

                    // Kiểm tra nếu kết quả là null hoặc có lỗi
                    if (result == null)
                    {
                        throw new Exception("Không thể sinh mã khách hàng mới. Vui lòng thử lại.");
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    // Bắt lỗi từ thủ tục SQL
                    throw new Exception("Lỗi khi lấy mã khách hàng: " + ex.Message);
                }
            }
        }
        public bool Add(ChuNuoi cn)
        {
            try
            {
                cn.MaChuNuoi = GenerateOwnerID();
                using (var db = new QLThuCungEntities1())
                {
                    db.ChuNuois.Add(cn);
                    db.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm khách hàng: " + ex.Message);
            }
        }

        public bool Update(ChuNuoi cn)
        {
            try
            {
                var existingOwner = db.ChuNuois.Find(cn.MaChuNuoi);
                if (existingOwner != null)
                {
                    existingOwner.HoTen = cn.HoTen;
                    existingOwner.SoDienThoai = cn.SoDienThoai;
                    existingOwner.Email = cn.SoDienThoai;
                    existingOwner.LoaiKhachHang = cn.LoaiKhachHang;
                    db.SaveChanges();
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật dữ liệu: " + ex.Message);
            }
        }

        public bool Delete(string maCN)
        {
            try
            {
                var cn = db.ChuNuois.FirstOrDefault(n => n.MaChuNuoi == maCN);
                if (cn != null)
                {
                    db.ChuNuois.Remove(cn);
                    db.SaveChanges();
                    return true;
                }
                else
                {
                    throw new Exception("Mã khách hàng không tồn tại trong cơ sở dữ liệu.");
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa: " + ex.Message);
            }
        }

        public List<ChuNuoi> Search(string keyword)
        {
            try
            {
                return db.ChuNuois
                         .Where(cn => cn.HoTen.ToLower().Contains(keyword.ToLower()))
                         .ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm khách hàng: " + ex.Message);
            }
        }
    }
}
