using DAL;
using DTO;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BUS
{
    public class BUS_Pet
    {
        DAL_pet dal = new DAL_pet();

        public List<ThuCung> GetAll()
        {
            return dal.GetAll();
        }

        public List<Pet> getTenLoai() => dal.getTenLoai();
        
        public List<ThuCung> GetByOwnerID(string maChu) => dal.GetByOwnerID(maChu);

        public List<ThuCung> GetByOwnerAndType(string maChu, string maLoai) => dal.GetByOwnerAndType(maChu, maLoai);

        public bool Add(ThuCung pet) => dal.Add(pet);
        public bool Update(ThuCung pet) => dal.Update(pet);
        public bool Delete(string maPet) => dal.Delete(maPet);

        public List<Pet> Search(string keyword) => dal.Search(keyword);
    }
}
