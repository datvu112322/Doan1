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
    public partial class GUI_QLSanPham : Form
    {
        BUS_Product busP = new BUS_Product();
        BUS_ProductType busPT = new BUS_ProductType();
        public GUI_QLSanPham()
        {
            InitializeComponent();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            
        }

        private void LoadDonVi()
        {
            cbb_DonVi.Items.Clear();
            // Chai 1ml - 100ml
            for (int i = 1; i <= 100; i++)
            {
                cbb_DonVi.Items.Add($"Chai {i}ml");
            }
            // Chai 1l - 100l
            for (int i = 1; i <= 100; i++)
            {
                cbb_DonVi.Items.Add($"Chai {i}l");
            }
            // Gói 1g - 1000g
            for (int i = 1; i <= 1000; i++)
            {
                cbb_DonVi.Items.Add($"Gói {i}g");
            }
            // Gói 1kg - 100kg
            for (int i = 1; i <= 100; i++)
            {
                cbb_DonVi.Items.Add($"Gói {i}kg");
            }
            // Túi 1g - 100g
            for (int i = 1; i <= 100; i++)
            {
                cbb_DonVi.Items.Add($"Túi {i}kg");
            }
            // Túi 1kg - 100kg
            for (int i = 1; i <= 100; i++)
            {
                cbb_DonVi.Items.Add($"Túi {i}kg");
            }

            // Hộp và Cái (không có số)
            cbb_DonVi.Items.Add("Hộp");
            cbb_DonVi.Items.Add("Cái");

            cbb_DonVi.DropDownStyle = ComboBoxStyle.DropDownList;
            cbb_DonVi.SelectedIndex = 0;
        }
        private void GUI_QLSanPham_Load(object sender, EventArgs e)
        {
            DateTimePK.MinDate = DateTime.Today.AddMonths(6);
            dgv_SP.AutoGenerateColumns = false;
            dgv_SP.DataSource = busP.GetSanPhamWithLoai_FromProc();
            LoadDonVi();
            dgv_SP.Columns[0].DataPropertyName = "MaSanPham";
            dgv_SP.Columns[1].DataPropertyName = "TenSanPham";
            dgv_SP.Columns[2].DataPropertyName = "TenLoai";
            dgv_SP.Columns[3].DataPropertyName = "MoTaLoai";
            dgv_SP.Columns[4].DataPropertyName = "DonViTinh";
            dgv_SP.Columns[5].DataPropertyName = "DonGia";
            dgv_SP.Columns[6].DataPropertyName = "HanSuDung";
            dgv_SP.Columns[6].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgv_SP.Columns[7].DataPropertyName = "SoLuongTon";
            dgv_SP.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            List<LoaiSanPham> productTypes = busPT.GetAll();
            cbb_LoaiSP.DataSource = productTypes;
            cbb_LoaiSP.DisplayMember = "TenLoai";
            cbb_LoaiSP.ValueMember = "MaLoaiSanPham";

            cbb_LoaiSP.SelectedIndexChanged += cbb_LoaiSP_SelectedIndexChanged;
        }

        private string _selectedMaSP;
        private void dgv_SP_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_SP.Rows[e.RowIndex];
                _selectedMaSP = row.Cells[0].Value.ToString();
                txt_TenSP.Text = row.Cells[1].Value.ToString();
                string tenLoai = row.Cells[2].Value.ToString();
                LoaiSanPham loai = ((List<LoaiSanPham>)cbb_LoaiSP.DataSource).FirstOrDefault(l => l.TenLoai == tenLoai);
                if (loai != null)
                {
                    cbb_LoaiSP.SelectedValue = loai.MaLoaiSanPham;
                }

                txt_MoTa.Text = row.Cells[3].Value.ToString();
                cbb_DonVi.SelectedItem = row.Cells[4].Value.ToString();
                txt_DonGia.Text = row.Cells[5].Value.ToString();
                if (row.Cells[6].Value != null)
                {
                    DateTime hanSuDung;
                    if (DateTime.TryParse(row.Cells[6].Value.ToString(), out hanSuDung))
                    {
                        DateTimePK.Value = hanSuDung;
                    }
                }
                txt_SL.Text = row.Cells[7].Value.ToString();
                
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenSP.Text) || string.IsNullOrEmpty(_selectedMaSP))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }
            SanPham sp = new SanPham
            {
                MaSanPham = _selectedMaSP,
                TenSanPham = txt_TenSP.Text,
                MaLoaiSanPham = cbb_LoaiSP.SelectedValue.ToString(),               
                DonViTinh = cbb_DonVi.SelectedItem.ToString(),
                DonGia = double.Parse(txt_DonGia.Text),
                HanSuDung = DateTimePK.Value,
                SoLuongTon = int.Parse(txt_SL.Text)
            };

            if (busP.Update(sp))
            {
                MessageBox.Show("Cập nhật sản phẩm thành công!");
                dgv_SP.DataSource = busP.GetSanPhamWithLoai_FromProc();
                _selectedMaSP = null;
            }
            else
            {
                MessageBox.Show("Cập nhật sản phẩm thất bại!");
            }
            Reset();
        }

        private void cbb_LoaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_LoaiSP.SelectedIndex != -1)
            {
                // Lấy thông tin loại sản phẩm đã chọn
                string selectedMaLoai = cbb_LoaiSP.SelectedValue.ToString();
                LoaiSanPham selectedLoai = busPT.GetAll().FirstOrDefault(x => x.MaLoaiSanPham == selectedMaLoai);

                // Cập nhật mô tả vào TextBox
                if (selectedLoai != null)
                {
                    txt_MoTa.Text = selectedLoai.MoTa;
                }
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenSP.Text) || string.IsNullOrEmpty(txt_DonGia.Text)
                || string.IsNullOrEmpty(txt_SL.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin sản phẩm.");
                return;
            }

            if (string.IsNullOrEmpty(txt_DonGia.Text) || !double.TryParse(txt_DonGia.Text, out double donGia))
            {
                MessageBox.Show("Vui lòng nhập đơn giá hợp lệ.");
                return;
            }

            // Kiểm tra tên sản phẩm đã tồn tại chưa
            var spList = busP.GetAll();
            bool isTrungTen = spList.Any(p => p.TenSanPham == txt_TenSP.Text);
            if (isTrungTen)
            {
                MessageBox.Show("Sản phẩm đã tồn tại.");
                return;
            }

            // Tạo đối tượng sản phẩm mới
            SanPham sp = new SanPham
            {
                MaSanPham = _selectedMaSP,
                TenSanPham = txt_TenSP.Text,
                MaLoaiSanPham = cbb_LoaiSP.SelectedValue.ToString(),
                DonViTinh = cbb_DonVi.SelectedItem?.ToString(),
                DonGia = donGia,
                HanSuDung = DateTimePK.Value,
                SoLuongTon = int.Parse(txt_SL.Text),
                TrangThai = 1
            };

            if (busP.Add(sp))
            {
                MessageBox.Show("Thêm sản phẩm thành công!");
                dgv_SP.DataSource = busP.GetSanPhamWithLoai_FromProc();
            }
            else
            {
                MessageBox.Show("Thêm sản phẩm thất bại!");
            }
            Reset();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenSP.Text) || string.IsNullOrEmpty(_selectedMaSP))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm để xóa.");
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (busP.Delete(_selectedMaSP))
                {
                    MessageBox.Show("Xóa sản phẩm thành công!");
                    dgv_SP.DataSource = busP.GetSanPhamWithLoai_FromProc();
                    _selectedMaSP = null;
                }
                else
                {
                    MessageBox.Show("Xóa sản phẩm thất bại!");
                }
                Reset();
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            Reset();
            dgv_SP.DataSource = busP.GetSanPhamWithLoai_FromProc();
        }

        private void Reset()
        {
            txt_TenSP.Clear();
            txt_DonGia.Clear();
            cbb_DonVi.SelectedIndex = -1;
            cbb_LoaiSP.SelectedIndex = -1;
            txt_SL.Clear();
            txt_MoTa.Clear();
            DateTimePK.Value = DateTime.Now;
            txt_TimKiem.Clear();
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

        private void txt_SL_TextChanged(object sender, EventArgs e)
        {

        }

        private void txt_SL_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) || txt_SL.Text.Length >= 10)
            {
                e.Handled = true; // Ngăn không cho nhập ký tự không phải số
            }
        }

        private void txt_DonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) || txt_DonGia.Text.Length >= 10)
            {
                e.Handled = true; // Ngăn không cho nhập ký tự không phải số
            }
        }

        private void txt_TenSP_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; // Ngăn không cho nhập ký tự không phải chữ cái
            }
        }

        private void btn_Nhap_Click(object sender, EventArgs e)
        {
            GUI_NhapSanPham frm = new GUI_NhapSanPham();
            frm.ShowDialog();
        }

        private void DateTimePK_ValueChanged(object sender, EventArgs e)
        {
            DateTime hanToiThieu = DateTime.Today.AddMonths(6);

            if (DateTimePK.Value < hanToiThieu)
            {
                MessageBox.Show("Hạn sử dụng phải ít nhất cách ngày hiện tại 6 tháng!", "Lỗi hạn sử dụng", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DateTimePK.Value = hanToiThieu;
            }
        }
    }
}
