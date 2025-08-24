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
    public partial class GUI_QLDichVu : Form
    {
        BUS_Service busSV = new BUS_Service();
        BUS_ServiceType busType = new BUS_ServiceType();
        public GUI_QLDichVu()
        {
            InitializeComponent();
        }

        private string _selectedMaDV;
        private void Reset()
        {
            txt_TenDV.Clear();
            txt_MoTa.Clear();
            txt_GiaTien.Clear();
            cbb_LoaiDV.SelectedIndex = -1;
            txt_TimKiem.Clear();
        }
        private void GUI_QLDichVu_Load(object sender, EventArgs e)
        {
            dgv_NoiDung.AutoGenerateColumns = false;
            dgv_NoiDung.DataSource = busSV.GetServiceWithType_FromProc();
            dgv_NoiDung.Columns[0].DataPropertyName = "MaDichVu";
            dgv_NoiDung.Columns[1].DataPropertyName = "TenLoai";
            dgv_NoiDung.Columns[2].DataPropertyName = "TenDichVu";
            dgv_NoiDung.Columns[3].DataPropertyName = "MoTa";
            dgv_NoiDung.Columns[4].DataPropertyName = "GiaTien";
            dgv_NoiDung.CellFormatting += dgv_NoiDung_CellFormatting;
            dgv_NoiDung.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            List<LoaiDichVu> listType = busType.GetAll();
            cbb_LoaiDV.DataSource = listType;
            cbb_LoaiDV.DisplayMember = "TenLoai";
            cbb_LoaiDV.ValueMember = "MaLoaiDichVu";
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_TimKiem.Text;
            List<DTO_Service> result = busSV.Search(keyword);
            if (result != null && result.Count > 0)
            {
                dgv_NoiDung.DataSource = result;
            }
            else
            {
                dgv_NoiDung.DataSource = busSV.GetServiceWithType_FromProc();
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenDV.Text) || string.IsNullOrEmpty(txt_GiaTien.Text)
               || string.IsNullOrEmpty(txt_MoTa.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin dịch vụ.");
                return;
            }

            if (string.IsNullOrEmpty(txt_GiaTien.Text) || !double.TryParse(txt_GiaTien.Text, out double donGia))
            {
                MessageBox.Show("Vui lòng nhập đơn giá hợp lệ.");
                return;
            }

            // Kiểm tra tên DV đã tồn tại chưa
            var spList = busSV.GetAll();
            bool isTrungTen = spList.Any(sv => sv.TenDichVu == txt_TenDV.Text);
            if (isTrungTen)
            {
                MessageBox.Show("Dịch vụ đã tồn tại.");
                return;
            }

            // Tạo đối tượng DV mới
            DichVu dv = new DichVu
            {
                MaDichVu = _selectedMaDV,
                TenDichVu = txt_TenDV.Text,
                MaLoaiDichVu = cbb_LoaiDV.SelectedValue.ToString(),
                GiaTien = double.Parse(txt_GiaTien.Text),
                MoTa = txt_MoTa.Text
            };

            if (busSV.Add(dv))
            {
                MessageBox.Show("Thêm dịch vụ thành công!");
                dgv_NoiDung.DataSource = busSV.GetServiceWithType_FromProc();
            }
            else
            {
                MessageBox.Show("Thêm dịch vụ thất bại!");
            }
            Reset();
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenDV.Text) || string.IsNullOrEmpty(_selectedMaDV))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            if (busSV.IsTrungTen(txt_TenDV.Text, _selectedMaDV))
            {
                MessageBox.Show("Dịch vụ đã tồn tại.");
                return;
            }

            if (busSV.IsTrungGia(double.Parse(txt_GiaTien.Text), _selectedMaDV))
            {
                MessageBox.Show("Giá dịch vụ đã tồn tại.");
                return;
            }

            DichVu dv = new DichVu
            {
                MaDichVu = _selectedMaDV,
                TenDichVu = txt_TenDV.Text,
                MaLoaiDichVu = cbb_LoaiDV.SelectedValue.ToString(),
                GiaTien = double.Parse(txt_GiaTien.Text),
                MoTa = txt_MoTa.Text
            };

            if (busSV.Update(dv))
            {
                MessageBox.Show("Cập nhật dịch vụ thành công!");
                dgv_NoiDung.DataSource = busSV.GetServiceWithType_FromProc();
                _selectedMaDV = null;
            }
            else
            {
                MessageBox.Show("Cập nhật dịch vụ thất bại!");
            }

            Reset();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_TenDV.Text) || string.IsNullOrEmpty(_selectedMaDV))
            {
                MessageBox.Show("Vui lòng chọn dịch vụ để xóa.");
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa dịch vụ này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (busSV.Delete(_selectedMaDV))
                {
                    MessageBox.Show("Xóa dịch vụ thành công!");
                    dgv_NoiDung.DataSource = busSV.GetServiceWithType_FromProc();
                    _selectedMaDV = null;
                }
                else
                {
                    MessageBox.Show("Xóa dịch vụ thất bại!");
                }
                Reset();
            }
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            Reset();
            dgv_NoiDung.DataSource = busSV.GetServiceWithType_FromProc();
        }

        private void txt_GiaTien_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) || txt_GiaTien.Text.Length >= 10)
            {
                e.Handled = true; // Ngăn không cho nhập ký tự không phải số
            }
        }

        private void txt_TenDV_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; // Ngăn không cho nhập ký tự không phải chữ cái
            }
        }

        private void txt_MoTa_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsLetter(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true; // Ngăn không cho nhập ký tự không phải chữ cái
            }
        }

        private void dgv_NoiDung_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_NoiDung.Rows[e.RowIndex];

                _selectedMaDV = row.Cells[0].Value.ToString();
                string tenLoai = row.Cells[1].Value.ToString();
                LoaiDichVu loai = ((List<LoaiDichVu>)cbb_LoaiDV.DataSource).FirstOrDefault(l => l.TenLoai == tenLoai);
                if (loai != null)
                {
                    cbb_LoaiDV.SelectedValue = loai.MaLoaiDichVu;
                }
                txt_TenDV.Text = row.Cells[2].Value.ToString();
                txt_MoTa.Text = row.Cells[3].Value.ToString();
                txt_GiaTien.Text = row.Cells[4].Value.ToString();
            }
        }

        private void dgv_NoiDung_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }

        private void txt_GiaTien_TextChanged(object sender, EventArgs e)
        {
            int cursorPosition = txt_GiaTien.SelectionStart;

            // Loại bỏ tất cả ký tự không phải số và dấu phẩy
            string input = txt_GiaTien.Text.Replace(",", "");

            // Kiểm tra nếu giá trị nhập vào là một số
            if (long.TryParse(input, out long value))
            {
                // Định dạng lại giá trị theo nhóm nghìn
                txt_GiaTien.Text = string.Format("{0:N0}", value);

                // Đặt lại con trỏ vào vị trí trước khi thay đổi
                txt_GiaTien.SelectionStart = cursorPosition + 1;
            }
            else
            {
                // Nếu không phải là số, giữ lại giá trị cũ
                txt_GiaTien.Text = "";
            }
        }
    }
}
