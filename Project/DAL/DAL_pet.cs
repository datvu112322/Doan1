using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using System.Data;
using System.Data.SqlClient;

namespace DAL
{
    public class DAL_pet
    {
        public List<ThuCung> GetAll()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    return db.ThuCungs.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }

        public List<Pet> getTenLoai()
        {
            using (var db = new QLThuCungEntities1())
            {
                string sql = "EXEC sp_GetThuCungWithTenLoai";
                return db.Database.SqlQuery<Pet>(sql).ToList();
            }
        }

        // Lấy danh sách thú cưng theo mã chủ nuôi
        public List<ThuCung> GetByOwnerID(string maChu)
        {
            using (var db = new QLThuCungEntities1())
            {
                return db.ThuCungs.Where(p => p.MaChuNuoi == maChu).ToList();
            }  
        }

        // Lấy danh sách thú cưng theo mã chủ nuôi và mã loại thú cưng
        public List<ThuCung> GetByOwnerAndType(string maChu, string maLoai)
        {
            using (var db = new QLThuCungEntities1())
            {
                return db.ThuCungs.Where(p => p.MaChuNuoi == maChu && p.MaLoaiThuCung == maLoai).ToList();
            }
        }

        public string GeneratePetCode(string tenThuCung)
        {
            using (var db = new QLThuCungEntities1())
            {
                try
                {
                    var tenTC = new SqlParameter("@TenThuCung", tenThuCung);
                    var result = db.Database.SqlQuery<string>("EXEC sp_CreatePetCode @tenThuCung", tenTC).FirstOrDefault();
                   
                    if (string.IsNullOrEmpty(result))
                    {
                        throw new Exception("Không thể sinh mã thú cưng mới. Vui lòng thử lại.");
                    }

                    return result;
                }
                catch (Exception ex)
                {
                    throw new Exception("Lỗi khi lấy mã thú cưng: " + ex.Message);
                }
            }
        }

        public bool Add(ThuCung pet)
        {
            try
            {
                pet.MaThuCung = GeneratePetCode(pet.TenThuCung);

                using (var db = new QLThuCungEntities1())
                {
                    db.ThuCungs.Add(pet);
                    db.SaveChanges();
                    return true;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm thú cưng: " + ex.Message);
            }
        }

        public bool Update(ThuCung pet)
        {
            try
            {
                using(var db = new QLThuCungEntities1())
                {
                    var existingTC = db.ThuCungs.Find(pet.MaThuCung);
                    if (existingTC != null)
                    {
                        existingTC.TenThuCung = pet.TenThuCung;
                        existingTC.Giong = pet.Giong;
                        existingTC.GioiTinh = pet.GioiTinh;
                        existingTC.NgaySinh = pet.NgaySinh;
                        existingTC.CanNang = pet.CanNang;
                        existingTC.MauSac = pet.MauSac;
                        existingTC.MaLoaiThuCung = pet.MaLoaiThuCung;
                        existingTC.AnhDaiDien = pet.AnhDaiDien;
                        existingTC.MaChuNuoi = pet.MaChuNuoi;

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

        public bool Delete(string maThuCung)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var pet = db.ThuCungs.Find(maThuCung);
                    if (pet != null)
                    {
                        db.ThuCungs.Remove(pet);
                        db.SaveChanges();
                        return true;
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa thú cưng: " + ex.Message);
            }
        }

        public List<Pet> Search(string keyword)
        {
            using (var db = new QLThuCungEntities1())
            {
                string sql = "EXEC sp_SearchPet @Keyword = {0}";
                return db.Database.SqlQuery<Pet>(sql, keyword).ToList();
            }
        }
    }
}
