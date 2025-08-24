using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DTO;
using BUS;

namespace DOAN1
{
    public partial class GUI_NhapSanPham : Form
    {
        BUS_Employee busNV = new BUS_Employee();
        BUS_Supplier busNCC = new BUS_Supplier();
        BUS_Product busP = new BUS_Product();
        BUS_ProductType busPT = new BUS_ProductType();
        public GUI_NhapSanPham()
        {
            InitializeComponent();
        }

        private List<DTO_product> danhSachNhap = new List<DTO_product>();     
        private void DinhDangDGV(DataGridView dgv)
        {
            dgv.DefaultCellStyle.Font = new Font("Century Gothic", 12F);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 13F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Century Gothic", 12F);
            dgv.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
        private void LoadComboBoxes()
        {
            // Load nhân viên
            List<NhanVien> employees = busNV.GetAll();
            cbb_NV.DataSource = employees;
            cbb_NV.DisplayMember = "HoTen";
            cbb_NV.ValueMember = "MaNhanVien";
            cbb_NV.SelectedIndex = -1;

            // Load nhà cung cấp
            List<NhaCungCap> suppliers = busNCC.GetAll();
            cbb_NCC.DataSource = suppliers;
            cbb_NCC.DisplayMember = "TenNhaCungCap";
            cbb_NCC.ValueMember = "MaNhaCungCap";
            cbb_NCC.SelectedIndex = -1;

            //Load loại sản phẩm với tùy chọn "Tất cả"
            List<LoaiSanPham> productTypes = busPT.GetAll();
            productTypes.Insert(0, new LoaiSanPham { MaLoaiSanPham = "", TenLoai = "Tất cả" });
            cbb_LoaiSP.DataSource = productTypes;
            cbb_LoaiSP.DisplayMember = "TenLoai";
            cbb_LoaiSP.ValueMember = "MaLoaiSanPham";
            cbb_LoaiSP.SelectedIndex = 0;
            cbb_LoaiSP_SelectedIndexChanged(cbb_LoaiSP, EventArgs.Empty);
        }

        private void RefeshDanhSachSP()
        {
            dgv_DanhSachSP.Rows.Clear();

            foreach (var item in danhSachNhap)
            {
                int rowIndex = dgv_DanhSachSP.Rows.Add();
                dgv_DanhSachSP.Rows[rowIndex].Cells[0].Value = item.MaSanPham;
                dgv_DanhSachSP.Rows[rowIndex].Cells[1].Value = item.TenSanPham;
                dgv_DanhSachSP.Rows[rowIndex].Cells[2].Value = item.TenNhaCungCap;
                dgv_DanhSachSP.Rows[rowIndex].Cells[3].Value = item.DonGia.ToString("N0") + " đ";
                dgv_DanhSachSP.Rows[rowIndex].Cells[4].Value = item.SoLuongMua;
            }
            dgv_DanhSachSP.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
        private void Reset()
        {
            txt_TenSP.Clear();
            txt_DonGia.Clear();
            nup_SL.Value = 0;
            LoadComboBoxes();
            txt_TimKiem.Clear();
        }
        public static string GenerateInvoiceID()
        {
            string datePart = DateTime.Now.ToString("ddMMyyyy");
            string timePart = DateTime.Now.ToString("HHmm");
            return $"PN_{datePart}_{timePart}";
        }
        private void GUI_NhapSanPham_Load(object sender, EventArgs e)
        {
            dgv_SP.AutoGenerateColumns = false;
            dgv_DanhSachSP.AutoGenerateColumns = false;
            dgv_SP.DataSource = busP.GetSanPhamWithLoai_FromProc();
            dgv_SP.Columns[0].DataPropertyName = "MaSanPham";
            dgv_SP.Columns[1].DataPropertyName = "TenSanPham";
            dgv_SP.Columns[2].DataPropertyName = "TenLoai";
            dgv_SP.Columns[3].DataPropertyName = "DonViTinh";
            dgv_SP.Columns[4].DataPropertyName = "DonGia";
            dgv_SP.Columns[5].DataPropertyName = "HanSuDung";
            dgv_SP.Columns[5].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgv_SP.Columns[6].DataPropertyName = "SoLuongTon";
            DinhDangDGV(dgv_SP);
            DinhDangDGV(dgv_DanhSachSP);

            dgv_SP.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);            
            dgv_SP.CellFormatting += dgv_SP_CellFormatting;

            LoadComboBoxes();
            cbb_LoaiSP.SelectedIndexChanged += cbb_LoaiSP_SelectedIndexChanged;
        }

        private void btn_ThemSP_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_TenSP.Text)) return;

            string maSP = dgv_SP.CurrentRow.Cells[0].Value.ToString();
            string tenSP = txt_TenSP.Text;
            double donGiaMoi = double.TryParse(txt_DonGia.Text, out double gia) ? gia : 0;
            int soLuongMoi = (int)nup_SL.Value;
            string maNCC = cbb_NCC.SelectedValue.ToString();
            string tenNCC = cbb_NCC.Text;

            var spTonTai = danhSachNhap.FirstOrDefault(sp => sp.MaSanPham == maSP);

            if (spTonTai != null)
            {
                if (spTonTai.DonGia == donGiaMoi)
                {
                    spTonTai.SoLuongMua += soLuongMoi;
                }
                else
                {
                    var result = MessageBox.Show(
                        "Sản phẩm đã tồn tại nhưng đơn giá khác.\nBạn có muốn cập nhật đơn giá mới và thêm số lượng không?",
                        "Xác nhận",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        spTonTai.DonGia = donGiaMoi; // Cập nhật đơn giá mới
                        spTonTai.SoLuongMua += soLuongMoi;
                    }
                    else
                    {
                        // Không cập nhật, không thêm
                        return;
                    }
                }
            }
            else
            {
                danhSachNhap.Add(new DTO_product()
                {
                    MaSanPham = maSP,
                    TenSanPham = tenSP,
                    DonGia = donGiaMoi,
                    SoLuongMua = soLuongMoi,
                    MaNhaCungCap = maNCC,
                    TenNhaCungCap = tenNCC
                });
            }
            Reset();
            RefeshDanhSachSP();
        }

        private void btn_TaoPhieuNhap_Click(object sender, EventArgs e)
        {
            string maPhieuNhap = GenerateInvoiceID();
            string maNhanVien = cbb_NV.SelectedValue.ToString();
            DateTime ngayNhap = DateTime.Now;

            List<DTO_product> dsSanPhamNhap = danhSachNhap;
            double tongSP = dsSanPhamNhap.Sum(sp => sp.SoLuongMua * sp.DonGia);
            if (dsSanPhamNhap.Count == 0)
            {
                MessageBox.Show("Vui lòng thêm sản phẩm vào danh sách trước khi tạo phiếu nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DTO_EntryDetails phieuNhapTam = new DTO_EntryDetails
            {
                MaPhieuNhap = maPhieuNhap,
                MaNhanVien = maNhanVien,
                TenNhanVien = cbb_NV.Text,
                NgayNhap = ngayNhap,
                DanhSachNhap = dsSanPhamNhap,
                TongTienSP = tongSP
            };

            GUI_ThanhToanPhieuNhap phieuNhap = new GUI_ThanhToanPhieuNhap(phieuNhapTam, this);
            this.Hide(); // Ẩn form hiện tại
            phieuNhap.ShowDialog();
            this.Show(); // Hiển thị lại form sau khi đóng form ThanhToanPhieuNhap
        }
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                this.Close(); // Đóng form khi nhấn ESC
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (dgv_DanhSachSP.CurrentRow != null && dgv_DanhSachSP.CurrentRow.Index >= 0)
            {
                string maSP = dgv_DanhSachSP.CurrentRow.Cells[0].Value.ToString();
                string tenSP = dgv_DanhSachSP.CurrentRow.Cells[1].Value.ToString();

                var confirmResult = MessageBox.Show(
                    $"Bạn có chắc chắn muốn xóa sản phẩm {tenSP} khỏi danh sách nhập?",
                    "Xác nhận xóa",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (confirmResult == DialogResult.Yes)
                {
                    // Xóa khỏi danh sách
                    danhSachNhap.RemoveAll(x => x.MaSanPham == maSP);
                    RefeshDanhSachSP();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void dgv_SP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_SP.Rows[e.RowIndex];

                txt_TenSP.Text = row.Cells[1].Value.ToString();
                txt_DonGia.Text = row.Cells[4].Value.ToString();
                nup_SL.Value = 1;
            }
        }

        private void dgv_DanhSachSP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dgv_DanhSachSP.Rows[e.RowIndex].Selected = true;
            }
        }

        private void dgv_SP_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }

        private void dgv_DanhSachSP_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_TimKiem.Text;

            List<DTO_product> result = busP.Search(keyword);
            if (result != null && result.Count > 0)
            {
                dgv_SP.DataSource = result;
            }
            else
            {
                dgv_SP.DataSource = busP.GetSanPhamWithLoai_FromProc();
            }
        }

        private void cbb_LoaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_LoaiSP.SelectedIndex != -1)
            {
                string maLoai = cbb_LoaiSP.SelectedValue.ToString();

                if (string.IsNullOrEmpty(maLoai))
                {
                    dgv_SP.DataSource = busP.GetSanPhamWithLoai_FromProc();
                }
                else
                {
                    dgv_SP.DataSource = busP.GetSanPhamByType(maLoai);
                }
            }
        }
    }
}
