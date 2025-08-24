using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;

namespace BUS
{
    public class BUS_ProductType
    {
        DAL_productType dal = new DAL_productType();

        public List<LoaiSanPham> GetAll()
        {
            return dal.GetAll();
        }
    }
}
