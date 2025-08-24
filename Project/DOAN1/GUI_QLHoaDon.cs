using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Guna.UI2.WinForms;
using DTO;
using BUS;

namespace DOAN1
{
    public partial class GUI_QLHoaDon : Form
    {
        BUS_Invoice busHD = new BUS_Invoice();
        BUS_InvoiceDetails busCTHD = new BUS_InvoiceDetails();
        private DTO_Account currentUser;
        public GUI_QLHoaDon(DTO_Account user)
        {
            InitializeComponent();
            currentUser = user;
            if (currentUser.Role != 0) // 0 = Quản lý
            {
                btn_Xoa.Visible = false;
            }
        }

        bool isLoading = true;
        private void ResetForm()
        {
            lbl_MaHD.Text = "";
            lbl_TenCN.Text = "";
            lbl_NV.Text = "";
            lbl_NgayTao.Text = "";
            lbl_TongTienDVD.Text = "";
            lbl_TongTienSP.Text = "";
            lbl_ThanhTien.Text = "";

            dgv_DVD.DataSource = null;
            dgvSanPham.DataSource = null;

            txt_TimKiem.Clear();
        }
        private void GUI_QLHoaDon_Load(object sender, EventArgs e)
        {
            isLoading = true;
            dgv_HoaDon.AutoGenerateColumns = false;
            dgv_HoaDon.Columns[0].DataPropertyName = "MaHD";
            dgv_HoaDon.Columns[1].DataPropertyName = "NgayLap";
            dgv_HoaDon.Columns[1].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgv_HoaDon.Columns[2].DataPropertyName = "TenNhanVien";
            dgv_HoaDon.Columns[3].DataPropertyName = "TenChuNuoi";
            dgv_HoaDon.Columns[4].DataPropertyName = "ThanhTien";
            dgv_HoaDon.Columns[5].DataPropertyName = "MaKhuyenMai";
            var hoaDons = busHD.GetAll();
            dgv_HoaDon.DataSource = hoaDons;
            InitDateRange(hoaDons);
            LocHoaDonTheoNgay();
            dgv_HoaDon.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            isLoading = false;
        }
        private void LocHoaDonTheoNgay()
        {
            DateTime fromDate = dtpFrom.Value.Date;
            DateTime toDate = dtpTo.Value.Date;

            if (fromDate > toDate)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn hoặc bằng ngày kết thúc.");
                return;
            }

            dgv_HoaDon.DataSource = busHD.GetInvoicesByDateRange(fromDate, toDate);
        }
        private void InitDateRange(List<DTO_Invoice> hoaDons)
        {
            if (hoaDons != null && hoaDons.Count > 0)
            {
                var minDate = hoaDons.Min(hd => hd.NgayLap).Date;
                var maxDate = hoaDons.Max(hd => hd.NgayLap).Date;

                dtpFrom.Value = minDate;
                dtpTo.Value = maxDate.AddDays(1); // để lọc được cả ngày lớn nhất
            }
        }
        private void dgv_HoaDon_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoading) return; // Tránh xử lý khi đang load dữ liệu

            if (dgv_HoaDon.SelectedRows.Count > 0)
            {
                var selectedRow = dgv_HoaDon.SelectedRows[0];

                // Kiểm tra null trước khi dùng
                if (selectedRow.Cells["MaHoaDon"]?.Value != null)
                {
                    string maHoaDon = selectedRow.Cells["MaHoaDon"].Value.ToString();

                    var chiTietHoaDon = busCTHD.GetInvoiceDetails(maHoaDon);

                    if (chiTietHoaDon != null)
                    {
                        // Đổ dữ liệu ra label
                        lbl_MaHD.Text = chiTietHoaDon.MaHoaDon;
                        lbl_TenCN.Text = chiTietHoaDon.HoTen;
                        lbl_NV.Text = chiTietHoaDon.TenNhanVien;
                        lbl_NgayTao.Text = chiTietHoaDon.NgayLap.ToString("dd/MM/yyyy HH:mm:ss");

                        // Đổ dữ liệu dịch vụ
                        dgv_DVD.AutoGenerateColumns = false;
                        dgv_DVD.DataSource = chiTietHoaDon.DanhSachDichVu;
                        dgv_DVD.Columns[0].DataPropertyName = "MaDichVuDat";
                        dgv_DVD.Columns[1].DataPropertyName = "TenLoai";
                        dgv_DVD.Columns[2].DataPropertyName = "TenDichVu";
                        dgv_DVD.Columns[3].DataPropertyName = "NgayDat";
                        dgv_DVD.Columns[3].DefaultCellStyle.Format = "dd/MM/yyyy";
                        dgv_DVD.Columns[4].DataPropertyName = "GiaTien";
                        dgv_DVD.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

                        // Đổ dữ liệu sản phẩm
                        dgvSanPham.AutoGenerateColumns = false;
                        dgvSanPham.DataSource = chiTietHoaDon.DanhSachSanPham;
                        dgvSanPham.Columns[0].DataPropertyName = "MaSanPham";
                        dgvSanPham.Columns[1].DataPropertyName = "TenSanPham";
                        dgvSanPham.Columns[2].DataPropertyName = "SoLuongBan";
                        dgvSanPham.Columns[3].DataPropertyName = "DonGia";
                        dgvSanPham.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

                        // Tính và hiển thị tiền
                        lbl_TongTienDVD.Text = chiTietHoaDon.TongTienDV.ToString("N0") + " đ";
                        lbl_TongTienSP.Text = chiTietHoaDon.TongTienSP.ToString("N0") + " đ";
                        double thanhTien = (chiTietHoaDon.TongTienDV + chiTietHoaDon.TongTienSP) * (1 - chiTietHoaDon.PhanTramGiam);
                        lbl_ThanhTien.Text = thanhTien.ToString("N0") + " đ";
                    }
                    else
                    {
                        ResetForm();
                        MessageBox.Show("Không tìm thấy hóa đơn với mã: " + maHoaDon);
                    }
                }
            }
        }
        private void btn_XuatHD_Click(object sender, EventArgs e)
        {
            if (dgv_HoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để xuất.");
                return;
            }

            string maHoaDon = dgv_HoaDon.SelectedRows[0].Cells["MaHoaDon"].Value?.ToString();
            if (string.IsNullOrEmpty(maHoaDon))
            {
                MessageBox.Show("Mã hóa đơn không hợp lệ.");
                return;
            }

            var chiTiet = busCTHD.GetInvoiceDetails(maHoaDon);
            if (chiTiet == null)
            {
                MessageBox.Show("Không tìm thấy hóa đơn để xuất.");
                return;
            }

            GUI_ChiTietHoaDon formChiTiet = new GUI_ChiTietHoaDon(chiTiet);
            formChiTiet.ShowDialog();
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            LocHoaDonTheoNgay();
            ResetForm();
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            LocHoaDonTheoNgay();
            ResetForm();
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_TimKiem.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                dgv_HoaDon.DataSource = busHD.GetAll();
            }
            else
            {
                dgv_HoaDon.DataSource = busHD.SearchInvoices(keyword);
            }
        }

        private void dgv_HoaDon_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
        
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgv_HoaDon.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn hóa đơn để xoá.");
                return;
            }

            string maHoaDon = dgv_HoaDon.SelectedRows[0].Cells["MaHoaDon"].Value?.ToString();
            if (string.IsNullOrEmpty(maHoaDon))
            {
                MessageBox.Show("Mã hóa đơn không hợp lệ.");
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa hoá đơn này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (busHD.Delete(maHoaDon))
                {
                    MessageBox.Show("Xóa hoá đơn thành công!");
                    dgv_HoaDon.DataSource = busHD.GetAll();
                }
                else
                {
                    MessageBox.Show("Xóa hoá đơn thất bại!");
                }
            }
            ResetForm();
        }

        private void dgv_HoaDon_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }

        private void dgvSanPham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }

        private void dgv_DVD_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }
    }
}
