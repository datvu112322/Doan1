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
using BUS;
using DTO;

namespace DOAN1
{
    public partial class GUI_KhuyenMai : Form
    {
        BUS_Promotion busKM = new BUS_Promotion();
        public GUI_KhuyenMai()
        {
            InitializeComponent();
        }

        private string _selectedMaKM;
        private void GUI_KhuyenMai_Load(object sender, EventArgs e)
        {
            dgv_KM.AutoGenerateColumns = false;
            dgv_KM.DataSource = busKM.GetAll();
            dgv_KM.Columns[0].DataPropertyName = "MaKhuyenMai";
            dgv_KM.Columns[1].DataPropertyName = "MoTa";
            dgv_KM.Columns[2].DataPropertyName = "PhanTramKhuyenMai";
            dgv_KM.Columns[3].DataPropertyName = "NgayBatDau";
            dgv_KM.Columns[3].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgv_KM.Columns[4].DataPropertyName = "NgayKetThuc";
            dgv_KM.Columns[4].DefaultCellStyle.Format = "dd/MM/yyyy";

            dgv_KM.CellFormatting += dgv_KM_CellFormatting;
            dgv_KM.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void Reset()
        {
            txt_MoTaKM.Clear();
            txt_KM.Clear();
            DateTimeStart.Value = DateTime.Now;
            DateTimeEnd.Value = DateTime.Now;
            txt_TimKiem.Clear();
        }
        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_MoTaKM.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            if (DateTimeStart.Value > DateTimeEnd.Value)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                return;
            }

            // Xử lý phần trăm khuyến mãi (loại bỏ % và chuyển về số thập phân)
            string inputKM = txt_KM.Text.Replace("%", "").Trim();
            if (string.IsNullOrEmpty(inputKM) || !double.TryParse(inputKM, out double phanTramKM))
            {
                MessageBox.Show("Vui lòng nhập phần trăm khuyến mãi hợp lệ.");
                return;
            }

            // Tạo đối tượng KhuyenMai để lưu
            KhuyenMai km = new KhuyenMai
            {
                MoTa = txt_MoTaKM.Text.Trim(),
                PhanTramKhuyenMai = phanTramKM / 100,
                NgayBatDau = DateTimeStart.Value.Date,
                NgayKetThuc = DateTimeEnd.Value.Date,
                NgayTao = DateTime.Now
            };

            // Thêm vào CSDL
            if (busKM.Add(km))
            {
                MessageBox.Show("Thêm khuyến mãi thành công!");
                dgv_KM.DataSource = busKM.GetAll();
            }
            else
            {
                MessageBox.Show("Thêm khuyến mãi thất bại!");
            }

            Reset();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_MoTaKM.Text) || string.IsNullOrEmpty(_selectedMaKM))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            if (DateTimeStart.Value > DateTimeEnd.Value)
            {
                MessageBox.Show("Ngày bắt đầu không được lớn hơn ngày kết thúc.");
                return;
            }

            string rawKM = txt_KM.Text.Replace("%", "").Trim();
            if (string.IsNullOrEmpty(rawKM) || !double.TryParse(rawKM, out double phanTramKM))
            {
                MessageBox.Show("Vui lòng nhập phần trăm khuyến mãi hợp lệ.");
                return;
            }

            KhuyenMai km = new KhuyenMai
            {
                MaKhuyenMai = _selectedMaKM,
                MoTa = txt_MoTaKM.Text.Trim(),
                PhanTramKhuyenMai = phanTramKM / 100.0,
                NgayBatDau = DateTimeStart.Value,
                NgayKetThuc = DateTimeEnd.Value
            };

            if (busKM.Update(km))
            {
                MessageBox.Show("Cập nhật khuyến mãi thành công!");
                dgv_KM.DataSource = busKM.GetAll();
                _selectedMaKM = null;
            }
            else
            {
                MessageBox.Show("Cập nhật khuyến mãi thất bại!");
            }
            Reset();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_MoTaKM.Text) || string.IsNullOrEmpty(_selectedMaKM))
            {
                MessageBox.Show("Vui lòng chọn khuyến mãi để xóa.");
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa khuyến mãi này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (busKM.Delete(_selectedMaKM))
                {
                    MessageBox.Show("Xóa khuyến mãi thành công!");
                    dgv_KM.DataSource = busKM.GetAll();
                    _selectedMaKM = null;
                }
                else
                {
                    MessageBox.Show("Xóa khuyến mãi thất bại!");
                }
                Reset();
            }
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            Reset();
            dgv_KM.DataSource = busKM.GetAll();
        }

        private void txt_KM_TextChanged(object sender, EventArgs e)
        {
            // Gỡ bỏ sự kiện tạm thời để tránh gọi đệ quy khi thay đổi nội dung trong code
            txt_KM.TextChanged -= txt_KM_TextChanged;

            // Lấy nội dung không có ký hiệu %, loại bỏ khoảng trắng
            string raw = txt_KM.Text.Replace("%", "").Trim();
            int cursorPos = txt_KM.SelectionStart;

            if (int.TryParse(raw, out int value))
            {
                if (value > 100)
                {
                    value = 100;
                }

                txt_KM.Text = value.ToString() + "%";
                txt_KM.SelectionStart = txt_KM.Text.Length - 1;
            }
            else if (string.IsNullOrEmpty(raw))
            {
                txt_KM.Text = "";
            }
            else
            {
                txt_KM.Text = "";
            }

            txt_KM.TextChanged += txt_KM_TextChanged;
        }

        private void dgv_KM_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if(e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_KM.Rows[e.RowIndex];
                _selectedMaKM = row.Cells[0].Value.ToString();
                txt_MoTaKM.Text = row.Cells[1].Value.ToString();
                if (row.Cells[2].Value != null && double.TryParse(row.Cells[2].Value.ToString(), out double pt))
                {
                    txt_KM.Text = (pt * 100).ToString("0.##");
                }
                // Ngày bắt đầu
                if (row.Cells[3].Value != null && DateTime.TryParse(row.Cells[3].Value.ToString(), out DateTime ngayBatDau))
                {
                    DateTimeStart.Value = ngayBatDau;
                }

                // Ngày kết thúc
                if (row.Cells[4].Value != null && DateTime.TryParse(row.Cells[4].Value.ToString(), out DateTime ngayKetThuc))
                {
                    DateTimeEnd.Value = ngayKetThuc;
                }
            }
        }

        private void dgv_KM_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 2 && e.Value != null)
            {
                double value;
                if (double.TryParse(e.Value.ToString(), out value))
                {
                    // Hiển thị dạng %
                    e.Value = (value * 100).ToString("0.##") + "%";
                    e.FormattingApplied = true;
                }
            }
        }

        private void txt_KM_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;

            if (!char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
                return;
            }

            string currentText = txt_KM.Text.Replace("%", "");
            string newText = currentText.Insert(txt_KM.SelectionStart, e.KeyChar.ToString());

            if (int.TryParse(newText, out int value))
            {
                if (value > 100)
                {
                    e.Handled = true;
                }
            }
            else
            {
                e.Handled = true;
            }
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string input = txt_TimKiem.Text.Replace("%", "").Trim();

            if (double.TryParse(input, out double value))
            {
                double phanTram = value / 100;
                dgv_KM.DataSource = busKM.Search(phanTram);
            }
            else if (string.IsNullOrEmpty(input))
            {
                dgv_KM.DataSource = busKM.GetAll();
            }
        }
    }
}
