using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_Supplier
    {
        DAL_supplier dal = new DAL_supplier();

        public List<NhaCungCap> GetAll() => dal.GetAll();

        public bool Add(NhaCungCap ncc) => dal.Add(ncc);

        public bool Update(NhaCungCap ncc) => dal.Update(ncc);

        public bool Delete(string maNCC) => dal.Delete(maNCC);

        public List<NhaCungCap> Search(string tenNCC) => dal.Search(tenNCC);
        
    }
}
