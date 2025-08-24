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
    public partial class GUI_KhachHang : Form
    {
        BUS_Owner busON = new BUS_Owner();
        public GUI_KhachHang()
        {
            InitializeComponent();
        }

        private string _selectedMaCN;
        private void dgv_NoiDung_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_NoiDung.Rows[e.RowIndex];
                _selectedMaCN = row.Cells[0].Value.ToString();
                txt_Ten.Text = row.Cells[1].Value.ToString();
                txt_SDT.Text = row.Cells[2].Value.ToString();
                txt_Email.Text = row.Cells[3].Value.ToString();
                cbb_LoaiKH.SelectedItem = row.Cells[4].Value.ToString();
            }
        }

        private void Reset()
        {
            txt_Ten.Clear();
            txt_SDT.Clear();
            txt_Email.Clear();
            cbb_LoaiKH.SelectedIndex = 0;
            _selectedMaCN = null;
            txt_TimKiem.Clear();
        }
        private void GUI_KhachHang_Load(object sender, EventArgs e)
        {
            cbb_LoaiKH.Items.Add("Khách hàng thân thiết");
            cbb_LoaiKH.Items.Add("Khách thường");
            cbb_LoaiKH.Items.Add("Khách hàng VIP");
            cbb_LoaiKH.SelectedIndex = 0;

            dgv_NoiDung.AutoGenerateColumns = false;
            dgv_NoiDung.DataSource = busON.GetAll();
            dgv_NoiDung.Columns[0].DataPropertyName = "MaChuNuoi";
            dgv_NoiDung.Columns[1].DataPropertyName = "HoTen";
            dgv_NoiDung.Columns[2].DataPropertyName = "SoDienThoai";
            dgv_NoiDung.Columns[3].DataPropertyName = "Email";
            dgv_NoiDung.Columns[4].DataPropertyName = "LoaiKhachHang";
            dgv_NoiDung.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_Ten.Text) || string.IsNullOrEmpty(txt_SDT.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            // Kiểm tra tên khách hàng đã tồn tại chưa
            var existing = busON.GetAll().FirstOrDefault(chunuoi => chunuoi.HoTen.Trim().ToLower() == txt_Ten.Text.Trim().ToLower());
            if (existing != null)
            {
                DialogResult result = MessageBox.Show(
                    "Tên khách hàng đã tồn tại.\nBạn có muốn kiểm tra các thông tin còn lại không?",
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
                    
                    if(existing.LoaiKhachHang != cbb_LoaiKH.SelectedItem.ToString())
                        thongTinKhac += $"- Loại khách hàng khác: {existing.LoaiKhachHang} vs {cbb_LoaiKH.SelectedItem.ToString()}\n";

                    if (string.IsNullOrEmpty(thongTinKhac))
                    {
                        MessageBox.Show("Thông tin trùng khớp hoàn toàn với khách hàng đã có!", "Kiểm tra hoàn tất");
                        return;
                    }
                    else
                        MessageBox.Show("Có sự khác biệt:\n" + thongTinKhac, "So sánh thông tin");
                }
            }

            // Nếu không trùng tên hoặc người dùng muốn tiếp tục thêm
            ChuNuoi CN = new ChuNuoi
            {
                HoTen = txt_Ten.Text.Trim(),
                SoDienThoai = txt_SDT.Text.Trim(),
                Email = txt_Email.Text.Trim(),
                LoaiKhachHang = cbb_LoaiKH.Text
            };

            if (busON.Add(CN))
            {
                MessageBox.Show("Thêm khách hàng thành công!");
                dgv_NoiDung.DataSource = busON.GetAll();
            }
            else
            {
                MessageBox.Show("Thêm khách hàng thất bại!");
            }

            Reset();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_Ten.Text) || string.IsNullOrEmpty(_selectedMaCN))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }
            ChuNuoi CN = new ChuNuoi
            {
                MaChuNuoi = _selectedMaCN,
                HoTen = txt_Ten.Text.Trim(),
                SoDienThoai = txt_SDT.Text.Trim(),
                Email = txt_Email.Text.Trim(),
                LoaiKhachHang = cbb_LoaiKH.Text
            };

            if (busON.Update(CN))
            {
                MessageBox.Show("Cập nhật khách hàng thành công!");
                dgv_NoiDung.DataSource = busON.GetAll();
            }
            else
            {
                MessageBox.Show("Cập nhật khách hàng thất bại!");
            }
            Reset();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrEmpty(txt_Ten.Text) || string.IsNullOrEmpty(_selectedMaCN))
            {
                MessageBox.Show("Vui lòng chọn chủ nuôi để xóa.");
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (busON.Delete(_selectedMaCN))
                {
                    MessageBox.Show("Xóa khách hàng thành công!");
                    dgv_NoiDung.DataSource = busON.GetAll();
                }
                else
                {
                    MessageBox.Show("Xóa khách hàng thất bại!");
                }
            }
            Reset();
        }

        private void btn_Load_Click(object sender, EventArgs e)
        {
            Reset();
            dgv_NoiDung.DataSource = busON.GetAll();
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_TimKiem.Text.Trim();
            List<ChuNuoi> result = busON.SearchByName(keyword);
            dgv_NoiDung.DataSource = result;            
        }

        private bool IsVietnameseCharacter(char c)
        {
            // Kiểm tra nếu ký tự có dấu thuộc nhóm ký tự tiếng Việt
            string vietnameseCharacters = "áàạảãâấầậẩẫăắằặẳẵéèẹẻẽêếềệểễíìịỉĩóòọỏõôốồộổỗơớờợởỡúùụủũôốồộổỗơớờợởỡíìịỉĩ";
            return vietnameseCharacters.Contains(c);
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

        private void txt_Ten_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; // Ngăn không cho nhập ký tự không phải chữ cái
            }
        }
    }
}
