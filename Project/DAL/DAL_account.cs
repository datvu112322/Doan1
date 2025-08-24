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
    public class DAL_account
    {        
        public List<TaiKhoan> GetAll()
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    return db.TaiKhoans.ToList();
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi truy vấn dữ liệu: " + ex.Message);
            }
        }
        public bool Add(TaiKhoan taiKhoan)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    // Kiểm tra xem tài khoản đã tồn tại chưa
                    var existingAccount = db.TaiKhoans.FirstOrDefault(t => t.TenDangNhap == taiKhoan.TenDangNhap);
                    if (existingAccount != null)
                    {
                        return false; // Tài khoản đã tồn tại
                    }

                    db.TaiKhoans.Add(taiKhoan);
                    db.SaveChanges();
                    return true; // Thêm thành công
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi thêm tài khoản: " + ex.Message);
            }
        }
        public bool Update(TaiKhoan taiKhoan)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    // Tìm tài khoản đổi MK
                    var existingAccount = db.TaiKhoans.FirstOrDefault(t => t.TenDangNhap == taiKhoan.TenDangNhap);
                    if (existingAccount != null)
                    {
                        existingAccount.MatKhau = taiKhoan.MatKhau;
                        db.SaveChanges();
                        return true; 
                    }
                    return false;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi đổi mật khẩu: " + ex.Message);
            }
        }
        public bool Delete(string tenDangNhap)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var tk = db.TaiKhoans.FirstOrDefault(t => t.TenDangNhap == tenDangNhap);
                    if (tk != null)
                    {
                        db.TaiKhoans.Remove(tk);
                        db.SaveChanges();
                        return true;
                    }
                    return false; // không tìm thấy
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi xóa tài khoản: " + ex.Message);
            }
        }
        public DTO_Account GetAccountByUsername(string username)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var tk = db.TaiKhoans.FirstOrDefault(t => t.TenDangNhap == username);
                    if (tk != null)
                    {
                        return new DTO_Account(tk.TenDangNhap, tk.MatKhau, tk.VaiTro);
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi kiểm tra tài khoản: " + ex.Message);
            }
        }

        public DTO_Account CheckLogin(string username, string password)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    var tk = db.TaiKhoans
                        .FirstOrDefault(t => t.TenDangNhap == username && t.MatKhau == password);

                    if (tk != null)
                    {
                        return new DTO_Account(tk.TenDangNhap, tk.MatKhau, tk.VaiTro);
                    }

                    return null;
                }
            }
            catch (Exception ex)
            {
                throw new Exception("Lỗi khi kiểm tra đăng nhập: " + ex.Message);
            }
        }

        public List<TaiKhoan> SearchAccounts(string keyword)
        {
            try
            {
                using(var db = new QLThuCungEntities1())
                {
                    // Tìm kiếm tài khoản theo tên đăng nhập 
                    return db.TaiKhoans
                             .Where(x => x.TenDangNhap == keyword)
                             .ToList();
                }
            }
            catch(Exception ex)
            {
                throw new Exception("Lỗi khi tìm kiếm tài khoản: " + ex.Message);
            }
        }
    }
}
