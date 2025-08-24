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
    public class DAL_product
    {
        public List<SanPham> GetAll()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    return db.SanPhams.Where(sp => sp.TrangThai == 1).ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
        public List<DTO_product> GetSanPhamWithLoai_FromProc()
        {
            using (var db = new QLThuCungEntities1())
            {
                string sql = "EXEC sp_GetSanPhamWithLoai";
                return db.Database.SqlQuery<DTO_product>(sql).ToList();
            }
        }

        public List<DTO_product> GetSanPhamByType_FromProc(string maLoaiSP)
        {
            using (var db = new QLThuCungEntities1())
            {
                string sql = "EXEC sp_GetSanPhamByLoai @p0";
                return db.Database.SqlQuery<DTO_product>(sql, maLoaiSP).ToList();
            }
        }
        public string GenerateProductCode(string tenSanPham)
        {
            using (var db = new QLThuCungEntities1())
            {
                try
                {
                    var tenSP = new SqlParameter("@TenSanPham", tenSanPham);
                    var result = db.Database.SqlQuery<string>("EXEC CreateProductCode @TenSanPham", tenSP).FirstOrDefault();

                    if (string.IsNullOrEmpty(result))
                    {
                        throw new Exception("Không thể sinh mã sản phẩm mới. Vui lòng thử lại.");
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi khi lấy mã sản phẩm: " + ex.Message);
                }
            }
        }

        public bool Add(SanPham sp)
        {
            try
            {
                // Sinh mã sản phẩm tự động
                sp.MaSanPham = GenerateProductCode(sp.TenSanPham);

                using (var db = new QLThuCungEntities1())
                {
                    db.SanPhams.Add(sp);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm sản phẩm: " + ex.Message);
            }
        }

        public bool GiamSoLuongSP(string maSanPham, int soLuongBan)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var sp = db.SanPhams.FirstOrDefault(s => s.MaSanPham == maSanPham);
                    if (sp != null)
                    {
                        if (sp.SoLuongTon >= soLuongBan)
                        {
                            sp.SoLuongTon -= soLuongBan;
                            db.SaveChanges();
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi trừ tồn kho: " + ex.Message);
            }
        }

        public bool Update(SanPham sp)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var existingSP = db.SanPhams.Find(sp.MaSanPham);
                    if (existingSP != null)
                    {
                        existingSP.TenSanPham = sp.TenSanPham;
                        existingSP.DonViTinh = sp.DonViTinh;
                        existingSP.DonGia = sp.DonGia;
                        existingSP.HanSuDung = sp.HanSuDung;
                        existingSP.SoLuongTon = sp.SoLuongTon;
                        existingSP.MaLoaiSanPham = sp.MaLoaiSanPham;

                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật sản phẩm: " + ex.Message);
            }
        }

        public bool Delete(string maSanPham)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var sp = db.SanPhams.Find(maSanPham);
                    if (sp != null)
                    {
                        sp.TrangThai = 0; // Xoá mềm
                        sp.SoLuongTon = 0;
                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa sản phẩm: " + ex.Message);
            }
        }
        public List<DTO_product> Search(string keyword)
        {
            using (var db = new QLThuCungEntities1())
            {
                string sql = "EXEC sp_SearchProduct @Keyword = {0}";
                return db.Database.SqlQuery<DTO_product>(sql, keyword).ToList();
            }
        }
    }
}
