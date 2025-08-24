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
    public class DAL_supplier
    {
        public List<NhaCungCap> GetAll()
        {
            try
            {
                using (QLThuCungEntities1 db = new QLThuCungEntities1())
                {
                    return db.NhaCungCaps.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
        public bool Add(NhaCungCap ncc)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    // Gọi stored procedure để lấy mã NCC mới
                    var result = db.Database.SqlQuery<string>("EXEC sp_CreateSupplierID").FirstOrDefault();

                    if (string.IsNullOrEmpty(result))
                    {
                        throw new Exception("Không thể sinh mã nhà cung cấp mới. Vui lòng thử lại.");
                    }

                    ncc.MaNhaCungCap = result;

                    db.NhaCungCaps.Add(ncc);
                    db.SaveChanges();
                }

                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm nhà cung cấp: " + ex.Message);
            }
        }
        public bool Update(NhaCungCap ncc)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var existing = db.NhaCungCaps.Find(ncc.MaNhaCungCap);

                    if (existing == null)
                        throw new Exception("Không tìm thấy nhà cung cấp để cập nhật.");

                    existing.TenNhaCungCap = ncc.TenNhaCungCap;
                    existing.SoDienThoai = ncc.SoDienThoai;
                    existing.DiaChi = ncc.DiaChi;
                    existing.Email = ncc.Email;

                    db.SaveChanges();
                }
                return true;
            }
            catch(Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật nhà cung cấp: " + ex.Message);
            }
        }
        public bool Delete(string maNhaCungCap)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var existing = db.NhaCungCaps.Find(maNhaCungCap);

                    if (existing == null)
                        throw new Exception("Không tìm thấy nhà cung cấp để xóa.");

                    db.NhaCungCaps.Remove(existing);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa nhà cung cấp: " + ex.Message);
            }
        }
        public List<NhaCungCap> Search(string ten)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    return db.NhaCungCaps
                             .Where(n => n.TenNhaCungCap.ToLower().Contains(ten))
                             .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm nhà cung cấp: " + ex.Message);
            }
        }
    }
}
