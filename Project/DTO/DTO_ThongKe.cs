using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class DTO_ThongKe
    {
        // --- Dùng cho thống kê doanh thu ---
        public string NhomThoiGian { get; set; } // Ngày / Tháng / Năm
        public double TongTien { get; set; }     // Tổng doanh thu

        // --- Dùng cho thống kê nhân viên chăm chỉ ---
        public string MaNhanVien { get; set; }
        public string HoTen { get; set; }
        public int SoHoaDon { get; set; }        // Số lượng hóa đơn đã lập

        // --- Dùng cho dịch vụ sử dụng nhiều ---
        public string MaDichVu { get; set; }
        public string TenDichVu { get; set; }
        public int SoLanSuDung { get; set; }

        // --- Dùng cho sản phẩm bán chạy ---
        public string MaSanPham { get; set; }
        public string TenSanPham { get; set; }
        public int SoLuongBan { get; set; }

        // --- Nhận biết loại thống kê nếu cần xử lý chung ---
        public string LoaiThongKe { get; set; } // "DoanhThu", "NhanVien", "DichVu", "SanPham"

        public DTO_ThongKe() { }

    }
}

