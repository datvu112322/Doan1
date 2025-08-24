using BUS;
using DTO;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DOAN1
{
    public partial class GUI_QLDatDichVu : Form
    {
        BUS_Owner bUSowner = new BUS_Owner();
        BUS_Service bUSV = new BUS_Service();
        BUS_BookSV busDVD = new BUS_BookSV();
        BUS_Product busPD = new BUS_Product();
        BUS_ProductType busPT = new BUS_ProductType();       
        BUS_Promotion BUS_Promotion = new BUS_Promotion();
        public GUI_QLDatDichVu()
        {
            InitializeComponent();
        }

        private void LoadComboBoxData()
        {
            List<ChuNuoi> cn = bUSowner.GetAll();
            cbb_CN.DataSource = cn;
            cbb_CN.DisplayMember = "HoTen";
            cbb_CN.ValueMember = "MaChuNuoi";
            cbb_CN.SelectedIndex = -1;

            List<LoaiSanPham> listTSV = busPT.GetAll();
            cbb_LoaiSP.DataSource = listTSV;
            cbb_LoaiSP.DisplayMember = "TenLoai";
            cbb_LoaiSP.ValueMember = "MaLoaiSanPham";
            cbb_LoaiSP.SelectedIndex = -1;

            List<KhuyenMai> km = BUS_Promotion.LocKM();
            cbb_KM.DataSource = km;
            cbb_KM.DisplayMember = "MoTa";
            cbb_KM.ValueMember = "MaKhuyenMai";
            cbb_KM.SelectedIndex = -1;
        }
        private void GUI_QLDatDichVu_Load(object sender, EventArgs e)
        {
            dgv_DVD.AutoGenerateColumns = false;
            dgv_SPTam.AutoGenerateColumns = false;

            LoadComboBoxData();

            dgv_DVD.CellFormatting += dgv_DVD_CellFormatting;
            dgv_SPTam.KeyDown += dgv_SPTam_KeyDown;
            dgv_SPTam.CellFormatting += dgv_SPTam_CellFormatting;
        }

        private void LoadData(string maChuNuoi, DateTime? ngayDat = null, string timKiem = null)
        {
            List<DTO_BookingService> list = busDVD.GetDetail(maChuNuoi, ngayDat, timKiem);

            dgv_DVD.Rows.Clear();

            foreach (var item in list)
            {
                int rowIndex = dgv_DVD.Rows.Add();

                dgv_DVD.Rows[rowIndex].Cells[0].Value = item.MaDichVuDat;
                dgv_DVD.Rows[rowIndex].Cells[1].Value = item.TenThuCung;
                dgv_DVD.Rows[rowIndex].Cells[2].Value = item.TenLoai;
                dgv_DVD.Rows[rowIndex].Cells[3].Value = item.TenDichVu;
                dgv_DVD.Rows[rowIndex].Cells[4].Value = item.NgayDat.ToString("dd-MM-yyyy");
                dgv_DVD.Rows[rowIndex].Cells[5].Value = item.GiaTien;
                dgv_DVD.Rows[rowIndex].Cells[6].Value = item.TrangThai;
                switch (item.TrangThai)
                {
                    case 0:
                        dgv_DVD.Rows[rowIndex].Cells[6].Value = "Đang chờ";
                        break;
                    case 1:
                        dgv_DVD.Rows[rowIndex].Cells[6].Value = "Đang làm";
                        break;
                    case 2:
                        dgv_DVD.Rows[rowIndex].Cells[6].Value = "Đã xong";
                        break;
                }
            }

            dgv_DVD.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
        private void cbb_CN_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_CN.SelectedIndex != -1)
            {
                string maChuNuoi = cbb_CN.SelectedValue.ToString();

                List<ChuNuoi> listChuNuoi = bUSowner.GetAll();
                ChuNuoi chuNuoi = listChuNuoi.FirstOrDefault(cn => cn.MaChuNuoi == maChuNuoi);

                if (chuNuoi != null)
                {
                    // Hiển thị thông tin lên các Label
                    lbl_Ten.Text = chuNuoi.HoTen;
                    lbl_SDT.Text = chuNuoi.SoDienThoai;
                    lbl_Email.Text = chuNuoi.Email;
                    lbl_LoaiKH.Text = chuNuoi.LoaiKhachHang;
                }

                LoadData(maChuNuoi, null);
            }
            else
            {
                lbl_Ten.Text = "";
                lbl_SDT.Text = "";
                lbl_Email.Text = "";
            }
        }

        private void cbb_LoaiSP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_LoaiSP.SelectedIndex == -1 || cbb_LoaiSP.SelectedValue == null)
                return;
            string maLoaiSP = cbb_LoaiSP.SelectedValue.ToString();

            List<DTO_product> listSP = busPD.GetSanPhamByType(maLoaiSP);
            cbb_SP.DataSource = listSP;
            cbb_SP.DisplayMember = "TenSanPham";
            cbb_SP.ValueMember = "MaSanPham";
        }

        private SanPham selectedProduct;
        private void cbb_SP_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_SP.SelectedItem != null)
            {
                string maSP = cbb_SP.SelectedValue.ToString();

                selectedProduct = busPD.GetAll().FirstOrDefault(sp => sp.MaSanPham == maSP);

                if (selectedProduct != null)
                {
                    lbl_DonVi.Text = selectedProduct.DonViTinh;

                    // Gán đơn giá
                    txt_DonGia.Text = selectedProduct.DonGia.ToString("N0") + " đ";
                    isEditing = false;
                    txt_DonGia.ReadOnly = true;
                    txt_DonGia.BackColor = SystemColors.Control;
                    // Cấu hình giới hạn số lượng tồn kho
                    nup_SL.Minimum = 1;

                    if (selectedProduct.SoLuongTon > 0)
                    {
                        nup_SL.Maximum = selectedProduct.SoLuongTon;
                        nup_SL.Value = 1;
                        nup_SL.Enabled = true;
                    }
                    else
                    {
                        // Nếu hết hàng
                        nup_SL.Maximum = 1;
                        nup_SL.Value = 1;
                        nup_SL.Enabled = false;
                        MessageBox.Show("Sản phẩm này đã hết hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
        }

        private void txt_TimKiem_TextChanged(object sender, EventArgs e)
        {
            if (cbb_CN.SelectedValue != null)
            {
                string maChuNuoi = cbb_CN.SelectedValue.ToString();
                string timKiem = txt_TimKiem.Text.Trim();
                LoadData(maChuNuoi, null, timKiem); 
            }

        }

        public string _selectedMaDVD;
        private void dgv_DVD_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgv_DVD.Rows[e.RowIndex];

                _selectedMaDVD = row.Cells[0].Value.ToString();
            }
        }

        private void btn_BatDau_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaDVD))
            {
                MessageBox.Show("Vui lòng chọn dịch vụ để bắt đầu.");
                return;
            }

            // Lấy danh sách tất cả dịch vụ từ hàm GetAll
            List<DichVuDat> allDichVuDats = busDVD.GetAll();

            // Tìm dịch vụ với mã được chọn (_selectedMaDVD)
            DichVuDat dichVu = allDichVuDats.FirstOrDefault(dv => dv.MaDichVuDat == _selectedMaDVD);

            if (dichVu == null)
            {
                MessageBox.Show("Không tìm thấy dịch vụ với mã đã chọn.");
                return;
            }

            // Kiểm tra trạng thái hiện tại của dịch vụ
            if (dichVu.TrangThai == 1)
            {
                // Nếu trạng thái là "Đang làm", hiển thị thông báo và không cập nhật
                MessageBox.Show("Dịch vụ này đang được thực hiện!");
                return;
            }

            // Nếu trạng thái chưa phải là "Đang làm", tiến hành cập nhật
            bool result = busDVD.UpdateTrangThai(_selectedMaDVD, 1);

            if (result)
            {
                MessageBox.Show("Đã bắt đầu dịch vụ!");
                if (cbb_CN.SelectedValue != null)
                {
                    string maChuNuoi = cbb_CN.SelectedValue.ToString();
                    LoadData(maChuNuoi, null, txt_TimKiem.Text.Trim());
                }

                _selectedMaDVD = null;
            }
            else
            {
                MessageBox.Show("Cập nhật trạng thái thất bại.");
            }

        }

        private void DTPK_ValueChanged(object sender, EventArgs e)
        {
            if (cbb_CN.SelectedValue != null)
            {
                string maChuNuoi = cbb_CN.SelectedValue.ToString();

                DateTime? ngayDat = DTPK.Value.Date;
                LoadData(maChuNuoi, ngayDat);
            }
        }

        private void btn_Xoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(_selectedMaDVD))
            {
                MessageBox.Show("Vui lòng chọn dịch vụ để xóa.");
                return;
            }
            var result = MessageBox.Show("Bạn có chắc chắn muốn xóa dịch vụ đặt này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                bool isDeleted = busDVD.Delete(_selectedMaDVD);

                if (isDeleted)
                {
                    MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    if (cbb_CN.SelectedValue != null)
                    {
                        string maChuNuoi = cbb_CN.SelectedValue.ToString();
                        LoadData(maChuNuoi, null, txt_TimKiem.Text.Trim());
                    }
                    _selectedMaDVD = null;
                }
                else
                {
                    MessageBox.Show("Xóa thất bại!");
                }
            }
        }

        private void dgv_DVD_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 5)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }

        private void txt_DonGia_TextChanged(object sender, EventArgs e)
        {
            
        }

        private bool isEditing = false;

        private void txt_DonGia_Click(object sender, EventArgs e)
        {
            if(!isEditing)
            {
                DialogResult result = MessageBox.Show(
                "Bạn có muốn sửa đơn giá sản phẩm không?",
                "Xác nhận chỉnh sửa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

                if (result == DialogResult.Yes)
                {
                    txt_DonGia.ReadOnly = false;
                    txt_DonGia.BackColor = Color.White;
                    isEditing = true;
                    txt_DonGia.Clear();
                }               
            }
        }

        private void txt_DonGia_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void txt_DonGia_Leave(object sender, EventArgs e)
        {
            if (long.TryParse(txt_DonGia.Text, out long value))
            {
                txt_DonGia.Text = string.Format("{0:N0} đ", value);
            }
        }

        private double phanTramKhuyenMai = 0;
        private bool daChonKhuyenMai = false;
        private void cbb_KM_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_KM.SelectedIndex != -1 && cbb_KM.SelectedItem is KhuyenMai selectedKM)
            {
                phanTramKhuyenMai = selectedKM.PhanTramKhuyenMai;
                daChonKhuyenMai = true;
            }
            else
            {
                phanTramKhuyenMai = 0;
                daChonKhuyenMai = false;
            }
        }
        private double LayPhanTramKhuyenMai()
        {
            return daChonKhuyenMai ? phanTramKhuyenMai : 0;
        }

        public static string GenerateInvoiceID()
        {
            string datePart = DateTime.Now.ToString("ddMMyyyy");
            string timePart = DateTime.Now.ToString("HHmm");
            return $"HD_{datePart}_{timePart}";
        }
        private void LoadDichVuDangLam(string maChuNuoi)
        {
            if (string.IsNullOrEmpty(maChuNuoi))
            {
                dgv_DVD.DataSource = null;
                return;
            }

            try
            {
                dgv_DVD.DataSource = busDVD.GetDichVuDangLamTheoChuNuoi(maChuNuoi);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dịch vụ đang làm: " + ex.Message);
                dgv_DVD.DataSource = null;
            }
        }

        private void guna2Button1_Click(object sender, EventArgs e)
        {
            string maHD = GenerateInvoiceID();
            string maCN = cbb_CN.SelectedValue.ToString();
            string tenChuNuoi = cbb_CN.Text;
            string maKM = null;
            if (cbb_KM.SelectedItem != null)
            {
                maKM = cbb_KM.SelectedValue?.ToString();
            }

            DateTime ngayLap = DateTime.Now;

            List<DTO_BookingService> dsDV = busDVD.GetDichVuDangLamTheoChuNuoi(maCN);
            List<DTO_product> dsSP = danhSachSanPhamDaChon;

            double tongDV = dsDV.Sum(d => d.GiaTien);
            double tongSP = dsSP.Sum(sp => sp.SoLuongBan * sp.DonGia);
            double giam = LayPhanTramKhuyenMai();

            DTO_InvoiceDetails hoaDonTam = new DTO_InvoiceDetails
            {
                MaHoaDon = maHD,
                MaChuNuoi = maCN,
                MaKhuyenMai = maKM,
                HoTen = tenChuNuoi,
                NgayLap = ngayLap,
                DanhSachDichVu = dsDV,
                DanhSachSanPham = dsSP,
                TongTienDV = tongDV,
                TongTienSP = tongSP,
                PhanTramGiam = giam
            };

            GUI_ThanhToan form = new GUI_ThanhToan(hoaDonTam, this);
            this.Hide(); // Ẩn form hiện tại
            form.ShowDialog(); // Hiển thị form Thanh Toán
            this.Show(); // Hiển thị lại form sau khi đóng form ThanhToan
        }

        private List<DTO_product> danhSachSanPhamDaChon = new List<DTO_product>();

        private void btn_ThemSP_Click(object sender, EventArgs e)
        {
            if (cbb_SP.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm.");
                return;
            }

            var sp = (DTO_product)cbb_SP.SelectedItem;
            int soLuongThem = (int)nup_SL.Value;

            if (soLuongThem <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0.");
                return;
            }

            // Kiểm tra xem sản phẩm đã tồn tại chưa
            var daTonTai = danhSachSanPhamDaChon.FirstOrDefault(s => s.MaSanPham == sp.MaSanPham);
            if (daTonTai != null)
            {
                int tongSoLuongBan = daTonTai.SoLuongBan + soLuongThem;

                if (tongSoLuongBan > daTonTai.SoLuongTon)
                {
                    MessageBox.Show($"Số lượng mua tối đa là {daTonTai.SoLuongTon}. Bạn chỉ có thể thêm tối đa {daTonTai.SoLuongTon - daTonTai.SoLuongBan} sản phẩm nữa.");
                    return;
                }

                daTonTai.SoLuongBan = tongSoLuongBan;
            }
            else
            {
                if (soLuongThem > sp.SoLuongTon)
                {
                    MessageBox.Show($"Số lượng mua tối đa là {sp.SoLuongTon}.");
                    return;
                }
                danhSachSanPhamDaChon.Add(new DTO_product
                {
                    MaSanPham = sp.MaSanPham,
                    TenSanPham = sp.TenSanPham,
                    TenLoai = sp.TenLoai,
                    DonViTinh = sp.DonViTinh,
                    DonGia = sp.DonGia,
                    SoLuongTon = sp.SoLuongTon,
                    SoLuongBan = soLuongThem
                });
            }

            // Reset giao diện
            cbb_LoaiSP.SelectedIndex = -1;
            cbb_SP.DataSource = null;
            lbl_DonVi.Text = string.Empty;
            txt_DonGia.Text = string.Empty;
            nup_SL.Value = 1;

            dgv_SPTam.DataSource = null;
            dgv_SPTam.Rows.Clear(); 

            foreach (var item in danhSachSanPhamDaChon)
            {
                int rowIndex = dgv_SPTam.Rows.Add();
                dgv_SPTam.Rows[rowIndex].Cells[0].Value = item.MaSanPham;
                dgv_SPTam.Rows[rowIndex].Cells[1].Value = item.TenLoai;
                dgv_SPTam.Rows[rowIndex].Cells[2].Value = item.TenSanPham;
                dgv_SPTam.Rows[rowIndex].Cells[3].Value = item.DonViTinh;
                dgv_SPTam.Rows[rowIndex].Cells[4].Value = item.SoLuongBan;
                dgv_SPTam.Rows[rowIndex].Cells[5].Value = item.DonGia.ToString("N0");
                dgv_SPTam.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
            }
        }

        private void dgv_SPTam_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.ColumnIndex == 5)
            {
                if (e.Value is double)
                {
                    e.Value = string.Format("{0:N0} đ", e.Value);
                }
            }
        }

        private void ResetForm()
        {
            LoadComboBoxData();
            dgv_DVD.Rows.Clear();
            lbl_Ten.Text = "";
            lbl_SDT.Text = "";
            lbl_Email.Text = "";
            lbl_LoaiKH.Text = "";
            cbb_SP.SelectedIndex = -1;
            lbl_DonVi.Text = "";
            nup_SL.Value = 1;
            txt_DonGia.Clear();
            dgv_SPTam.Rows.Clear();
            txt_TimKiem.Clear();
        }
        private void GUI_QLDatDichVu_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.F5)
            {
                ResetForm();
                e.Handled = true;
            }
        }

        private void dgv_SPTam_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Back)
            {
                if (dgv_SPTam.SelectedRows.Count > 0)
                {
                    foreach (DataGridViewRow row in dgv_SPTam.SelectedRows)
                    {
                        if (!row.IsNewRow)
                        {
                            string maSP = row.Cells[0].Value?.ToString(); // Cột 0 là MaSanPham
                            var sp = danhSachSanPhamDaChon.FirstOrDefault(p => p.MaSanPham == maSP);
                            if (sp != null)
                            {
                                danhSachSanPhamDaChon.Remove(sp);
                            }
                        }
                    }

                    // Xóa tất cả dòng rồi render lại theo danh sách mới
                    dgv_SPTam.Rows.Clear();
                    foreach (var item in danhSachSanPhamDaChon)
                    {
                        int rowIndex = dgv_SPTam.Rows.Add();
                        dgv_SPTam.Rows[rowIndex].Cells[0].Value = item.MaSanPham;
                        dgv_SPTam.Rows[rowIndex].Cells[1].Value = item.TenLoai;
                        dgv_SPTam.Rows[rowIndex].Cells[2].Value = item.TenSanPham;
                        dgv_SPTam.Rows[rowIndex].Cells[3].Value = item.DonViTinh;
                        dgv_SPTam.Rows[rowIndex].Cells[4].Value = item.SoLuongBan;
                        dgv_SPTam.Rows[rowIndex].Cells[5].Value = item.DonGia.ToString("N0");
                    }

                    e.Handled = true;
                }
            }
        }
    }
}
