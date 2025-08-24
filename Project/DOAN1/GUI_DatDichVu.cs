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
    public partial class GUI_DatDichVu : Form
    {
        BUS_Pet bUSpet = new BUS_Pet();
        BUS_Owner bUSowner = new BUS_Owner();
        BUS_TypeOfPet bUSTP = new BUS_TypeOfPet();
        BUS_Service bUSV = new BUS_Service();
        BUS_ServiceType bUSSD = new BUS_ServiceType();
        BUS_BookSV busDVD = new BUS_BookSV();
        public GUI_DatDichVu()
        {
            InitializeComponent();
        }

        private void guna2Panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void GUI_DatDichVu_Load(object sender, EventArgs e)
        {
            DTPK.MinDate = DateTime.Today;
            List<ChuNuoi> listCN = bUSowner.GetAll();
            cbb_TenCN.DataSource = listCN;
            cbb_TenCN.DisplayMember = "HoTen";
            cbb_TenCN.ValueMember = "MaChuNuoi";
            cbb_TenCN.SelectedIndex = -1;
            cbb_LoaiTC.DataSource = null;

            List<LoaiDichVu> listTSV = bUSSD.GetAll();
            cbb_LoaiDV.DataSource = listTSV;
            cbb_LoaiDV.DisplayMember = "TenLoai";
            cbb_LoaiDV.ValueMember = "MaLoaiDichVu";
            cbb_LoaiDV.SelectedIndex = -1;
        }

        private void cbb_LoaiDV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_LoaiDV.SelectedIndex == -1 || cbb_LoaiDV.SelectedValue == null)
                return;
            string maLoaiDV = cbb_LoaiDV.SelectedValue.ToString();

            List<DTO_Service> listDV = bUSV.GetServicesByType(maLoaiDV);
            cbb_TenDV.DataSource = listDV;
            cbb_TenDV.DisplayMember = "TenDichVu";
            cbb_TenDV.ValueMember = "MaDichVu";
        }

        private void cbb_TenDV_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_TenDV.SelectedItem != null)
            {
                // Lấy mã dịch vụ từ ComboBox
                string maDichVu = cbb_TenDV.SelectedValue.ToString();

                DichVu selectedService = bUSV.GetAll().FirstOrDefault(dv => dv.MaDichVu == maDichVu);

                // Hiển thị mô tả dịch vụ vào TextBox
                if (selectedService != null)
                {
                    txt_MoTa.Text = selectedService.MoTa;
                }
            }
        }

        private void cbb_TenCN_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_TenCN.SelectedIndex >= 0)
            {
                string maChu = (cbb_TenCN.SelectedItem as ChuNuoi).MaChuNuoi;

                List<ThuCung> danhSachThu = bUSpet.GetByOwnerID(maChu);

                cbb_LoaiTC.DataSource = null;
                cbb_TenThuCung.DataSource = null;
                PictureBox.Image = null;

                if (danhSachThu.Count > 0)
                {
                    var loaiThu = danhSachThu
                        .GroupBy(p => p.MaLoaiThuCung)
                        .Select(g => new
                        {
                            MaLoaiThuCung = g.Key,
                            TenLoai = bUSTP.GetNameByID(g.Key)
                        })
                        .ToList();

                    cbb_LoaiTC.DataSource = loaiThu;
                    cbb_LoaiTC.DisplayMember = "TenLoai";
                    cbb_LoaiTC.ValueMember = "MaLoaiThuCung";
                    cbb_LoaiTC.SelectedIndex = -1;
                    PictureBox.Image = null;
                }
            }

        }

        private void cbb_LoaiTC_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_LoaiTC.SelectedIndex >= 0)
            {
                // Lấy mã loại thú cưng đã chọn
                string maLoaiThuCung = (cbb_LoaiTC.SelectedItem as dynamic).MaLoaiThuCung;

                // Lọc danh sách thú cưng theo mã loại thú
                string maChuNuoi = cbb_TenCN.SelectedValue.ToString();
                List<ThuCung> danhSachThu = bUSpet.GetByOwnerID(maChuNuoi)
                                         .Where(p => p.MaLoaiThuCung == maLoaiThuCung)
                                         .ToList();

                // Clear ComboBox tên thú cưng và ảnh
                cbb_TenThuCung.DataSource = null;
                PictureBox.Image = null;

                if (danhSachThu.Count > 0)
                {
                    // Hiển thị các thú cưng trong ComboBox tên thú cưng
                    cbb_TenThuCung.DataSource = danhSachThu;
                    cbb_TenThuCung.DisplayMember = "TenThuCung";
                    cbb_TenThuCung.ValueMember = "MaThuCung";
                    cbb_TenThuCung.SelectedIndex = -1;
                    PictureBox.Image = null;
                }
            }
        }

        private void cbb_TenThuCung_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbb_TenThuCung.SelectedIndex >= 0)
            {
                string maThuCung = (cbb_TenThuCung.SelectedItem as ThuCung).MaThuCung;

                ThuCung pet = bUSpet.GetAll().FirstOrDefault(p => p.MaThuCung == maThuCung);

                if (pet != null && !string.IsNullOrEmpty(pet.AnhDaiDien))
                {
                    // Tạo đường dẫn ảnh
                    string imagePath = Path.Combine(Application.StartupPath, pet.AnhDaiDien);

                    // Kiểm tra file ảnh tồn tại
                    if (File.Exists(imagePath))
                    {
                        PictureBox.Image = Image.FromFile(imagePath);
                    }
                    else
                    {
                        MessageBox.Show("Ảnh không tồn tại trong thư mục.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Không tìm thấy thú cưng hoặc ảnh đại diện không được thiết lập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void btn_Dat_Click(object sender, EventArgs e)
        {
            // Kiểm tra người dùng đã chọn dịch vụ và thú cưng chưa
            if (cbb_TenDV.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn dịch vụ.");
                return;
            }

            if (cbb_TenThuCung.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn thú cưng.");
                return;
            }

            // Tạo đối tượng dịch vụ đặt
            DichVuDat dichVuDat = new DichVuDat
            {
                MaDichVu = cbb_TenDV.SelectedValue.ToString(),
                MaThuCung = cbb_TenThuCung.SelectedValue.ToString(),
                NgayDat = DTPK.Value.Date,
                TrangThai = 0
            };

            if (busDVD.Add(dichVuDat))
            {
                MessageBox.Show("Đặt dịch vụ thành công!");
                cbb_TenDV.SelectedIndex = -1;
                cbb_TenThuCung.SelectedIndex = -1;
                cbb_LoaiDV.SelectedIndex = -1;
                cbb_LoaiTC.SelectedIndex = -1;
                cbb_TenCN.SelectedIndex = -1;                
                cbb_TenThuCung.DataSource = null;
                txt_MoTa.Text = string.Empty;
            }
            else
            {
                MessageBox.Show("Đặt dịch vụ thất bại!");
            }
        }

        private void btn_Huy_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc muốn huỷ đặt dịch vụ không?",
                "Xác nhận huỷ",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                // Reset combobox
                // Reset chọn trong combobox
                cbb_TenCN.SelectedItem = null;
                cbb_TenCN.SelectedIndex = -1;
                cbb_TenCN.Text = string.Empty;

                cbb_LoaiTC.SelectedItem = null;
                cbb_LoaiTC.DataSource = null;
                cbb_LoaiTC.SelectedIndex = -1;
                cbb_LoaiTC.Text = string.Empty;

                cbb_TenThuCung.SelectedItem = null;
                cbb_TenThuCung.DataSource = null;
                cbb_TenThuCung.SelectedIndex = -1;
                cbb_TenThuCung.Text = string.Empty;

                cbb_LoaiDV.SelectedItem = null;
                cbb_LoaiDV.SelectedIndex = -1;
                cbb_LoaiDV.Text = string.Empty;

                cbb_TenDV.SelectedItem = null;
                cbb_TenDV.SelectedIndex = -1;
                cbb_TenDV.Text = string.Empty;


                txt_MoTa.Text = string.Empty;
                PictureBox.Image = null;

                // Reset ngày đặt về hiện tại
                DTPK.Value = DateTime.Now;
            }
        }

        private void DTPK_ValueChanged(object sender, EventArgs e)
        {
            DateTime ngayHienTai = DateTime.Today;

            if (DTPK.Value.Date < ngayHienTai)
            {
                MessageBox.Show("Không được chọn ngày trong quá khứ!", "Lỗi ngày", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                DTPK.Value = ngayHienTai;
            }
        }
    }
}
