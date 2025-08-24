using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;

namespace BUS
{
    public class BUS_TypeOfPet
    {
        DAL_typeOfPet dal = new DAL_typeOfPet();

        public List<LoaiThuCung> GetAll() => dal.GetAll();

        public string GetNameByID(string maLoai) =>dal.GetNameByID(maLoai);       
    }
}
