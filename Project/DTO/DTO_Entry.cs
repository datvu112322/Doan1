using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_Entry
    {
        private string maPhieuNhap;
        private string maNhanVien;
        private string tenNhanVien;
        private DateTime ngayNhap;

        public string MaPhieuNhap
        {
            get { return maPhieuNhap; }
            set { maPhieuNhap = value; }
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
        public DateTime NgayNhap
        {
            get { return ngayNhap; }
            set { ngayNhap = value; }
        }
        public DTO_Entry() { }
        public DTO_Entry(string maPhieuNhap, string maNhanVien, string tenNhanVien, DateTime ngayNhap)
        {
            this.maPhieuNhap = maPhieuNhap;
            this.maNhanVien = maNhanVien;
            this.tenNhanVien = tenNhanVien;
            this.ngayNhap = ngayNhap;
        }
    }
}
