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
using System.Windows.Forms.DataVisualization.Charting;

namespace DOAN1
{
    public partial class GUI_ThongKeDoanhThu : Form
    {
        private BUS_ThongKe bus_thongKe = new BUS_ThongKe();
        public GUI_ThongKeDoanhThu()
        {
            InitializeComponent();
        }
        private void VeBieuDoDoanhThu(List<DTO_ThongKe> dsThongKe, string tenBieuDo)
        {
            chart1.Series.Clear();

            var series = chart1.Series.Add(tenBieuDo);
            series.ChartType = SeriesChartType.Column;
            series.IsValueShownAsLabel = true;
            series.Label = "#VAL{#,0} VNĐ";

            foreach (var item in dsThongKe)
            {
                series.Points.AddXY(item.NhomThoiGian, item.TongTien);
            }
        }
        private void DinhDangDGV(DataGridView dgv)
        {
            dgv.DefaultCellStyle.Font = new Font("Century Gothic", 12F);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Century Gothic", 12F, FontStyle.Bold);
            dgv.DefaultCellStyle.Font = new Font("Century Gothic", 11F);
            dgv.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
        }
        private void HienThiTop5NhanVien()
        {
            var topNV = bus_thongKe.LayTop5NhanVien();
            Label[] labels = { labelTenNV1, labelTenNV2, labelTenNV3, labelTenNV4, labelTenNV5 };

            for (int i = 0; i < labels.Length; i++)
            {
                if (i < topNV.Count)
                    labels[i].Text = topNV[i].HoTen;
                else
                    labels[i].Text = ". . . . . . . . . . . . . . . . . . .";
            }
        }
        private void HienThiTop5DichVu()
        {
            var topDV = bus_thongKe.LayTop5DichVu();
            Label[] labels = { labelTenDV1, labelTenDV2, labelTenDV3, labelTenDV4, labelTenDV5 };

            for (int i = 0; i < labels.Length; i++)
            {
                if (i < topDV.Count)
                    labels[i].Text = topDV[i].TenDichVu;
                else
                    labels[i].Text = ". . . . . . . . . . . . . . . . . . .";
            }
        }

        private void GUI_ThongKeDoanhThu_Load(object sender, EventArgs e)
        {
            // 1. Setup ComboBox kiểu thống kê và thời gian
            cbb_ThoiGianTK.Items.AddRange(new string[] { "Ngày", "Tháng", "Năm" });
            cbb_ThoiGianTK.SelectedIndex = 0; // Mặc định là "Ngày"
            cbb_LoaiTK.Items.AddRange(new string[] { "Hoá đơn bán", "Nhập sản phẩm" }); // hoặc "Hóa đơn bán", "Phiếu nhập"
            cbb_LoaiTK.SelectedIndex = 0;
            // 2. Lấy ngày đầu tiên có hóa đơn từ database
            DateTime? ngayDauTien = bus_thongKe.DoanhThuHoaDonBan();

            if (ngayDauTien == null)
            {
                MessageBox.Show("Không có dữ liệu hóa đơn để thống kê!");
                return;
            }

            DateTime from = ngayDauTien.Value.Date;
            DateTime to = DateTime.Now.Date;

            // 3. Cấu hình datetime picker
            datetimeFrom.MinDate = from;
            datetimeFrom.Value = from;

            datetimeTo.MinDate = from;
            datetimeTo.MaxDate = to;
            datetimeTo.Value = to;

            // 4. Gọi thống kê mặc định theo Ngày
            string kieu = "Ngày";
            var dsThongKe = bus_thongKe.ThongKeDoanhThu(from, to, kieu);

            // 5. Vẽ biểu đồ
            VeBieuDoDoanhThu(dsThongKe, "Hoá Đơn Bán");

            //Xử lý load dgv
            dgv_SanPhamBanChay.AutoGenerateColumns = false;
            dgv_SanPhamBanChay.DataSource = bus_thongKe.LayDanhSachSanPhamTieuThu();
            dgv_SanPhamBanChay.Columns[0].DataPropertyName = "TenSanPham";
            dgv_SanPhamBanChay.Columns[1].DataPropertyName = "SoLuongBan";
            DinhDangDGV(dgv_SanPhamBanChay);
            // Hiển thị top 5 nhân viên
            HienThiTop5NhanVien();
            // Hiển thị top 5 dịch vụ
            HienThiTop5DichVu();
        }

        private void btn_ThongKe_Click(object sender, EventArgs e)
        {
            if (cbb_ThoiGianTK.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn kiểu thống kê (Ngày/Tháng/Năm).");
                return;
            }

            if (cbb_LoaiTK.SelectedItem == null)
            {
                MessageBox.Show("Vui lòng chọn loại thống kê (Hoá đơn bán hoặc Nhập sản phẩm).");
                return;
            }

            string kieuThongKe = cbb_ThoiGianTK.SelectedItem.ToString();
            string loaiThongKe = cbb_LoaiTK.SelectedItem.ToString();

            DateTime from = datetimeFrom.Value.Date;
            DateTime to = datetimeTo.Value.Date;

            if (from > to)
            {
                MessageBox.Show("Ngày bắt đầu phải nhỏ hơn ngày kết thúc.");
                return;
            }

            // Điều chỉnh khoảng thời gian theo kiểu thống kê
            if (kieuThongKe == "Năm")
            {
                from = new DateTime(from.Year, 1, 1);
                to = new DateTime(to.Year, 12, 31);
            }
            else if (kieuThongKe == "Tháng")
            {
                to = new DateTime(to.Year, to.Month, DateTime.DaysInMonth(to.Year, to.Month));
            }

            List<DTO_ThongKe> dsThongKe;

            // Phân loại theo Loại thống kê
            if (loaiThongKe == "Hoá đơn bán")
            {
                dsThongKe = bus_thongKe.ThongKeDoanhThu(from, to, kieuThongKe);
                VeBieuDoDoanhThu(dsThongKe, "Hoá Đơn Bán");
            }
            else if (loaiThongKe == "Nhập sản phẩm")
            {
                dsThongKe = bus_thongKe.ThongKeDoanhThuNhapSanPham(from, to, kieuThongKe);
                VeBieuDoDoanhThu(dsThongKe, "Tiền Nhập Hàng");
            }
            else
            {
                MessageBox.Show("Loại thống kê không hợp lệ.");
                return;
            }
        }

        private void guna2CustomGradientPanel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cbb_LoaiTK_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
