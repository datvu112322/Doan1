using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;

namespace DAL
{
    public class DAL_promotion
    {
        public List<KhuyenMai> GetAll()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    return db.KhuyenMais.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
        public List<KhuyenMai> GetValidPromotions()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    DateTime now = DateTime.Now;
                    return db.KhuyenMais
                             .Where(km => now >= km.NgayBatDau && now <= km.NgayKetThuc)
                             .ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
        public string GeneratePromotionCode()
        {
            using (var db = new QLThuCungEntities1())
            {
                try
                {
                    // Gọi thủ tục GetNextEmployeeCode
                    var result = db.Database.SqlQuery<string>("EXEC sp_CreatePromotionID").FirstOrDefault();

                    // Kiểm tra nếu kết quả là null hoặc có lỗi
                    if (result == null)
                    {
                        throw new Exception("Không thể tạo mã khuyến mãi mới. Vui lòng thử lại.");
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    // Bắt lỗi từ thủ tục SQL
                    throw new Exception("Lỗi khi lấy mã khuyến mãi: " + ex.Message);
                }
            }
        }

        public bool Add(KhuyenMai km)
        {
            try
            {
                km.MaKhuyenMai = GeneratePromotionCode();
                using (var db = new QLThuCungEntities1())
                {
                    db.KhuyenMais.Add(km);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                Exception inner = ex;
                while (inner.InnerException != null)
                {
                    inner = inner.InnerException;
                }
                throw new Exception("Lỗi khi thêm khuyến mãi: " + inner.Message);
            }
        }

        public bool Update(KhuyenMai km)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var existingPromotion = db.KhuyenMais.Find(km.MaKhuyenMai);
                    if (existingPromotion != null)
                    {
                        existingPromotion.MoTa = km.MoTa;
                        existingPromotion.NgayBatDau = km.NgayBatDau;
                        existingPromotion.NgayKetThuc = km.NgayKetThuc;
                        existingPromotion.PhanTramKhuyenMai = km.PhanTramKhuyenMai;
                        db.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật khuyến mãi: " + ex.Message);
            }
        }

        public bool Delete(string maKhuyenMai)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var existingPromotion = db.KhuyenMais.Find(maKhuyenMai);
                    if (existingPromotion != null)
                    {
                        db.KhuyenMais.Remove(existingPromotion);
                        db.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa khuyến mãi: " + ex.Message);
            }
        }

        public List<KhuyenMai> SearchByDiscount(double phanTram)
        {
            using (QLThuCungEntities1 db = new QLThuCungEntities1())
            {
                // Tìm gần đúng để tránh lỗi so sánh số thực
                return db.KhuyenMais
                         .Where(km => Math.Abs(km.PhanTramKhuyenMai - phanTram) < 0.001)
                         .ToList();
            }
        }

    }
}
