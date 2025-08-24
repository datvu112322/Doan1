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
    public partial class GUI_TaiKhoan : Form
    {
        BUS_Account bllacc = new BUS_Account();

        public GUI_TaiKhoan()
        {
            InitializeComponent();
        }
        public void LoadDanhSachTaiKhoan()
        {
            dgv_TaiKhoan.DataSource = bllacc.GetAll();
        }

        private void ClearFields()
        {
            txt_tenTK.Text = "";
            txt_MatKhau.Text = "";
            txt_TimKiem.Text = "";
            cbb_VaiTro.SelectedIndex = -1;
        }
        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void guna2CircleButton1_Click(object sender, EventArgs e)
        {
            txt_TimKiem.Text = "";
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void GUI_TaiKhoan_Load(object sender, EventArgs e)
        {
            cbb_VaiTro.Items.Clear();
            cbb_VaiTro.Items.Add("Admin");
            cbb_VaiTro.Items.Add("Nhân viên");

            dgv_TaiKhoan.AutoGenerateColumns = false;
            dgv_TaiKhoan.DataSource = bllacc.GetAll();
            dgv_TaiKhoan.Columns[0].DataPropertyName = "TenDangNhap";
            dgv_TaiKhoan.Columns[1].DataPropertyName = "MatKhau";
            dgv_TaiKhoan.Columns[2].DataPropertyName = "VaiTro";
            dgv_TaiKhoan.CellFormatting += new DataGridViewCellFormattingEventHandler(dgv_TaiKhoan_CellFormatting);
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            GUI_TaoTaiKhoan gUI_TaoTaiKhoan = new GUI_TaoTaiKhoan(this);
            gUI_TaoTaiKhoan.ShowDialog();
        }

        private void dgv_TaiKhoan_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 2 && e.Value != null)
            {
                if (e.Value.ToString() == "0")
                {
                    e.Value = "Quản lý";
                }
                else if (e.Value.ToString() == "1")
                {
                    e.Value = "Nhân viên";
                }
            }
        }

        private void btn_SuaThongTin_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txt_tenTK.Text.Trim();
            string matKhauHienTai = txt_MatKhau.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Vui lòng chọn tài khoản để đổi mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            GUI_DoiMatKhau frm = new GUI_DoiMatKhau(tenDangNhap, matKhauHienTai, this);
            frm.ShowDialog();
        }

        private void btn_XoaTK_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txt_tenTK.Text.Trim();
            if (string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Vui lòng chọn tài khoản để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int vaitro;
            if (!int.TryParse(cbb_VaiTro.SelectedValue?.ToString() ?? cbb_VaiTro.Text, out vaitro))
            {
                MessageBox.Show("Không xác định được vai trò của tài khoản!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            //Không cho xóa tài khoản admin
            if (vaitro == 0)
            {
                MessageBox.Show("Bạn không thể xóa tài khoản Quản lý (Admin)!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            DialogResult result = MessageBox.Show($"Bạn có chắc chắn muốn xóa tài khoản '{tenDangNhap}' không?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                bool success = bllacc.Delete(tenDangNhap);
                if (success)
                {
                    MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgv_TaiKhoan.DataSource = bllacc.GetAll();
                    ClearFields();
                }
                else
                {
                    MessageBox.Show("Xóa tài khoản thất bại!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgv_TaiKhoan_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_TaiKhoan.Rows[e.RowIndex];
                txt_tenTK.Text = row.Cells[0].Value.ToString();
                txt_MatKhau.Text = row.Cells[1].Value.ToString();
                int vaiTro = Convert.ToInt32(row.Cells[2].Value);

                // Đổ ra ComboBox theo vai trò
                if (vaiTro == 0)
                    cbb_VaiTro.SelectedIndex = 0; // Admin
                else if (vaiTro == 1)
                    cbb_VaiTro.SelectedIndex = 1; // Nhân viên
                else
                    cbb_VaiTro.SelectedIndex = -1; // Không xác định
            }
        }

        private void btn_LamMoi_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_TimKiem.Text.Trim();
            List<TaiKhoan> result = bllacc.Search(keyword);
            dgv_TaiKhoan.DataSource = result;
        }
    }
}
