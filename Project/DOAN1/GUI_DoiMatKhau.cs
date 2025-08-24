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
    public partial class GUI_DoiMatKhau : Form
    {
        BUS_Account bllacc = new BUS_Account();
        private string tenDangNhap;
        private string matKhauCuFromDB;
        private GUI_TaiKhoan formTaiKhoan;
        public GUI_DoiMatKhau(string username, string matkhau, GUI_TaiKhoan formTaiKhoan)
        {
            InitializeComponent();
            tenDangNhap = username;
            matKhauCuFromDB = matkhau;
            this.formTaiKhoan = formTaiKhoan;
            txt_MatKhauCu.Text = matKhauCuFromDB;
            this.FormClosed += GUI_DoiMatKhau_FormClosed;
        }

        private void btn_XacNhan_Click(object sender, EventArgs e)
        {
            string matKhauCuNhap = txt_MatKhauCu.Text.Trim();
            string matKhauMoi = txt_MatKhauMoi.Text.Trim();
            string xacNhanMK = txt_XacNhan.Text.Trim();
            if (string.IsNullOrEmpty(matKhauCuNhap) || string.IsNullOrEmpty(matKhauMoi) || string.IsNullOrEmpty(xacNhanMK))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra mật khẩu cũ đúng
            if (matKhauCuNhap != matKhauCuFromDB)
            {
                MessageBox.Show("Mật khẩu cũ không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra xác nhận mật khẩu
            if (matKhauMoi != xacNhanMK)
            {
                MessageBox.Show("Xác nhận mật khẩu không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            TaiKhoan tk = new TaiKhoan
            {
                TenDangNhap = tenDangNhap,
                MatKhau = matKhauMoi
            };

            bool ketQua = bllacc.Update(tk);
            if (ketQua)
            {
                MessageBox.Show("Đổi mật khẩu thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Không thể cập nhật mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void GUI_DoiMatKhau_FormClosed(object sender, FormClosedEventArgs e)
        {
            formTaiKhoan.LoadDanhSachTaiKhoan();
        }
    }
}
