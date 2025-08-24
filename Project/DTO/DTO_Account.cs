using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_Account
    {
        private string userName;
        private string passWord;
        private int role;
        public string UserName
        {
            get { return userName; }
            set { userName = value; }
        }
        public string PassWord
        {
            get { return passWord; }
            set { passWord = value; }
        }
        public int Role
        {
            get { return role; }
            set { role = value; }
        }
        public DTO_Account() { }
        public DTO_Account(string tenTK, string matKhau, int vaiTro)
            => (userName, passWord, role) = (tenTK, matKhau, vaiTro);
    }
}
