using BUS;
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

namespace DOAN1
{
    public partial class frm_Login : Form
    {
        BUS_Account bllacc = new BUS_Account();
        public frm_Login()
        {
            InitializeComponent();
            this.AcceptButton = btn_DangNhap; // Đặt nút đăng nhập là nút mặc định khi nhấn Enter
            this.CancelButton = btn_Cancel; // Đặt nút thoát là nút hủy khi nhấn Esc
        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Bạn có chắc muốn thoát không?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit(); 
            }
        }

        private void ckb_MK_CheckedChanged(object sender, EventArgs e)
        {
            if (ckb_MK.Checked)
            {
                // Hiển thị mật khẩu
                txt_MatKhau.UseSystemPasswordChar = false;
            }
            else
            {
                // Ẩn mật khẩu
                txt_MatKhau.UseSystemPasswordChar = true;
            }

        }

        private void frm_Login_Load(object sender, EventArgs e)
        {
            cbb_ChucVu.Items.Add("Quản lý");
            cbb_ChucVu.Items.Add("Nhân viên");
            cbb_ChucVu.SelectedIndex = 0; // Chọn mặc định là "Quản lý"
        }

        private void btn_DangNhap_Click(object sender, EventArgs e)
        {
            string username = txt_TenDN.Text.Trim();
            string password = txt_MatKhau.Text.Trim();
            int selectedRole = cbb_ChucVu.SelectedIndex;

            // Kiểm tra bỏ trống từng ô riêng lẻ
            if (string.IsNullOrEmpty(username) && string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập Tên đăng nhập và Mật khẩu.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Vui lòng nhập Tên đăng nhập.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập Mật khẩu.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Kiểm tra chức vụ
            if (selectedRole == -1)
            {
                MessageBox.Show("Vui lòng chọn Chức vụ.", "Thiếu thông tin",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Gọi tới BUS để kiểm tra tài khoản theo username
            DTO_Account acc = bllacc.GetAccountByUsername(username);

            if (acc == null)
            {
                MessageBox.Show("Không tồn tại tài khoản này.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra mật khẩu
            if (acc.PassWord != password)
            {
                MessageBox.Show("Mật khẩu không đúng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Kiểm tra role và chuyển form
            if (selectedRole == 0) // Quản lý
            {
                if (acc.Role == 0)
                {
                    GUI_TrangChu f = new GUI_TrangChu(acc);
                    f.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Bạn không có quyền truy cập với chức vụ Quản lý.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else if (selectedRole == 1) // Nhân viên
            {
                if (acc.Role == 1 || acc.Role == 0)
                {
                    GUI_TrangChu_NhanVien_ formNhanVien = new GUI_TrangChu_NhanVien_(acc);
                    formNhanVien.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Bạn không có quyền truy cập với chức vụ Nhân viên.", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
