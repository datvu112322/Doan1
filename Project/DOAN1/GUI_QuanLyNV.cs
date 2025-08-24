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
    public partial class GUI_QuanLyNV : Form
    {
        BUS_Employee bus = new BUS_Employee();
        public GUI_QuanLyNV()
        {
            InitializeComponent();
        }

        private void GUI_QuanLyNV_Load(object sender, EventArgs e)
        {
            cbb_GioiTinh.Items.Add("Nam");
            cbb_GioiTinh.Items.Add("Nữ");
            cbb_GioiTinh.SelectedIndex = 0;

            dgv_NhanVien.AutoGenerateColumns = false;
            dgv_NhanVien.DataSource = bus.GetAll();
            dgv_NhanVien.Columns[0].DataPropertyName = "MaNhanVien";
            dgv_NhanVien.Columns[1].DataPropertyName = "HoTen";
            dgv_NhanVien.Columns[2].DataPropertyName = "GioiTinh";
            dgv_NhanVien.Columns[3].DataPropertyName = "NgaySinh";
            dgv_NhanVien.Columns[3].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgv_NhanVien.Columns[4].DataPropertyName = "SoDienThoai";
            dgv_NhanVien.Columns[5].DataPropertyName = "Email";
            dgv_NhanVien.Columns[6].DataPropertyName = "DiaChi";

            dgv_NhanVien.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void cbb_GioiTinh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_TimKiem.Text;

            List<NhanVien> result = bus.Search(keyword);

            dgv_NhanVien.DataSource = result;
        }

        private string _selectedMaNV;

        private void dgv_NhanVien_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_NhanVien.Rows[e.RowIndex];
                _selectedMaNV = row.Cells[0].Value.ToString();
                txt_TenNV.Text = row.Cells[1].Value.ToString();
                cbb_GioiTinh.SelectedItem = row.Cells[2].Value.ToString();
                DateTimePK.Value = Convert.ToDateTime(row.Cells[3].Value);
                txt_SDT.Text = row.Cells[4].Value.ToString();
                txt_Email.Text = row.Cells[5].Value.ToString();
                txt_DiaChi.Text = row.Cells[6].Value.ToString();
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenNV.Text) || string.IsNullOrEmpty(txt_SDT.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            // Kiểm tra tên nhân viên đã tồn tại chưa
            var existing = bus.GetAll().FirstOrDefault(nhanvien => nhanvien.HoTen.Trim().ToLower() == txt_TenNV.Text.Trim().ToLower());
            if (existing != null)
            {
                DialogResult result = MessageBox.Show(
                    "Tên nhân viên đã tồn tại.\nBạn có muốn kiểm tra các thông tin còn lại không?",
                    "Trùng tên",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // So sánh thông tin các trường
                    string thongTinKhac = "";
                    if (existing.GioiTinh != cbb_GioiTinh.SelectedItem.ToString())
                        thongTinKhac += $"- Giới tính khác: {existing.GioiTinh} vs {cbb_GioiTinh.SelectedItem}\n";

                    if (existing.NgaySinh.Date != DateTimePK.Value.Date)
                        thongTinKhac += $"- Ngày sinh khác: {existing.NgaySinh.ToShortDateString()} vs {DateTimePK.Value.ToShortDateString()}\n";

                    if (existing.SoDienThoai != txt_SDT.Text)
                        thongTinKhac += $"- Số điện thoại khác: {existing.SoDienThoai} vs {txt_SDT.Text}\n";

                    if (existing.Email != txt_Email.Text)
                        thongTinKhac += $"- Email khác: {existing.Email} vs {txt_Email.Text}\n";

                    if (existing.DiaChi != txt_DiaChi.Text)
                        thongTinKhac += $"- Địa chỉ khác: {existing.DiaChi} vs {txt_DiaChi.Text}\n";

                    if (string.IsNullOrEmpty(thongTinKhac))
                    {
                        MessageBox.Show("Thông tin trùng khớp hoàn toàn với nhân viên đã có!", "Kiểm tra hoàn tất");
                        return;
                    }
                    else
                        MessageBox.Show("Có sự khác biệt:\n" + thongTinKhac, "So sánh thông tin");
                }
            }

            // Nếu không trùng tên hoặc người dùng muốn tiếp tục thêm
            NhanVien nv = new NhanVien
            {
                HoTen = txt_TenNV.Text,
                GioiTinh = cbb_GioiTinh.SelectedItem.ToString(),
                NgaySinh = DateTimePK.Value,
                SoDienThoai = txt_SDT.Text,
                Email = txt_Email.Text,
                DiaChi = txt_DiaChi.Text
            };

            if (bus.Add(nv))
            {
                MessageBox.Show("Thêm nhân viên thành công!");
                dgv_NhanVien.DataSource = bus.GetAll();
            }
            else
            {
                MessageBox.Show("Thêm nhân viên thất bại!");
            }

            ResetFields();
        }

        private void ResetFields()
        {
            txt_TenNV.Clear();
            txt_SDT.Clear();
            txt_Email.Clear();
            txt_DiaChi.Clear();
            cbb_GioiTinh.SelectedIndex = 0;
            DateTimePK.Value = DateTime.Now;
            _selectedMaNV = null;
            txt_TimKiem.Clear();
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            ResetFields();
            dgv_NhanVien.DataSource = bus.GetAll();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenNV.Text) || string.IsNullOrEmpty(_selectedMaNV))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }
            NhanVien nv = new NhanVien
            {
                MaNhanVien = _selectedMaNV,
                HoTen = txt_TenNV.Text,
                GioiTinh = cbb_GioiTinh.SelectedItem.ToString(),
                NgaySinh = DateTimePK.Value,
                SoDienThoai = txt_SDT.Text,
                Email = txt_Email.Text,
                DiaChi = txt_DiaChi.Text
            };

            if (bus.Update(nv))
            {
                MessageBox.Show("Cập nhật nhân viên thành công!");
                dgv_NhanVien.DataSource = bus.GetAll();                
            }
            else
            {
                MessageBox.Show("Cập nhật nhân viên thất bại!");
            }
            ResetFields();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenNV.Text) || string.IsNullOrEmpty(_selectedMaNV))
            {
                MessageBox.Show("Vui lòng chọn nhân viên để xóa.");
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhân viên này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (bus.Delete(_selectedMaNV))
                {
                    MessageBox.Show("Xóa nhân viên thành công!");
                    dgv_NhanVien.DataSource = bus.GetAll();
                }
                else
                {
                    MessageBox.Show("Xóa nhân viên thất bại!");
                }
            }
            ResetFields();
        }

        private void txt_SDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar))
            {
                e.Handled = false; // Luôn cho phép Backspace, Delete, v.v.
            }
            else if (!char.IsDigit(e.KeyChar) || txt_SDT.Text.Length >= 10)
            {
                e.Handled = true; // Chặn nếu không phải số, hoặc vượt quá 10 ký tự
            }
        }

        private void txt_SDT_Leave(object sender, EventArgs e)
        {
            if(txt_SDT.Text.Length < 10)
            {
                MessageBox.Show("Số điện thoại phải có ít nhất 10 chữ số.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void txt_Email_TextChanged(object sender, EventArgs e)
        {
            foreach (char c in txt_Email.Text)
            {
                if (!Char.IsLetterOrDigit(c) && c != '@' && c != '.' && c != '_')
                {
                    MessageBox.Show("Email không được chứa ký tự đặc biệt.", "Lỗi Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_Email.Text = txt_Email.Text.Remove(txt_Email.Text.Length - 1);
                    return;
                }
            }
        }

        private void txt_Email_Leave(object sender, EventArgs e)
        {
            if (!txt_Email.Text.Contains("@") || !txt_Email.Text.Contains("."))
            {
                MessageBox.Show("Email phải có dấu '@' và '.'", "Lỗi Email", MessageBoxButtons.OK, MessageBoxIcon.Error);               
            }
            foreach (char c in txt_Email.Text)
            {
                if (!Char.IsLetterOrDigit(c) && c != '@' && c != '.' && c != '_')
                {
                    MessageBox.Show("Email không được chứa ký tự đặc biệt.", "Lỗi Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    break;
                }
            }
        }
        private bool IsVietnameseCharacter(char c)
        {
            // Kiểm tra nếu ký tự có dấu thuộc nhóm ký tự tiếng Việt
            string vietnameseCharacters = "áàạảãâấầậẩẫăắằặẳẵéèẹẻẽêếềệểễíìịỉĩóòọỏõôốồộổỗơớờợởỡúùụủũôốồộổỗơớờợởỡíìịỉĩ";
            return vietnameseCharacters.Contains(c);
        }
        private void txt_Email_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (IsVietnameseCharacter(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Vui lòng không nhập ký tự có dấu trong email.", "Lỗi Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void txt_TenNV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if(!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; // Ngăn không cho nhập ký tự không phải chữ cái
            }
        }

        private void txt_DiaChi_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsLetterOrDigit(e.KeyChar) &&
                !char.IsWhiteSpace(e.KeyChar) &&
                e.KeyChar != ',' && e.KeyChar != '.' && e.KeyChar != '-')
            {
                e.Handled = true;
            }
        }
    }
}
