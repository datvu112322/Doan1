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
    public class DAL_service
    {
        QLThuCungEntities1 db = new QLThuCungEntities1();

        public List<DichVu> GetAll()
        {
            try
            {
                return db.DichVus.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }

        public List<DTO_Service> GetServieWithType_FromProc()
        {
            using (var db = new QLThuCungEntities1())
            {
                string sql = "EXEC sp_GetAllDichVuWithLoai";
                return db.Database.SqlQuery<DTO_Service>(sql).ToList();
            }
        }

        public List<DTO_Service> GetServiceByType_FromProc(string maLoaiDV)
        {
            using (var db = new QLThuCungEntities1())
            {
                string sql = "EXEC sp_GetDichVuByLoai @p0";
                return db.Database.SqlQuery<DTO_Service>(sql, maLoaiDV).ToList();
            }
        }

        public string GenerateServiceCode()
        {
            using (var db = new QLThuCungEntities1())
            {
                try
                {
                    var result = db.Database.SqlQuery<string>("EXEC sp_CreateServiceID").FirstOrDefault();

                    if (result == null)
                    {
                        throw new Exception("Không thể sinh mã dịch vụ mới. Vui lòng thử lại.");
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi khi lấy mã dịch vụ: " + ex.Message);
                }
            }
        }

        public bool Add(DichVu dv)
        {
            try
            {
                dv.MaDichVu = GenerateServiceCode();
                using (var db = new QLThuCungEntities1())
                {
                    db.DichVus.Add(dv);
                    db.SaveChanges();
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm dịch vụ: " + ex.Message);
            }
        }

        public bool Update(DichVu dv)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var existingService = db.DichVus.Find(dv.MaDichVu);
                    if (existingService != null)
                    {
                        existingService.TenDichVu = dv.TenDichVu;
                        existingService.MoTa = dv.MoTa;
                        existingService.GiaTien = dv.GiaTien;
                        existingService.MaLoaiDichVu = dv.MaLoaiDichVu;
                        db.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi cập nhật dịch vụ: " + ex.Message);
            }
        }

        public bool Delete(string maDichVu)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var existingService = db.DichVus.Find(maDichVu);
                    if (existingService != null)
                    {
                        db.DichVus.Remove(existingService);
                        db.SaveChanges();
                    }
                }
                return true;
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa dịch vụ: " + ex.Message);
            }
        }

        public List<DTO_Service> Search(string keyword)
        {
            using (var db = new QLThuCungEntities1())
            {
                string sql = "EXEC sp_SearchDichVuByTen @Keyword = {0}";
                return db.Database.SqlQuery<DTO_Service>(sql, keyword).ToList();
            }
        }
    }
}
