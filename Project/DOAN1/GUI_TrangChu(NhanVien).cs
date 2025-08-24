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
    public partial class GUI_TrangChu_NhanVien_ : Form
    {
        private Form activateForm = null;
        private bool isCollapsed;
        private DTO_Account currentUser;
        public GUI_TrangChu_NhanVien_(DTO_Account user)
        {
            InitializeComponent();
            currentUser = user;
            LoadUserInfo();
        }
        private void LoadUserInfo()
        {
            lbl_User.Text = currentUser.UserName;

            if (currentUser.Role == 0)
                lbl_Role.Text = "Quản lý";
            else if (currentUser.Role == 1)
                lbl_Role.Text = "Nhân viên";
            else
                lbl_Role.Text = "Khác";
        }
        private void GUI_TrangChu_NhanVien__Load(object sender, EventArgs e)
        {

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
            panel_NoiDung.Controls.Clear();
            panel_NoiDung.Controls.Add(childForm);
            panel_NoiDung.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        private void btn_QLThuCung_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_QuanLyThuCung());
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

        private void btn_KhoSP_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_QLSanPham());
        }

        private void btn_QLKH_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_KhachHang());
        }

        private void btn_DatDichVu_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_DatDichVu());
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_QLDatDichVu());
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (isCollapsed)
            {
                pn_Dropdown.Height += 10;
                if(pn_Dropdown.Size == pn_Dropdown.MaximumSize)
                {
                    timer1.Stop();
                    isCollapsed = false;
                }
            }
            else
            {
                pn_Dropdown.Height -= 10;
                if (pn_Dropdown.Size == pn_Dropdown.MinimumSize)
                {
                    timer1.Stop();
                    isCollapsed = true;
                }
            }
        }

        private void btn_HoaDon_Click(object sender, EventArgs e)
        {
            if (isCollapsed)
                timer1.Start();
            else
                timer1.Start();
        }

        private void btn_HDB_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_QLHoaDon(currentUser));
            if (!isCollapsed)
                timer1.Start();
        }

        private void btn_PhieuNhap_Click(object sender, EventArgs e)
        {
            openChildForm(new GUI_QLPhieuNhap(currentUser));
            if (!isCollapsed)
                timer1.Start();
        }
    }
}
