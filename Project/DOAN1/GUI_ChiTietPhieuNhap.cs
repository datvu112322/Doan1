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
    public partial class GUI_ChiTietPhieuNhap : Form
    {
        private DTO_EntryDetails chiTietPhieuNhap;
        private bool daIn = false;
        public GUI_ChiTietPhieuNhap(DTO_EntryDetails data)
        {
            InitializeComponent();
            chiTietPhieuNhap = data;
            this.KeyPreview = true;
            this.KeyDown += GUI_ChiTietPhieuNhap_KeyDown;
        }

        private bool XuatFormRaWord()
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Word Document|*.docx";
                    sfd.FileName = "PhieNhap_" + chiTietPhieuNhap.MaPhieuNhap + ".docx";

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
                                doc.InsertParagraph("CHI TIẾT PHIẾU NHẬP")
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

                        MessageBox.Show("Xuất phiếu nhập ra Word thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        private void GUI_ChiTietPhieuNhap_KeyDown(object sender, KeyEventArgs e)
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

        private void GUI_ChiTietPhieuNhap_Load(object sender, EventArgs e)
        {
            daIn = false; // Đặt lại trạng thái đã in
            if (chiTietPhieuNhap == null)
            {
                MessageBox.Show("Dữ liệu chi tiết phiếu nhập không hợp lệ.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            lbl_MaPN.Text = chiTietPhieuNhap.MaPhieuNhap;
            lbl_NV.Text = chiTietPhieuNhap.TenNhanVien;
            lbl_NgayTao.Text = chiTietPhieuNhap.NgayNhap.ToString("dd/MM/yyyy HH:mm:ss");
            lbl_ThanhTien.Text = chiTietPhieuNhap.TongTienSP.ToString("N0") + " đ";

            dgvSanPhamNhap.AutoGenerateColumns = false;
            dgvSanPhamNhap.DataSource = chiTietPhieuNhap.DanhSachNhap;
            dgvSanPhamNhap.Columns[0].DataPropertyName = "MaSanPham";
            dgvSanPhamNhap.Columns[1].DataPropertyName = "TenSanPham";
            dgvSanPhamNhap.Columns[2].DataPropertyName = "TenNhaCungCap";
            dgvSanPhamNhap.Columns[3].DataPropertyName = "SoLuongMua";
            dgvSanPhamNhap.Columns[4].DataPropertyName = "DonGia";
            dgvSanPhamNhap.CellFormatting += dgvSanPhamNhap_CellFormatting;
            dgvSanPhamNhap.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }

        private void dgvSanPhamNhap_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 4)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }
    }
}
