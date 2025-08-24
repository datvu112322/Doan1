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
    public partial class GUI_ThanhToanPhieuNhap : Form
    {
        BUS_Product busSP = new BUS_Product();
        BUS_Entry busPN = new BUS_Entry();
        BUS_EntryDetails busCTPN = new BUS_EntryDetails();


        private DTO_EntryDetails phieuNhapChiTiet;
        private Form frmNhap;
        public GUI_ThanhToanPhieuNhap(DTO_EntryDetails data, Form frmNhap)
        {
            InitializeComponent();
            phieuNhapChiTiet = data;
            this.frmNhap = frmNhap;
        }
        private void DinhDangDGV(DataGridView dgv)
        {
            dgv.DefaultCellStyle.Font = new Font("Century Gothic", 12F);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 13F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Century Gothic", 12F);
            dgv.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
        private void lbl_TongTienSP_Click(object sender, EventArgs e)
        {

        }

        private void GUI_ThanhToanPhieuNhap_Load_1(object sender, EventArgs e)
        {
            lbl_MaPN.Text = phieuNhapChiTiet.MaPhieuNhap;
            lbl_TenNV.Text = phieuNhapChiTiet.TenNhanVien;
            lbl_NgayLap.Text = phieuNhapChiTiet.NgayNhap.ToString("dd/MM/yyyy HH:mm");
            lbl_TongTienSP.Text = phieuNhapChiTiet.TongTienSP.ToString("N0") + " ₫";
            lbl_ThanhTien.Text = phieuNhapChiTiet.TongTienSP.ToString("N0") + " ₫";

            dgvSanPhamNhap.AutoGenerateColumns = false;
            dgvSanPhamNhap.DataSource = phieuNhapChiTiet.DanhSachNhap;
            dgvSanPhamNhap.Columns[0].DataPropertyName = "MaSanPham";
            dgvSanPhamNhap.Columns[1].DataPropertyName = "TenNhaCungCap";
            dgvSanPhamNhap.Columns[2].DataPropertyName = "TenSanPham";
            dgvSanPhamNhap.Columns[3].DataPropertyName = "SoLuongMua";
            dgvSanPhamNhap.Columns[4].DataPropertyName = "DonGia";
            DinhDangDGV(dgvSanPhamNhap);
            dgvSanPhamNhap.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            this.frmNhap.Show();
            this.Close();
        }

        private void btn_ChotTT_Click(object sender, EventArgs e)
        {
            string maPhieuNhap = phieuNhapChiTiet.MaPhieuNhap;
            string maNhanVien = phieuNhapChiTiet.MaNhanVien;
            DateTime ngayNhap = phieuNhapChiTiet.NgayNhap;

            // ==== KIỂM TRA ĐIỀU KIỆN ====
            if (string.IsNullOrWhiteSpace(maPhieuNhap))
            {
                MessageBox.Show("Mã phiếu nhập không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(maNhanVien))
            {
                MessageBox.Show("Vui lòng chọn nhân viên nhập kho!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (phieuNhapChiTiet.DanhSachNhap == null || phieuNhapChiTiet.DanhSachNhap.Count == 0)
            {
                MessageBox.Show("Danh sách sản phẩm nhập không được để trống!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (ngayNhap > DateTime.Now.Date)
            {
                MessageBox.Show("Ngày nhập không được lớn hơn ngày hiện tại!", "Sai ngày", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Bước 1: Lưu phiếu nhập
                PhieuNhap pn = new PhieuNhap
                {
                    MaPhieuNhap = maPhieuNhap,
                    MaNhanVien = maNhanVien,
                    NgayNhap = ngayNhap,
                };

                try
                {
                    bool result = busPN.Add(pn);

                    if (result)
                    {
                        MessageBox.Show("Lưu phiếu nhập thành công.");
                    }
                    else
                    {
                        MessageBox.Show("Không thể lưu phiếu nhập.");
                        return;
                    }
                }
                catch (Exception ex)
                {
                    string fullMessage = ex.ToString();
                    MessageBox.Show($"Lỗi khi lưu phiếu nhập (Mã: {maPhieuNhap}):\n\n{fullMessage}", "Chi tiết lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Bước 2: Lưu chi tiết phiếu nhập
                foreach (DTO_product sp in phieuNhapChiTiet.DanhSachNhap)
                {
                    try
                    {
                        if (sp.SoLuongMua <= 0)
                        {
                            MessageBox.Show($"Số lượng nhập không hợp lệ cho sản phẩm {sp.TenSanPham}!", "Dữ liệu sai", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            continue;
                        }

                        if (sp.DonGia <= 0)
                        {
                            MessageBox.Show($"Đơn giá nhập không hợp lệ cho sản phẩm {sp.TenSanPham}!", "Dữ liệu sai", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            continue;
                        }

                        ChiTietPhieuNhap ctPN = new ChiTietPhieuNhap
                        {
                            MaNhaCungCap = sp.MaNhaCungCap,
                            MaPhieuNhap = maPhieuNhap,
                            MaSanPham = sp.MaSanPham,
                            SoLuong = sp.SoLuongMua,
                            DonGiaNhap = sp.DonGia
                        };

                        bool result = busCTPN.Add(ctPN);
                        if (!result)
                        {
                            MessageBox.Show($"Không thể lưu chi tiết phiếu nhập cho sản phẩm {sp.TenSanPham}.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Lỗi khi lưu chi tiết phiếu nhập cho sản phẩm {sp.TenSanPham}:\n{ex.Message}", "Lỗi hệ thống");
                        return;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi không xác định khi chốt thanh toán:\n" + ex.Message + "\n" + ex.StackTrace, "Lỗi hệ thống");
            }
        }
    }
}
