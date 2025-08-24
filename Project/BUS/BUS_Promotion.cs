using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_Promotion
    {
        DAL_promotion dalPromotion = new DAL_promotion();

        public List<KhuyenMai> GetAll() => dalPromotion.GetAll();
        public List<KhuyenMai> LocKM() => dalPromotion.GetValidPromotions();
        public bool Add(KhuyenMai km) => dalPromotion.Add(km);
       
        public bool Update(KhuyenMai km) => dalPromotion.Update(km);

        public bool Delete(string maKhuyenMai) => dalPromotion.Delete(maKhuyenMai);

        public List<KhuyenMai> Search(double phanTram) => dalPromotion.SearchByDiscount(phanTram);
    }
}
