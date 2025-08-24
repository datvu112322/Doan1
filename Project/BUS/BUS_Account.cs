using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_Account
    {
        DAL_account dal = new DAL_account();
        public DTO_Account CheckLogin(string username, string password)
            => dal.CheckLogin(username, password);
        public DTO_Account GetAccountByUsername(string username)
            => dal.GetAccountByUsername(username);
        public bool Add(TaiKhoan taiKhoan)
            => dal.Add(taiKhoan);
        public List<TaiKhoan> GetAll() => dal.GetAll();
        public bool Delete(string tenDangNhap)
            => dal.Delete(tenDangNhap); 
        public bool Update(TaiKhoan taiKhoan)
            => dal.Update(taiKhoan);
        public List<TaiKhoan> Search(string keyword)
            => dal.SearchAccounts(keyword);
    }
}
