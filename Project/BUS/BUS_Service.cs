using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_Service
    {
        DAL_service dal = new DAL_service();
        public List<DichVu> GetAll() => dal.GetAll();
        public bool IsTrungTen(string tenDichVu, string maDV = null)
        {
            return dal.GetAll().Any(sv => sv.TenDichVu == tenDichVu && sv.MaDichVu != maDV);
        }

        public bool IsTrungGia(double giaTien, string maDV = null)
        {
            return dal.GetAll().Any(sv => sv.GiaTien == giaTien && sv.MaDichVu != maDV);
        }

        public List<DTO_Service> GetServiceWithType_FromProc() => dal.GetServieWithType_FromProc();

        public List<DTO_Service> GetServicesByType(string maLoaiDV) => dal.GetServiceByType_FromProc(maLoaiDV);
        public bool Add(DichVu dv) => dal.Add(dv);
        public bool Update(DichVu dv) => dal.Update(dv);
        public bool Delete(string maDV) => dal.Delete(maDV);
        public List<DTO_Service> Search(string keyword) => dal.Search(keyword);
    }
}
