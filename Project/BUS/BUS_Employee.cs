using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_Employee
    {
        DAL_employee dal = new DAL_employee();

        public List<NhanVien> GetAll() => dal.GetAll();
        
        public bool Add(NhanVien nv) => dal.Add(nv);

        public bool Update(NhanVien nv) => dal.Update(nv);

        public bool Delete(string maNV) => dal.Delete(maNV);

        public List<NhanVien> Search(string keyword) => dal.SearchByName(keyword);

    }
}
