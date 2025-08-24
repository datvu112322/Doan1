using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_Owner
    {
        DAL_owner dal = new DAL_owner();

        public List<ChuNuoi> GetAll() => dal.GetAll();
        public bool Add(ChuNuoi owner) => dal.Add(owner);
        public bool Update(ChuNuoi owner) => dal.Update(owner);
        public bool Delete(string maCN) => dal.Delete(maCN);

        public List<ChuNuoi> SearchByName(string name) => dal.Search(name);
    }
}
