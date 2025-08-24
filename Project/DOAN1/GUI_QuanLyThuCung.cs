using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOAN1
{
    public partial class GUI_QuanLyThuCung : Form
    {
        BUS_Pet bUSpet = new BUS_Pet();
        BUS_Owner bUSowner = new BUS_Owner();
        BUS_TypeOfPet bUSTP = new BUS_TypeOfPet();
        public GUI_QuanLyThuCung()
        {
            InitializeComponent();
        }
        private void Reset()
        {
            txt_Ten.Clear();
            txt_Giong.Clear();
            txt_MauSac.Clear();
            txt_CanNang.Clear();
            cbb_GioiTinh.SelectedIndex = -1;
            cbb_TenChuNuoi.SelectedIndex = -1;
            cbb_Loai.SelectedIndex = 0;
            DTPK.Value = DateTime.Now;
            txt_TimKiem.Clear();
            PictureBox.Image = null;
        }
        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void GUI_QuanLyThuCung_Load(object sender, EventArgs e)
        {
            DTPK.MaxDate = DateTime.Today.AddMonths(-2);
            cbb_GioiTinh.Items.Add("Đực");
            cbb_GioiTinh.Items.Add("Cái");
            cbb_GioiTinh.SelectedIndex = 0;

            dgv_NoiDung.AutoGenerateColumns = false;
            dgv_NoiDung.DataSource = bUSpet.getTenLoai();
            dgv_NoiDung.Columns[0].DataPropertyName = "MaThuCung";
            dgv_NoiDung.Columns[1].DataPropertyName = "TenLoai";
            dgv_NoiDung.Columns[2].DataPropertyName = "TenThuCung";
            dgv_NoiDung.Columns[3].DataPropertyName = "AnhDaiDien";
            dgv_NoiDung.Columns[4].DataPropertyName = "Giong";      
            dgv_NoiDung.Columns[5].DataPropertyName = "NgaySinh";
            dgv_NoiDung.Columns[5].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgv_NoiDung.Columns[6].DataPropertyName = "GioiTinh";
            dgv_NoiDung.Columns[7].DataPropertyName = "MauSac";        
            dgv_NoiDung.Columns[8].DataPropertyName = "CanNang";         
            dgv_NoiDung.Columns[9].DataPropertyName = "MaChuNuoi";
            dgv_NoiDung.Columns[10].DataPropertyName = "HoTen";

            dgv_NoiDung.CellFormatting += dgv_NoiDung_CellFormatting;
           
            List<ChuNuoi> list = bUSowner.GetAll();
            cbb_TenChuNuoi.DataSource = list;
            cbb_TenChuNuoi.DisplayMember = "HoTen";
            cbb_TenChuNuoi.ValueMember = "MaChuNuoi";
            
            List<LoaiThuCung> loaiThuCungs = bUSTP.GetAll();
            cbb_Loai.DataSource = loaiThuCungs;
            cbb_Loai.DisplayMember = "TenLoai";
            cbb_Loai.ValueMember = "MaLoaiThuCung";
        }

        private string _selectedMaTC;
        public string selectedImagePath = ""; // lưu đường dẫn ảnh đã chọn
        
        public string LuuAnhVaLayDuongDan(string imagePath)
        {
            if (string.IsNullOrEmpty(imagePath) || !File.Exists(imagePath))
                return null;

            string imagesFolder = Path.Combine(Application.StartupPath, @"Ảnh\ThúCưng");
            string fileName = Path.GetFileName(imagePath);
            string destPath = Path.Combine(imagesFolder, fileName);

            if (!Directory.Exists(imagesFolder))
            {
                Directory.CreateDirectory(imagesFolder);
            }

            try
            {
                if (File.Exists(destPath))
                {
                    File.Delete(destPath);
                }

                File.Copy(imagePath, destPath, true);
                return @"Ảnh\ThúCưng\" + fileName;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu ảnh: " + ex.Message);
                return null;
            }
        }

        private void btn_Them_Click(object sender, EventArgs e)
        {
            // Kiểm tra đầu vào
            if (string.IsNullOrEmpty(txt_Ten.Text) || string.IsNullOrEmpty(cbb_Loai.Text)
                || string.IsNullOrEmpty(txt_Giong.Text) || string.IsNullOrEmpty(cbb_GioiTinh.Text)               
                || PictureBox.Image == null || cbb_TenChuNuoi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin thú cưng và chọn ảnh.");
                return;
            }

            string relativeImagePath = LuuAnhVaLayDuongDan(selectedImagePath);
            if (relativeImagePath == null)
                return;

            var spList = bUSpet.GetAll();
            bool isTrung = spList.Any(p =>
                p.TenThuCung == txt_Ten.Text &&
                p.MaLoaiThuCung == cbb_Loai.SelectedValue.ToString() &&
                p.NgaySinh.Value.Date == DTPK.Value.Date &&
                p.GioiTinh == cbb_GioiTinh.Text &&
                p.MaChuNuoi == cbb_TenChuNuoi.SelectedValue.ToString()
            );

            if (isTrung)
            {
                MessageBox.Show("Thú cưng đã có trong hệ thống.");
                return;
            }

            // Tạo đối tượng thú cưng
            ThuCung pet = new ThuCung
            {                
                TenThuCung = txt_Ten.Text,
                MaLoaiThuCung = cbb_Loai.SelectedValue.ToString(),
                Giong = txt_Giong.Text,
                NgaySinh = DTPK.Value,
                GioiTinh = cbb_GioiTinh.Text,
                MauSac = txt_MauSac.Text,
                CanNang = txt_CanNang.Text,
                AnhDaiDien = relativeImagePath,
                MaChuNuoi = cbb_TenChuNuoi.SelectedValue.ToString()
            };

            if (bUSpet.Add(pet))
            {
                MessageBox.Show("Thêm thú cưng thành công!");
                dgv_NoiDung.DataSource = bUSpet.getTenLoai();
            }
            else
            {
                MessageBox.Show("Thêm thất bại!");
            }Reset();
        }

        private void btn_back_Click(object sender, EventArgs e)
        {

        }

        private void dgv_NoiDung_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) // Đảm bảo không phải header
            {
                DataGridViewRow row = dgv_NoiDung.Rows[e.RowIndex];

                // Đổ dữ liệu từ dòng được chọn lên các control
                _selectedMaTC = row.Cells[0].Value.ToString();
                txt_Ten.Text = row.Cells[2].Value?.ToString();
                txt_Giong.Text = row.Cells[4].Value.ToString();
                if (row.Cells[5].Value != null)
                {
                    DateTime ngaysinh;
                    if (DateTime.TryParse(row.Cells[5].Value.ToString(), out ngaysinh))
                    {
                        DTPK.Value = ngaysinh;
                    }
                }
                cbb_GioiTinh.Text = row.Cells[6].Value.ToString();
                txt_MauSac.Text = row.Cells[7].Value.ToString();
                txt_CanNang.Text = row.Cells[8].Value.ToString();

                // Lấy mã để set lại combobox loại thú cưng
                string tenLoai = row.Cells[1].Value.ToString();
                LoaiThuCung loai = ((List<LoaiThuCung>)cbb_Loai.DataSource).FirstOrDefault(l => l.TenLoai == tenLoai);
                if (loai != null)
                {
                    cbb_Loai.SelectedValue = loai.MaLoaiThuCung;
                }
                // Lấy mã để set lại combobox tên chủ nuôi
                string tenCN = row.Cells[10].Value.ToString();
                ChuNuoi cn = ((List<ChuNuoi>)cbb_TenChuNuoi.DataSource).FirstOrDefault(chu => chu.HoTen == tenCN);
                if (cn != null)
                {
                    cbb_TenChuNuoi.SelectedValue = cn.MaChuNuoi;
                }

                // Hiển thị ảnh
                string imagePath = row.Cells[3].Value.ToString();
                if (!string.IsNullOrEmpty(imagePath))
                {
                    string fullPath = Path.Combine(Application.StartupPath, imagePath);
                    if (File.Exists(fullPath))
                    {
                        // Giải phóng ảnh cũ trước khi gán ảnh mới
                        if (PictureBox.Image != null)
                        {
                            PictureBox.Image.Dispose();
                            PictureBox.Image = null;
                        }

                        using (var tempImage = Image.FromFile(fullPath))
                        {
                            PictureBox.Image = new Bitmap(tempImage);
                        }

                        // Không gán selectedImagePath ở đây!
                        selectedImagePath = null;
                    }
                    else
                    {
                        PictureBox.Image = null;
                        selectedImagePath = null;
                    }
                }
                else
                {
                    PictureBox.Image = null;
                    selectedImagePath = null;
                }
            }
        }

        private OpenFileDialog openFileDialog1 = new OpenFileDialog();

        private void btn_ThemAnh_Click(object sender, EventArgs e)
        {
            openFileDialog1.InitialDirectory = @"C:\Users\Admin\source\repos\DOAN1\Ảnh";

            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                selectedImagePath = openFileDialog1.FileName; // Lưu đường dẫn ảnh gốc
                PictureBox.Image = Image.FromFile(selectedImagePath); // Hiển thị ảnh lên PictureBox
            }
        }

        private void dgv_NoiDung_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgv_NoiDung.Columns[e.ColumnIndex] is DataGridViewImageColumn)
            {
                string relativeImagePath = dgv_NoiDung.Rows[e.RowIndex].Cells[e.ColumnIndex].Value?.ToString();

                if (!string.IsNullOrEmpty(relativeImagePath))
                {
                    string fullPath = Path.Combine(Application.StartupPath, relativeImagePath); // Không cần thêm "\" trước

                    if (File.Exists(fullPath))
                    {
                        try
                        {
                            using (var tempImage = Image.FromFile(fullPath)) // Tránh khóa file
                            {
                                e.Value = new Bitmap(tempImage);
                            }
                            e.FormattingApplied = true;
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi tải ảnh: " + ex.Message);
                            e.Value = null;
                            e.FormattingApplied = true;
                        }
                    }
                    else
                    {
                        e.Value = new Bitmap(1, 1); // ảnh trống
                        e.FormattingApplied = true;
                    }
                }
            }
        }

        private void btn_Sua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_Ten.Text) || string.IsNullOrEmpty(_selectedMaTC) || cbb_TenChuNuoi.SelectedValue == null)
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.");
                return;
            }

            string relativeImagePath = LuuAnhVaLayDuongDan(selectedImagePath);

            // Nếu người dùng có chọn lại ảnh thì mới lưu ảnh mới
            if (!string.IsNullOrEmpty(selectedImagePath))
            {
                relativeImagePath = LuuAnhVaLayDuongDan(selectedImagePath);
            }
            else if (PictureBox.Image != null)
            {
                // Nếu không chọn ảnh mới, giữ nguyên ảnh cũ
                relativeImagePath = dgv_NoiDung.CurrentRow.Cells[3].Value.ToString();
            }

            // Tạo đối tượng thú cưng với thông tin cập nhật
            ThuCung pet = new ThuCung
            {
                MaThuCung = _selectedMaTC,
                TenThuCung = txt_Ten.Text.Trim(),
                MaLoaiThuCung = cbb_Loai.SelectedValue.ToString(),
                Giong = txt_Giong.Text.Trim(),
                NgaySinh = DTPK.Value,
                GioiTinh = cbb_GioiTinh.Text,
                MauSac = txt_MauSac.Text.Trim(),
                CanNang = txt_CanNang.Text.Trim(),
                AnhDaiDien = relativeImagePath,
                MaChuNuoi = cbb_TenChuNuoi.SelectedValue.ToString()
            };

            if (bUSpet.Update(pet))
            {
                MessageBox.Show("Cập nhật thú cưng thành công!");
                dgv_NoiDung.DataSource = bUSpet.getTenLoai();
                _selectedMaTC = null;
            }
            else
            {
                MessageBox.Show("Cập nhật thú cưng thất bại!");
            }

            Reset();
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_Ten.Text) || string.IsNullOrEmpty(_selectedMaTC))
            {
                MessageBox.Show("Vui lòng chọn thú cưng để xóa.");
                return;
            }

            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa thú cưng này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                if (bUSpet.Delete(_selectedMaTC))
                {
                    MessageBox.Show("Xóa thú cưng thành công!");
                    dgv_NoiDung.DataSource = bUSpet.getTenLoai();
                    _selectedMaTC = null;
                }
                else
                {
                    MessageBox.Show("Xóa thú cưng thất bại!");
                }

                Reset();
            }
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            string keyword = txt_TimKiem.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                dgv_NoiDung.DataSource = bUSpet.getTenLoai();
            }
            else
            {
                var searchResults = bUSpet.Search(keyword);
                if (searchResults != null && searchResults.Count > 0)
                {
                    dgv_NoiDung.DataSource = searchResults;
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thú cưng nào với từ khóa này.");
                    dgv_NoiDung.DataSource = null;
                }
            }
        }

        private void DTPK_ValueChanged(object sender, EventArgs e)
        {
            DateTime ngayDuocPhep = DateTime.Today.AddMonths(-2);

            if (DTPK.Value > ngayDuocPhep)
            {
                MessageBox.Show("Thú cưng phải ít nhất 2 tháng tuổi!", "Lỗi ngày sinh", MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Gán lại giá trị về giới hạn tối đa được phép chọn
                DTPK.Value = ngayDuocPhep;
            }
        }
    }
}
