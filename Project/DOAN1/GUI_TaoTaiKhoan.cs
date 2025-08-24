using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;
using DTO;
using BUS;

namespace DOAN1
{
    public partial class GUI_TaoTaiKhoan : Form
    {
        BUS_Account busAcc = new BUS_Account();
        public GUI_TaoTaiKhoan(GUI_TaiKhoan parent)
        {
            InitializeComponent();
            this.formTaiKhoan = parent;
        }

        private GUI_TaiKhoan formTaiKhoan;

        private void ClearFields()
        {
            txt_TenTaiKhoan.Text = "";
            txt_MatKhau.Text = "";
            txt_XacNhanMK.Text = "";
            cbb_VaiTro.SelectedIndex = -1;
        }
        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenTaiKhoan.Text) || string.IsNullOrEmpty(txt_MatKhau.Text) 
                || string.IsNullOrEmpty(txt_XacNhanMK.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin.", "Thông báo");
                return;
            }

            if (txt_MatKhau.Text != txt_XacNhanMK.Text)
            {
                MessageBox.Show("Mật khẩu xác nhận không khớp!", "Lỗi");
                return;
            }
            TaiKhoan taiKhoan = new TaiKhoan
            {
                TenDangNhap = txt_TenTaiKhoan.Text.Trim(),
                MatKhau = txt_MatKhau.Text.Trim(),
                VaiTro = cbb_VaiTro.SelectedIndex
            };
            if (busAcc.Add(taiKhoan))
            {
                MessageBox.Show("Tạo tài khoản thành công!", "Thông báo");
                ClearFields();
            }
            else
            {
                MessageBox.Show("Tài khoản đã tồn tại hoặc có lỗi xảy ra!", "Lỗi");
            }
        }

        private void btn_Huy_Click(object sender, EventArgs e)
        {
            formTaiKhoan.LoadDanhSachTaiKhoan();
            this.Close();
        }

        private void GUI_TaoTaiKhoan_Load(object sender, EventArgs e)
        {
            cbb_VaiTro.Items.Add("Admin");
            cbb_VaiTro.Items.Add("Nhân viên");
            cbb_VaiTro.SelectedIndex = 1; // Đặt giá trị mặc định là nhân viên
        }
    }
}
