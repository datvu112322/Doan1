using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.Entity;
using DTO;

namespace DAL
{
    public class DAL_entryDetails
    {
        public bool Add(ChiTietPhieuNhap ct)
        {
            try
            {
                using (var db = new QLThuCungEntities1())
                {
                    db.ChiTietPhieuNhaps.Add(ct);

                    // Cập nhật số lượng tồn & đơn giá SP
                    var sp = db.SanPhams.FirstOrDefault(x => x.MaSanPham == ct.MaSanPham);
                    if (sp != null)
                    {
                        sp.SoLuongTon += ct.SoLuong;
                        sp.DonGia = ct.DonGiaNhap;
                    }

                    db.SaveChanges();
                    return true;
                }
            }
            catch(Exception ex)
            {
                var message = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                throw new Exception("Lỗi khi thêm chi tiết phiếu nhập: " + message, ex);
            }
        }
        
        public DTO_EntryDetails GetEntryDetails(string maPhieuNhap)
        {
            using (var db = new QLThuCungEntities1())
            {
                var pn = db.PhieuNhaps.FirstOrDefault(p => p.MaPhieuNhap == maPhieuNhap);
                if (pn == null) return null;

                // Lấy danh sách sản phẩm nhập từ chi tiết phiếu nhập
                var sanPhamNhaplist = db.ChiTietPhieuNhaps
                    .Where(ct => ct.MaPhieuNhap == maPhieuNhap)
                    .Select(ct => new DTO_product
                    {
                        MaSanPham = ct.MaSanPham,
                        TenSanPham = ct.SanPham != null ? ct.SanPham.TenSanPham : "Không rõ",
                        TenNhaCungCap = ct.NhaCungCap != null ? ct.NhaCungCap.TenNhaCungCap : "Không rõ",
                        SoLuongMua = ct.SoLuong,
                        DonGia = ct.DonGiaNhap
                    }).ToList();
                double tongTienSP = sanPhamNhaplist.Sum(sp => sp.DonGia * sp.SoLuongMua);
                var entryDetails = new DTO_EntryDetails
                {
                    MaPhieuNhap = pn.MaPhieuNhap,
                    NgayNhap = pn.NgayNhap,
                    TenNhanVien = pn.NhanVien != null ? pn.NhanVien.HoTen : "Không rõ",
                    TongTienSP = tongTienSP,
                    DanhSachNhap = sanPhamNhaplist
                };
                return entryDetails;
            }
        }
    }
}
