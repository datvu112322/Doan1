using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BUS;

namespace DOAN1
{
    public partial class GUI_ThanhToan : Form
    {
        BUS_Product busSP = new BUS_Product();
        BUS_Employee busNV = new BUS_Employee();
        BUS_Invoice busHD = new BUS_Invoice();
        BUS_BookSV busDDV = new BUS_BookSV();
        BUS_InvoiceDetails busCT = new BUS_InvoiceDetails();

        private DTO_InvoiceDetails hoaDonChiTiet;
        private Form frmDatDV;

        public GUI_ThanhToan(DTO_InvoiceDetails data, Form frmDatDV)
        {
            InitializeComponent();
            hoaDonChiTiet = data;
            this.frmDatDV = frmDatDV;
        }
        private void btn_ChotTT_Click(object sender, EventArgs e)
        {
            string maHD = hoaDonChiTiet.MaHoaDon;
            string maKM = hoaDonChiTiet.MaKhuyenMai;
            DateTime ngayLap = hoaDonChiTiet.NgayLap;
            string maNV = cbb_NV.SelectedValue?.ToString();
            string maCN = hoaDonChiTiet.MaChuNuoi;

            double tongTien = hoaDonChiTiet.TongTienDV + hoaDonChiTiet.TongTienSP;
            double thanhTien = tongTien * (1 - hoaDonChiTiet.PhanTramGiam);

            // ==== KIỂM TRA ĐIỀU KIỆN ====
            if (string.IsNullOrWhiteSpace(maHD))
            {
                MessageBox.Show("Mã hóa đơn không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(maNV))
            {
                MessageBox.Show("Vui lòng chọn nhân viên!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(maCN))
            {
                MessageBox.Show("Mã chủ nuôi không hợp lệ!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (hoaDonChiTiet.DanhSachSanPham.Count == 0 && hoaDonChiTiet.DanhSachDichVu.Count == 0)
            {
                MessageBox.Show("Không có sản phẩm hoặc dịch vụ nào để thanh toán!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (thanhTien <= 0)
            {
                MessageBox.Show("Tổng tiền thanh toán không hợp lệ!", "Lỗi dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Bước 1: Lưu hóa đơn
                HoaDon hd = new HoaDon
                {
                    MaHoaDon = maHD,
                    NgayLap = ngayLap,
                    MaNhanVien = maNV,
                    MaChuNuoi = maCN,
                    ThanhTien = thanhTien,
                    TrangThaiThanhToan = 1
                };

                if (!string.IsNullOrEmpty(maKM))
                {
                    hd.MaKhuyenMai = maKM;
                }

                try
                {
                    bool result = busHD.Add(hd);

                    if (result)
                    {
                        MessageBox.Show("Lưu hóa đơn thành công.");
                    }
                    else
                    {
                        MessageBox.Show("Không thể lưu hóa đơn.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lưu hóa đơn (Mã: {maHD}):\n\n{ex}", "Chi tiết lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Bước 2: Lưu chi tiết sản phẩm
                foreach (DTO_product sp in hoaDonChiTiet.DanhSachSanPham)
                {
                    try
                    {
                        ChiTietHoaDon ctSP = new ChiTietHoaDon
                        {
                            MaHoaDon = maHD,
                            MaSanPham = sp.MaSanPham,
                            SoLuong = sp.SoLuongBan,
                            DonGia = sp.DonGia,
                            Loai = 0
                        };

                        busCT.Add(ctSP);
                        busSP.TruKhoSP(sp.MaSanPham, sp.SoLuongBan);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi lưu chi tiết sản phẩm (SP: {sp.MaSanPham}): {ex.Message}\n{ex.StackTrace}", "Lỗi Sản phẩm");
                        return;
                    }
                }

                // Bước 3: Lưu chi tiết dịch vụ
                foreach (DTO_BookingService dv in hoaDonChiTiet.DanhSachDichVu)
                {
                    try
                    {
                        ChiTietHoaDon ctDV = new ChiTietHoaDon
                        {
                            MaHoaDon = maHD,
                            MaDichVuDat = dv.MaDichVuDat,
                            SoLuong = 1,
                            DonGia = dv.GiaTien,
                            Loai = 1
                        };

                        busCT.Add(ctDV);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi lưu chi tiết dịch vụ (DV: {dv.MaDichVuDat}): {ex.Message}\n{ex.StackTrace}", "Lỗi Dịch vụ");
                        return;
                    }
                }

                hoaDonChiTiet.TenNhanVien = ((NhanVien)cbb_NV.SelectedItem).HoTen;

                // Bước 5: Cập nhật trạng thái dịch vụ
                foreach (DTO_BookingService dv in hoaDonChiTiet.DanhSachDichVu)
                {
                    try
                    {
                        busDDV.UpdateTrangThai(dv.MaDichVuDat, 2); // Đã thanh toán
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi cập nhật trạng thái dịch vụ (DV: {dv.MaDichVuDat}): {ex.Message}\n{ex.StackTrace}", "Lỗi Dịch vụ");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không xác định khi chốt thanh toán:\n" + ex.Message + "\n" + ex.StackTrace, "Lỗi hệ thống");
            }
        }

        private void GUI_HoaDon_Load(object sender, EventArgs e)
        {
            List<NhanVien> nv = busNV.GetAll();
            cbb_NV.DataSource = nv;
            cbb_NV.DisplayMember = "HoTen";
            cbb_NV.ValueMember = "MaNhanVien";

            lbl_MaHD.Text = hoaDonChiTiet.MaHoaDon;
            lbl_TenCN.Text = hoaDonChiTiet.HoTen;
            lbl_NgayLap.Text = hoaDonChiTiet.NgayLap.ToString("dd/MM/yyyy HH:mm:ss");

            dgv_DVD.AutoGenerateColumns = false;
            dgv_DVD.DataSource = hoaDonChiTiet.DanhSachDichVu;
            dgv_DVD.Columns[0].DataPropertyName = "MaDichVuDat";
            dgv_DVD.Columns[1].DataPropertyName = "TenLoai";
            dgv_DVD.Columns[2].DataPropertyName = "TenDichVu";
            dgv_DVD.Columns[3].DataPropertyName = "NgayDat";
            dgv_DVD.Columns[3].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgv_DVD.Columns[4].DataPropertyName = "GiaTien";
            dgv_DVD.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.DataSource = hoaDonChiTiet.DanhSachSanPham;
            dgvSanPham.Columns[0].DataPropertyName = "MaSanPham";
            dgvSanPham.Columns[1].DataPropertyName = "TenSanPham";
            dgvSanPham.Columns[2].DataPropertyName = "SoLuongBan";
            dgvSanPham.Columns[3].DataPropertyName = "DonGia";
            dgvSanPham.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            lbl_TongTienDVD.Text = hoaDonChiTiet.TongTienDV.ToString("N0") + " ₫";
            lbl_TongTienSP.Text = hoaDonChiTiet.TongTienSP.ToString("N0") + " ₫";

            double thanhTien = (hoaDonChiTiet.TongTienDV + hoaDonChiTiet.TongTienSP) * (1 - hoaDonChiTiet.PhanTramGiam);
            lbl_ThanhTien.Text = thanhTien.ToString("N0") +" ₫";
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.frmDatDV.Show();
            this.Close();
        }
    }
}
