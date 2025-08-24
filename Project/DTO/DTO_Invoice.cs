using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_Invoice
    {
        private string maHD;
        private string maChuNuoi;
        private string tenChuNuoi;
        private string maNhanVien;
        private string tenNhanVien;
        private DateTime ngayLap;
        private double thanhTien;
        private string maKhuyenMai;
        private int trangThaiThanhToan;

        public string MaHD
        {
            get { return maHD; }
            set { maHD = value; }
        }

        public string MaChuNuoi
        {
            get { return maChuNuoi; }
            set { maChuNuoi = value; }
        }
        public string TenChuNuoi
        {
            get { return tenChuNuoi; }
            set { tenChuNuoi = value; }
        }
        public string MaNhanVien
        {
            get { return maNhanVien; }
            set { maNhanVien = value; }
        }
        public string TenNhanVien
        {
            get { return tenNhanVien; }
            set { tenNhanVien = value; }
        }
        public DateTime NgayLap
        {
            get { return ngayLap; }
            set { ngayLap = value; }
        }

        public double ThanhTien
        {
            get { return thanhTien; }
            set { thanhTien = value; }
        }
        public string MaKhuyenMai
        {
            get { return maKhuyenMai; }
            set { maKhuyenMai = value; }
        }

        public int TrangThaiThanhToan
        {
            get { return trangThaiThanhToan; }
            set { trangThaiThanhToan = value; }
        }

        public DTO_Invoice() { }

        public DTO_Invoice(string maHD, string maChuNuoi, string tenChuNuoi, string maNhanVien, string tenNhanVien, 
            DateTime ngayLap, double thanhTien, string maKhuyenMai, int trangThai)
            => (this.maHD, this.maChuNuoi, this.tenChuNuoi, this.maNhanVien, this.tenNhanVien, this.ngayLap, this.thanhTien, this.maKhuyenMai, this.trangThaiThanhToan)
            = (maHD, maChuNuoi, tenChuNuoi, maNhanVien, tenNhanVien, ngayLap, thanhTien, maKhuyenMai, trangThai);
    }
}
