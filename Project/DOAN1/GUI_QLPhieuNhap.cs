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
using Xceed.Drawing;

namespace DOAN1
{
    public partial class GUI_QLPhieuNhap : Form
    {
        BUS_Entry busPN = new BUS_Entry();
        bool isLoading = true;
        BUS_EntryDetails busCTPN = new BUS_EntryDetails();
        private DTO_Account currentUser;
        public GUI_QLPhieuNhap(DTO_Account user)
        {
            InitializeComponent();
            currentUser = user;
            if(currentUser.Role != 0)
            {
                btn_Xoa.Visible = false;
            }
        }
        private void Reset()
        {
            lbl_MaPN.Text = "";
            lbl_NV.Text = "";
            lbl_NgayTao.Text = "";
            lbl_ThanhTien.Text = "";
            dgvSanPhamNhap.DataSource = null;
            txt_TimKiem.Clear();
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
            dgv_PhieuNhap.DataSource = busPN.GetEntriesDateRange(fromDate, toDate);
        }
        private void InitDateRange(List<DTO_Entry> phieuNhaps)
        {
            if (phieuNhaps != null && phieuNhaps.Count > 0)
            {
                var minDate = phieuNhaps.Min(hd => hd.NgayNhap).Date;
                var maxDate = phieuNhaps.Max(hd => hd.NgayNhap).Date;

                dtpFrom.Value = minDate;
                dtpTo.Value = maxDate.AddDays(1); // để lọc được cả ngày lớn nhất
            }
        }
        private void GUI_QLPhieuNhap_Load(object sender, EventArgs e)
        {
            isLoading = true;
            dgv_PhieuNhap.AutoGenerateColumns = false;
            dgv_PhieuNhap.Columns[0].DataPropertyName = "MaPhieuNhap";
            dgv_PhieuNhap.Columns[1].DataPropertyName = "NgayNhap";
            dgv_PhieuNhap.Columns[1].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgv_PhieuNhap.Columns[2].DataPropertyName = "TenNhanVien";
            var phieuNhaps = busPN.GetAll();
            dgv_PhieuNhap.DataSource = phieuNhaps;
            InitDateRange(phieuNhaps);
            LocHoaDonTheoNgay();
            dgv_PhieuNhap.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            isLoading = false;
        }

        private void dgv_PhieuNhap_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            
        }

        private void dgv_PhieuNhap_SelectionChanged(object sender, EventArgs e)
        {
            if (isLoading) return; // Tránh xử lý khi đang load dữ liệu
            if(dgv_PhieuNhap.SelectedRows.Count > 0)
            {
                var selectedRow = dgv_PhieuNhap.SelectedRows[0];
                if (selectedRow.Cells["MaPhieuNhap"]?.Value != null)
                {
                    string maPhieuNhap = selectedRow.Cells["MaPhieuNhap"].Value.ToString();
                    var chiTietPhieuNhap = busCTPN.GetEntryDetails(maPhieuNhap);
                    if(chiTietPhieuNhap != null)
                    {
                        // Đổ dữ liệu ra label
                        lbl_MaPN.Text = chiTietPhieuNhap.MaPhieuNhap;
                        lbl_NV.Text = chiTietPhieuNhap.TenNhanVien;
                        lbl_NgayTao.Text = chiTietPhieuNhap.NgayNhap.ToString("dd/MM/yyyy HH:mm:ss");
                        lbl_ThanhTien.Text = chiTietPhieuNhap.TongTienSP.ToString("N0") + " đ";
                        dgvSanPhamNhap.AutoGenerateColumns = false;
                        dgvSanPhamNhap.DataSource = chiTietPhieuNhap.DanhSachNhap;

                        if (chiTietPhieuNhap.DanhSachNhap != null && chiTietPhieuNhap.DanhSachNhap.Count > 0)
                        {
                            dgvSanPhamNhap.Columns[0].DataPropertyName = "MaSanPham";
                            dgvSanPhamNhap.Columns[1].DataPropertyName = "TenSanPham";
                            dgvSanPhamNhap.Columns[2].DataPropertyName = "TenNhaCungCap";
                            dgvSanPhamNhap.Columns[3].DataPropertyName = "SoLuongMua";
                            dgvSanPhamNhap.Columns[4].DataPropertyName = "DonGia";

                            dgvSanPhamNhap.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                        }
                        else
                        {
                            dgvSanPhamNhap.DataSource = null;
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Không tìm thấy chi tiết phiếu nhập cho mã: {maPhieuNhap}");
                    }
                }
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgv_PhieuNhap.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập để xoá.");
                return;
            }

            string maPhieuNhap = dgv_PhieuNhap.SelectedRows[0].Cells["MaPhieuNhap"].Value?.ToString();
            if (string.IsNullOrEmpty(maPhieuNhap))
            {
                MessageBox.Show("Mã phiếu nhập không hợp lệ.");
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa phiếu nhập này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (busPN.Delete(maPhieuNhap))
                {
                    MessageBox.Show("Xóa phiếu nhập thành công!");
                    dgv_PhieuNhap.DataSource = busPN.GetAll();
                }
                else
                {
                    MessageBox.Show("Xóa phiếu nhập thất bại!");
                }
            }
            Reset();
        }

        private void btn_XuatHD_Click(object sender, EventArgs e)
        {
            if (dgv_PhieuNhap.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn phiếu nhập để xuất.");
                return;
            }

            string maPhieuNhap = dgv_PhieuNhap.SelectedRows[0].Cells["MaPhieuNhap"].Value?.ToString();
            if (string.IsNullOrEmpty(maPhieuNhap))
            {
                MessageBox.Show("Mã phiếu nhập không hợp lệ.");
                return;
            }

            var chiTiet = busCTPN.GetEntryDetails(maPhieuNhap);
            if (chiTiet == null)
            {
                MessageBox.Show("Không tìm thấy chi tiết hóa đơn.");
                return;
            }

            GUI_ChiTietPhieuNhap formChiTiet = new GUI_ChiTietPhieuNhap(chiTiet);
            formChiTiet.ShowDialog();
        }

        private void dgvSanPhamNhap_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }

        private void dtpFrom_ValueChanged(object sender, EventArgs e)
        {
            LocHoaDonTheoNgay();
            Reset();
        }

        private void dtpTo_ValueChanged(object sender, EventArgs e)
        {
            LocHoaDonTheoNgay();
            Reset();
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_TimKiem.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                dgv_PhieuNhap.DataSource = busPN.GetAll();
            }
            else
            {
                var results = busPN.SearchEntries(keyword);
                dgv_PhieuNhap.DataSource = results;
            }

            // Gán lại tên chủ nuôi và nhân viên sau khi đổi DataSource
            for (int i = 0; i < dgv_PhieuNhap.Rows.Count; i++)
            {
                var pn = dgv_PhieuNhap.Rows[i].DataBoundItem as HoaDon;
                if (pn != null)
                {
                    dgv_PhieuNhap.Rows[i].Cells[2].Value = pn.NhanVien?.HoTen ?? "";
                }
            }
        }
    }
}
