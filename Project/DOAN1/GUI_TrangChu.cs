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
    public partial class GUI_TrangChu : Form
    {
        private Form activateForm = null;
        private DTO_Account currentAccount;

        public GUI_TrangChu(DTO_Account acc)
        {
            InitializeComponent();
            currentAccount = acc;
            LoadAccountInfo();
        }
        private void LoadAccountInfo()
        {
            lbl_User.Text = currentAccount.UserName;

            if (currentAccount.Role == 0)
                lbl_Role.Text = "Quản lý";
            else if (currentAccount.Role == 1)
                lbl_Role.Text = "Nhân viên";
            else
                lbl_Role.Text = "Khác";
        }
        private void btn_QLTaiKhoan_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_TaiKhoan());
        }

        public void openChildForm(Form childForm)
        {
            if (activateForm != null)
                activateForm.Close();
            activateForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            lblTitle.Text = childForm.Text;
            panel_NoiDung.Controls.Add(childForm);
            panel_NoiDung.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btn_DangXuat_Click(object sender, EventArgs e)
        {
            frm_Login loginForm = new frm_Login();
            loginForm.Show();
            this.Hide();
        }

        private void btn_Cancel_Click(object sender, EventArgs e)
        {
            DialogResult dialogResult = MessageBox.Show("Bạn có chắc muốn thoát không?", "Thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (dialogResult == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btn_QLNhanVien_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_QuanLyNV());
        }

        private void btn_KhuyenMai_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_KhuyenMai());
        }

        private void btn_QLDichVu_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_QLDichVu());
        }
        private void btn_ThongKe_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_ThongKeDoanhThu());
        }
    }
}
