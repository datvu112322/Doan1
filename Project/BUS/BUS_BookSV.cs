using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DAL;
using DTO;

namespace BUS
{
    public class BUS_BookSV
    {
        DAL_bookSV dal = new DAL_bookSV();

        public List<DichVuDat> GetAll() => dal.GetAll();

        public List<DTO_BookingService> GetDichVuDangLamTheoChuNuoi(string maChuNuoi)
        {
            try
            {
                return dal.GetDichVuDangLamByChuNuoi(maChuNuoi);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi BUS: " + ex.Message);
                return new List<DTO_BookingService>();
            }
        }
        public bool Add(DichVuDat dichVuDat) => dal.Add(dichVuDat);

        public bool UpdateTrangThai(string maDVD, int trangThai) => dal.UpdateTrangThai(maDVD, trangThai);

        public bool Delete(string maDVD) => dal.Delete(maDVD);

        /// <summary>
        /// Lấy chi tiết dịch vụ đã đặt của một chủ nuôi (lọc theo ngày và tìm kiếm)
        /// </summary>
        public List<DTO_BookingService> GetDetail(string maChuNuoi, DateTime? ngayDat = null, string timKiem = null)
        {
            if (string.IsNullOrWhiteSpace(maChuNuoi))
                return new List<DTO_BookingService>();

            try
            {
                return dal.GetChiTietDichVuDat(maChuNuoi, ngayDat, timKiem);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Lỗi BUS_BookSV.GetDetail: " + ex.Message);
                return new List<DTO_BookingService>();
            }
        }
    }
}
