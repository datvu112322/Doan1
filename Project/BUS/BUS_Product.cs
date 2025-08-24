using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DTO;
using DAL;

namespace BUS
{
    public class BUS_Product
    {
        DAL_product dal = new DAL_product();

        public List<SanPham> GetAll() =>  dal.GetAll();
        
        public List<DTO_product> GetSanPhamWithLoai_FromProc() => dal.GetSanPhamWithLoai_FromProc();

        public List<DTO_product> GetSanPhamByType(string maLoaiSP) => dal.GetSanPhamByType_FromProc(maLoaiSP);

        public bool Add(SanPham sp) => dal.Add(sp);

        public bool TruKhoSP(string maSP, int soLuongBan) => dal.GiamSoLuongSP(maSP, soLuongBan);
       
        public bool Update(SanPham sp) => dal.Update(sp);

        public bool Delete(string maSP) => dal.Delete(maSP);

        public List<DTO_product> Search(string keyword) => dal.Search(keyword);
    }
}
