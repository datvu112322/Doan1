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
    public partial class GUI_QLNhaCungCap : Form
    {
        BUS_Supplier busNCC = new BUS_Supplier();
        public GUI_QLNhaCungCap()
        {
            InitializeComponent();
        }

        private void GUI_QLNhaCungCap_Load(object sender, EventArgs e)
        {
            dgv_NCC.AutoGenerateColumns = false;
            dgv_NCC.DataSource = busNCC.GetAll();

            dgv_NCC.Columns[0].DataPropertyName = "MaNhaCungCap";
            dgv_NCC.Columns[1].DataPropertyName = "TenNhaCungCap";
            dgv_NCC.Columns[2].DataPropertyName = "DiaChi";
            dgv_NCC.Columns[3].DataPropertyName = "SoDienThoai";
            dgv_NCC.Columns[4].DataPropertyName = "Email";

            dgv_NCC.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
        private bool IsVietnameseCharacter(char c)
        {
            // Kiểm tra nếu ký tự có dấu thuộc nhóm ký tự tiếng Việt
            string vietnameseCharacters = "áàạảãâấầậẩẫăắằặẳẵéèẹẻẽêếềệểễíìịỉĩóòọỏõôốồộổỗơớờợởỡúùụủũôốồộổỗơớờợởỡíìịỉĩ";
            return vietnameseCharacters.Contains(c);
        }
        private void Reset()
        {
            txt_TenNCC.Clear();
            txt_DiaChi.Clear();
            txt_SDT.Clear();
            txt_Email.Clear();
            txt_TimKiem.Clear();
        }
        private void btn_Reset_Click(object sender, EventArgs e)
        {
            Reset();
            dgv_NCC.DataSource = busNCC.GetAll();
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenNCC.Text) || string.IsNullOrEmpty(txt_SDT.Text) ||
                string.IsNullOrEmpty(txt_DiaChi.Text) || string.IsNullOrEmpty(txt_Email.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            // Kiểm tra tên nhà cc đã tồn tại chưa
            var existing = busNCC.GetAll().FirstOrDefault(NhaCungCap => NhaCungCap.TenNhaCungCap.Trim().ToLower() == txt_TenNCC.Text.Trim().ToLower());
            if (existing != null)
            {
                DialogResult result = MessageBox.Show(
                    "Tên nhà cung cấp đã tồn tại.\nBạn có muốn kiểm tra các thông tin còn lại không?",
                    "Trùng tên",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    // So sánh thông tin các trường
                    string thongTinKhac = "";
                    if (existing.SoDienThoai != txt_SDT.Text)
                        thongTinKhac += $"- Số điện thoại khác: {existing.SoDienThoai} vs {txt_SDT.Text}\n";

                    if (existing.Email != txt_Email.Text)
                        thongTinKhac += $"- Email khác: {existing.Email} vs {txt_Email.Text}\n";

                    if (existing.DiaChi != txt_DiaChi.Text)
                        thongTinKhac += $"- Địa chỉ khác: {existing.DiaChi} vs {txt_DiaChi.Text}\n";

                    if (string.IsNullOrEmpty(thongTinKhac))
                    {
                        MessageBox.Show("Thông tin trùng khớp hoàn toàn với nhà cung cấp đã có!", "Kiểm tra hoàn tất");
                        return;
                    }
                    else
                        MessageBox.Show("Có sự khác biệt:\n" + thongTinKhac, "So sánh thông tin");
                }
            }

            // Nếu không trùng tên hoặc người dùng muốn tiếp tục thêm
            NhaCungCap ncc = new NhaCungCap
            {
                TenNhaCungCap = txt_TenNCC.Text.Trim(),
                SoDienThoai = txt_SDT.Text,
                Email = txt_Email.Text,
                DiaChi = txt_DiaChi.Text
            };

            if (busNCC.Add(ncc))
            {
                MessageBox.Show("Thêm nhà cung cấp thành công!");
                dgv_NCC.DataSource = busNCC.GetAll();
            }
            else
            {
                MessageBox.Show("Thêm nhà cung cấp thất bại!");
            }

            Reset();
        }

        private string selectedMaNCC;
        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenNCC.Text) || 
                string.IsNullOrEmpty(selectedMaNCC))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }
            NhaCungCap ncc = new NhaCungCap
            {
                MaNhaCungCap = selectedMaNCC,
                TenNhaCungCap = txt_TenNCC.Text.Trim(),
                SoDienThoai = txt_SDT.Text,
                Email = txt_Email.Text,
                DiaChi = txt_DiaChi.Text
            };

            if (busNCC.Update(ncc))
            {
                MessageBox.Show("Cập nhật nhà cung cấp thành công!");
                dgv_NCC.DataSource = busNCC.GetAll();
            }
            else
            {
                MessageBox.Show("Cập nhật nhà cung cấp thất bại!");
            }
            Reset();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenNCC.Text) || string.IsNullOrEmpty(selectedMaNCC))
            {
                MessageBox.Show("Vui lòng chọn nhà cung cấp để xóa.");
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa nhà cung cấp này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (busNCC.Delete(selectedMaNCC))
                {
                    MessageBox.Show("Xóa nhà cung cấp thành công!");
                    dgv_NCC.DataSource = busNCC.GetAll();
                }
                else
                {
                    MessageBox.Show("Xóa nhà cung cấp thất bại!");
                }
            }
            Reset();
        }

        private void dgv_NCC_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_NCC.Rows[e.RowIndex];
                selectedMaNCC = row.Cells[0].Value.ToString();
                txt_TenNCC.Text = row.Cells[1].Value.ToString();
                txt_DiaChi.Text = row.Cells[2].Value.ToString();
                txt_SDT.Text = row.Cells[3].Value.ToString();
                txt_Email.Text = row.Cells[4].Value.ToString();
            }
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_TimKiem.Text;

            List<NhaCungCap> result = busNCC.Search(keyword);

            dgv_NCC.DataSource = result;
        }

        private void txt_SDT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) || txt_SDT.Text.Length >= 10)
            {
                e.Handled = true; // Ngăn không cho nhập ký tự không phải số
            }
        }

        private void txt_SDT_Leave(object sender, EventArgs e)
        {
            if (txt_SDT.Text.Length < 10)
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

        private void txt_Email_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (IsVietnameseCharacter(e.KeyChar))
            {
                e.Handled = true;
                MessageBox.Show("Vui lòng không nhập ký tự có dấu trong email.", "Lỗi Email", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void txt_TenNCC_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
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
