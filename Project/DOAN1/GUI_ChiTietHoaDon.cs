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
using System.IO;
using Xceed.Document.NET;
using Xceed.Words.NET;
using System.Drawing.Imaging;


namespace DOAN1
{
    public partial class GUI_ChiTietHoaDon : Form
    {
        private DTO_InvoiceDetails chiTietHoaDon;
        private bool daIn = false;
        public GUI_ChiTietHoaDon(DTO_InvoiceDetails data)
        {
            InitializeComponent();
            chiTietHoaDon = data;
            this.KeyPreview = true; // Cho phép form nhận sự kiện phím
            this.KeyDown += GUI_ChiTietHoaDon_KeyDown_1;
        }

        private void GUI_ChiTietHoaDon_Load(object sender, EventArgs e)
        {
            daIn = false; // Đặt lại trạng thái đã in
            if (chiTietHoaDon == null)
            {
                MessageBox.Show("Dữ liệu chi tiết hóa đơn không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lbl_MaHD.Text = chiTietHoaDon.MaHoaDon;
            lbl_TenCN.Text = chiTietHoaDon.HoTen;
            lbl_NV.Text = chiTietHoaDon.TenNhanVien;
            lbl_NgayTao.Text = chiTietHoaDon.NgayLap.ToString("dd/MM/yyyy HH:mm:ss");

            dgv_DVD.AutoGenerateColumns = false;
            dgv_DVD.DataSource = chiTietHoaDon.DanhSachDichVu;
            dgv_DVD.Columns[0].DataPropertyName = "MaDichVuDat";
            dgv_DVD.Columns[1].DataPropertyName = "TenDichVu";
            dgv_DVD.Columns[2].DataPropertyName = "NgayDat";
            dgv_DVD.Columns[2].DefaultCellStyle.Format = "dd/MM/yyyy";
            dgv_DVD.Columns[3].DataPropertyName = "GiaTien";
            dgv_DVD.CellFormatting += dgv_DVD_CellFormatting;
            dgv_DVD.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            dgvSanPham.AutoGenerateColumns = false;
            dgvSanPham.DataSource = chiTietHoaDon.DanhSachSanPham;
            dgvSanPham.Columns[0].DataPropertyName = "MaSanPham";
            dgvSanPham.Columns[1].DataPropertyName = "TenSanPham";
            dgvSanPham.Columns[2].DataPropertyName = "SoLuongBan";
            dgvSanPham.Columns[3].DataPropertyName = "DonGia";
            dgvSanPham.CellFormatting += dgvSanPham_CellFormatting;
            dgvSanPham.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);

            lbl_TongTienDVD.Text = chiTietHoaDon.TongTienDV.ToString("N0") + " đ";
            lbl_TongTienSP.Text = chiTietHoaDon.TongTienSP.ToString("N0") + " đ";

            double thanhTien = (chiTietHoaDon.TongTienDV + chiTietHoaDon.TongTienSP) * (1 - chiTietHoaDon.PhanTramGiam);
            lbl_ThanhTien.Text = thanhTien.ToString("N0") + " đ";
        }

        private void GUI_ChiTietHoaDon_KeyDown_1(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && !daIn)
            {
                daIn = true; // Đặt trước để ngăn nhấn liên tục
                e.Handled = true; // Ngăn sự kiện tiếp tục truyền
                e.SuppressKeyPress = true;

                DialogResult result = MessageBox.Show("Bạn có muốn in hóa đơn ra Word không?", "In hóa đơn", MessageBoxButtons.YesNo);
                if (result == DialogResult.Yes)
                {
                    XuatFormRaWord();
                }
            }
            else
                daIn = false; // Cho phép in lại nếu thất bại
        }

        private bool XuatFormRaWord()
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Word Document|*.docx";
                    sfd.FileName = "HoaDon_" + chiTietHoaDon.MaHoaDon + ".docx";

                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        // Bắt buộc render lại layout để lấy được kích thước thật
                        this.Refresh();

                        // Tạo ảnh bitmap đúng kích thước form (kể cả nếu form nhỏ)
                        Rectangle bounds = this.Bounds;
                        using (Bitmap bmp = new Bitmap(bounds.Width, bounds.Height))
                        {
                            this.DrawToBitmap(bmp, new Rectangle(0, 0, bounds.Width, bounds.Height));

                            // Tạo document Word
                            using (var doc = DocX.Create(sfd.FileName))
                            {
                                doc.InsertParagraph("CHI TIẾT HÓA ĐƠN")
                                    .FontSize(16)
                                    .Bold()
                                    .Alignment = Alignment.center;
                                doc.InsertParagraph("\n");

                                using (MemoryStream ms = new MemoryStream())
                                {
                                    bmp.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                                    ms.Seek(0, SeekOrigin.Begin);

                                    var img = doc.AddImage(ms);
                                    var picture = img.CreatePicture();
                                    doc.InsertParagraph().AppendPicture(picture);
                                }

                                doc.Save();
                            }
                        }

                        MessageBox.Show("Xuất hóa đơn ra Word thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return true;
                    }
                    else
                    {
                        // Người dùng nhấn Cancel
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất hóa đơn ra Word:\n" + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void dgvSanPham_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }

        private void dgv_DVD_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 3)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }
    }
}
