CREATE DATABASE DOAN1;
GO
USE QLThuCung;

-- Bảng Tài khoản
CREATE TABLE TaiKhoan (
    TenDangNhap VARCHAR(50) NOT NULL UNIQUE,
    MatKhau VARCHAR(50) NOT NULL, 
    VaiTro INT NOT NULL
);

-- Bảng Nhân viên
CREATE TABLE NhanVien (
    MaNhanVien CHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    GioiTinh NVARCHAR(10) NOT NULL,
    NgaySinh DATE NOT NULL,
    SoDienThoai VARCHAR(15) NOT NULL,
    Email VARCHAR(100) NULL,
    DiaChi NVARCHAR(255) NULL,
);

-- Bảng Chủ nuôi
CREATE TABLE ChuNuoi (
    MaChuNuoi CHAR(20) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    SoDienThoai VARCHAR(15),
    Email VARCHAR(100),
    LoaiKhachHang NVARCHAR(30) NOT NULL 
);

-- Bảng Loại thú cưng
CREATE TABLE LoaiThuCung (
    MaLoaiThuCung CHAR(20) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL,  -- Ví dụ: Chó, Mèo, Thỏ, v.v.
);

-- Bảng Thú cưng
CREATE TABLE ThuCung (
    MaThuCung CHAR(20) PRIMARY KEY,
    TenThuCung NVARCHAR(100) NOT NULL,
    MaLoaiThuCung CHAR(20) NOT NULL,
    Giong NVARCHAR(50) NOT NULL,
    NgaySinh DATE NULL,
    GioiTinh NVARCHAR(10) NOT NULL,
    MauSac NVARCHAR(30) NULL,
    CanNang NVARCHAR(30) NULL,
    AnhDaiDien NVARCHAR(MAX) NOT NULL,
    MaChuNuoi CHAR(20),
    FOREIGN KEY (MaChuNuoi) REFERENCES ChuNuoi(MaChuNuoi),
	FOREIGN KEY (MaLoaiThuCung) REFERENCES LoaiThuCung(MaLoaiThuCung)
);

-- Bảng Loại dịch vụ
CREATE TABLE LoaiDichVu (
    MaLoaiDichVu CHAR(20) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL
);

-- Bảng Dịch vụ
CREATE TABLE DichVu (
    MaDichVu CHAR(20) PRIMARY KEY,
    TenDichVu NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255) NULL,
    GiaTien FLOAT NOT NULL,
    MaLoaiDichVu CHAR(20),
    FOREIGN KEY (MaLoaiDichVu) REFERENCES LoaiDichVu(MaLoaiDichVu)
);

-- Bảng Dịch vụ đã đặt (cho thú cưng)
CREATE TABLE DichVuDat (
    MaDichVuDat CHAR(20) PRIMARY KEY,
    MaDichVu CHAR(20) NOT NULL,
    MaThuCung CHAR(20) NOT NULL,
    NgayDat DATE NOT NULL,
    TrangThai INT NOT NULL DEFAULT 0, -- 0 = Đang chờ, 1 = Đang làm, 2 = Đã xong
    FOREIGN KEY (MaDichVu) REFERENCES DichVu(MaDichVu),
    FOREIGN KEY (MaThuCung) REFERENCES ThuCung(MaThuCung),
	FOREIGN KEY (MaDichVuDat) REFERENCES DichVuDat(MaDichVuDat)
);

-- Bảng Loại sản phẩm
CREATE TABLE LoaiSanPham (
    MaLoaiSanPham CHAR(20) PRIMARY KEY,
    TenLoai NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255) NULL
);

-- Bảng Sản phẩm
CREATE TABLE SanPham (
    MaSanPham CHAR(20) PRIMARY KEY,
    MaLoaiSanPham CHAR(20) NOT NULL,
    TenSanPham NVARCHAR(100) NOT NULL,
    DonViTinh NVARCHAR(50) NOT NULL,
    DonGia FLOAT NOT NULL,
    HanSuDung DATE,
    SoLuongTon INT NOT NULL DEFAULT 0,
	TrangThai INT DEFAULT 1,  -- 1: còn, 0: bị xóa
    FOREIGN KEY (MaLoaiSanPham) REFERENCES LoaiSanPham(MaLoaiSanPham)
);

-- Bảng Nhà cung cấp
CREATE TABLE NhaCungCap (
    MaNhaCungCap CHAR(20) PRIMARY KEY,
    TenNhaCungCap NVARCHAR(100) NOT NULL,
    DiaChi NVARCHAR(255) NULL,
    SoDienThoai VARCHAR(15) NULL,
    Email VARCHAR(100) NULL
);

-- Bảng Phiếu nhập
CREATE TABLE PhieuNhap (
    MaPhieuNhap CHAR(20) PRIMARY KEY,
    NgayNhap DATETIME NOT NULL,
    MaNhanVien CHAR(20) NOT NULL,
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien)
);

-- Bảng Chi tiết phiếu nhập
CREATE TABLE ChiTietPhieuNhap (
    MaPhieuNhap CHAR(20),
    MaSanPham CHAR(20),
    MaNhaCungCap CHAR(20),
    SoLuong INT NOT NULL,
    DonGiaNhap FLOAT NOT NULL,
    PRIMARY KEY (MaPhieuNhap, MaSanPham),
    FOREIGN KEY (MaPhieuNhap) REFERENCES PhieuNhap(MaPhieuNhap),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    FOREIGN KEY (MaNhaCungCap) REFERENCES NhaCungCap(MaNhaCungCap)
);

-- Bảng Hóa đơn
CREATE TABLE HoaDon (
    MaHoaDon CHAR(20) PRIMARY KEY,
	MaKhuyenMai CHAR(20) NULL,
    NgayLap DATETIME NOT NULL,
    MaNhanVien CHAR(20) NOT NULL,
    MaChuNuoi CHAR(20) NOT NULL,
    ThanhTien FLOAT NOT NULL,
    TrangThaiThanhToan INT NOT NULL DEFAULT 0, -- 0: Chưa thanh toán, 1: Đã thanh toán
    FOREIGN KEY (MaNhanVien) REFERENCES NhanVien(MaNhanVien),
	FOREIGN KEY (MaKhuyenMai) REFERENCES KhuyenMai(MaKhuyenMai),
    FOREIGN KEY (MaChuNuoi) REFERENCES ChuNuoi(MaChuNuoi)
);

-- Bảng Chi tiết hóa đơn bán
CREATE TABLE ChiTietHoaDon (
    ID INT IDENTITY(1,1) PRIMARY KEY,        -- Khóa chính duy nhất
    MaHoaDon CHAR(20) NOT NULL,
    MaSanPham CHAR(20) NULL,
    MaDichVuDat CHAR(20) NULL,
    Loai INT NOT NULL DEFAULT 0,             -- 0 = Sản phẩm, 1 = Dịch vụ
    SoLuong INT NOT NULL,
    DonGia FLOAT NOT NULL,
    FOREIGN KEY (MaHoaDon) REFERENCES HoaDon(MaHoaDon),
    FOREIGN KEY (MaSanPham) REFERENCES SanPham(MaSanPham),
    FOREIGN KEY (MaDichVuDat) REFERENCES DichVuDat(MaDichVuDat)
);

--Bảng khuyến mãi
CREATE TABLE KhuyenMai (
    MaKhuyenMai CHAR(20) PRIMARY KEY,
    MoTa NVARCHAR(255) NOT NULL,
    PhanTramKhuyenMai FLOAT NOT NULL,
    NgayBatDau DATE NOT NULL, -- Ngày bắt đầu khuyến mãi
    NgayKetThuc DATE NOT NULL, -- Ngày kết thúc khuyến mãi
    NgayTao DATETIME NOT NULL DEFAULT GETDATE() -- Ngày và giờ tạo khuyến mãi
);	


--Proc tạo mã NV tự động
CREATE PROCEDURE GetNextEmployeeCode
AS
BEGIN
    DECLARE @NextCode INT;
    DECLARE @NewCode VARCHAR(10);

    -- Lấy mã nhân viên cuối cùng
    SELECT TOP 1 @NextCode = CAST(SUBSTRING(MaNhanVien, 3, LEN(MaNhanVien)) AS INT) 
    FROM NhanVien
    ORDER BY MaNhanVien DESC;

    -- Tăng mã lên 1 (nếu không có nhân viên nào, bắt đầu từ NV001)
    IF @NextCode IS NULL
    BEGIN
        SET @NewCode = 'NV001';
    END
    ELSE
    BEGIN
        SET @NextCode = @NextCode + 1;
        SET @NewCode = 'NV' + RIGHT('000' + CAST(@NextCode AS VARCHAR(3)), 3);
    END

    -- Kiểm tra nếu mã nhân viên đã tồn tại
    IF EXISTS (SELECT 1 FROM NhanVien WHERE MaNhanVien = @NewCode)
    BEGIN
        -- Nếu mã đã tồn tại, trả về lỗi
        RAISERROR('Mã nhân viên này đã tồn tại trong hệ thống, vui lòng thử lại.', 16, 1);
        RETURN;
    END

    -- Trả về mã nhân viên mới
    SELECT @NewCode AS NewEmployeeCode;
END

--Proc tạo mã SP
CREATE PROCEDURE CreateProductCode
    @TenSanPham NVARCHAR(100)
AS
BEGIN
    DECLARE @ProductCode VARCHAR(20);
    DECLARE @CurrentDateTime VARCHAR(14); -- Định dạng 'yyMMddHHmmss'
    
    -- Kiểm tra trùng lặp tên sản phẩm
    IF EXISTS (SELECT 1 FROM SanPham WHERE TenSanPham = @TenSanPham)
    BEGIN
        -- Nếu tên sản phẩm đã tồn tại, trả về lỗi
        RAISERROR('Tên sản phẩm này đã tồn tại trong hệ thống, vui lòng thử lại.', 16, 1);
        RETURN;
    END

    -- Lấy ngày hiện tại theo định dạng 'yyMMddHHmmss'
    SET @CurrentDateTime = CONVERT(VARCHAR, GETDATE(), 12) + RIGHT('00' + CAST(DATEPART(SECOND, GETDATE()) AS VARCHAR(2)), 2);  -- Thêm giây vào

    -- Tạo mã sản phẩm với tiền tố 'SPyyMMddHHmmss'
    SET @ProductCode = 'SP' + @CurrentDateTime;

    -- Trả về mã sản phẩm mới
    SELECT @ProductCode AS NewProductCode;
END
--Xoá mềm sản phẩm k ảnh hưởng hoá đơn
CREATE TRIGGER trg_BeforeDeleteSanPham
ON SanPham
FOR DELETE
AS
BEGIN
    -- Cập nhật trạng thái sản phẩm thành 'đã xóa' thay vì thực hiện xóa
    UPDATE SanPham
    SET TrangThai = 0  -- Đánh dấu sản phẩm là đã xóa
    WHERE MaSanPham IN (SELECT MaSanPham FROM deleted);
END



-- Lấy tt loại sản phẩm, sản phẩm 
CREATE PROCEDURE sp_GetSanPhamWithLoai
AS
BEGIN
    SELECT 
        sp.MaSanPham,
        sp.TenSanPham,
        loai.TenLoai,
        loai.MoTa AS MoTaLoai,
        sp.DonViTinh,
        sp.DonGia,
        sp.HanSuDung,
        sp.SoLuongTon
    FROM SanPham sp
    JOIN LoaiSanPham loai ON sp.MaLoaiSanPham = loai.MaLoaiSanPham
    WHERE sp.TrangThai = 1
END
--SP lấy sản phẩm theo loại 
CREATE PROCEDURE sp_GetSanPhamByLoai
    @MaLoaiSanPham CHAR(20)
AS
BEGIN
    SELECT 
        sp.MaSanPham,
        sp.TenSanPham,
        lsp.TenLoai,
        lsp.MoTa AS MoTaLoai,
        sp.DonViTinh,
        sp.DonGia,
        sp.HanSuDung,
        sp.SoLuongTon
    FROM SanPham sp
    JOIN LoaiSanPham lsp ON sp.MaLoaiSanPham = lsp.MaLoaiSanPham
    WHERE sp.MaLoaiSanPham = @MaLoaiSanPham AND sp.TrangThai = 1;
END;
--Tìm kiếm SP
CREATE PROCEDURE sp_SearchProduct
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT 
        sp.MaSanPham,
        sp.TenSanPham,
        loai.TenLoai,
        loai.MoTa AS MoTaLoai,
        sp.DonViTinh,
        sp.DonGia,
        sp.HanSuDung,
        sp.SoLuongTon
    FROM SanPham sp
    JOIN LoaiSanPham loai ON sp.MaLoaiSanPham = loai.MaLoaiSanPham
    WHERE sp.TenSanPham LIKE '%' + @Keyword + '%'
    AND sp.TrangThai = 1
END
--Lấy tên loại thú cưng
CREATE PROCEDURE sp_GetThuCungWithTenLoai
AS
BEGIN
    SELECT 
        tc.MaThuCung,
        tc.TenThuCung,
        tc.MaLoaiThuCung,
        lt.TenLoai,           
        tc.Giong,
        tc.NgaySinh,
        tc.GioiTinh,
        tc.MauSac,
        tc.CanNang,
        tc.AnhDaiDien,
        tc.MaChuNuoi,
        cn.HoTen       
    FROM 
        ThuCung tc
    INNER JOIN 
        LoaiThuCung lt ON tc.MaLoaiThuCung = lt.MaLoaiThuCung
    INNER JOIN 
        ChuNuoi cn ON tc.MaChuNuoi = cn.MaChuNuoi
END
--Tạo mã thú cưng tự động
CREATE PROCEDURE sp_CreatePetCode
    @TenThuCung NVARCHAR(100)
AS
BEGIN
    DECLARE @PetCode VARCHAR(20);
    DECLARE @CurrentDateTime VARCHAR(14); -- Định dạng 'yyMMddHHmmss'
    
    -- Tạo mã theo định dạng TCyyMMddHHmmss
    SET @CurrentDateTime = CONVERT(VARCHAR, GETDATE(), 12) + RIGHT('00' + CAST(DATEPART(SECOND, GETDATE()) AS VARCHAR(2)), 2);
    SET @PetCode = 'TC' + @CurrentDateTime;

    -- Trả về mã thú cưng mới
    SELECT @PetCode AS NewPetCode;
END
--Tìm kiếm thú cưng
CREATE PROCEDURE sp_SearchPet
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT 
        tc.MaThuCung,
        tc.TenThuCung,
        tc.MaLoaiThuCung,
        lt.TenLoai,           
        tc.Giong,
        tc.NgaySinh,
        tc.GioiTinh,
        tc.MauSac,
        tc.CanNang,
        tc.AnhDaiDien,
        tc.MaChuNuoi,
        cn.HoTen 
    FROM ThuCung tc
    JOIN LoaiThuCung lt ON tc.MaLoaiThuCung = lt.MaLoaiThuCung
    JOIN ChuNuoi cn ON tc.MaChuNuoi = cn.MaChuNuoi
    WHERE tc.TenThuCung LIKE N'%' + @Keyword + '%'
END
--Tạo mã CN tự động
CREATE PROCEDURE sp_CreateOwnerID
AS
BEGIN
    DECLARE @OwnerID VARCHAR(20);
    DECLARE @CurrentDateTime VARCHAR(14); -- Định dạng yyMMddHHmmss

    -- Lấy thời gian hiện tại theo định dạng yyMMddHHmmss
    SET @CurrentDateTime = CONVERT(VARCHAR, GETDATE(), 12) + RIGHT('00' + CAST(DATEPART(SECOND, GETDATE()) AS VARCHAR(2)), 2);

    -- Tạo mã khách hàng: KHyyMMddHHmmss
    SET @OwnerID = 'KH' + @CurrentDateTime;

    -- Trả về mã khách hàng mới
    SELECT @OwnerID AS NewCustomerCode;
END
-- SP tạo mã DV tự động
CREATE PROCEDURE sp_CreateServiceID
AS
BEGIN
    DECLARE @ServiceID VARCHAR(20);
    DECLARE @CurrentDateTime VARCHAR(14); -- yyMMddHHmmss

    -- Lấy thời gian hiện tại theo định dạng yyMMddHHmmss
    SET @CurrentDateTime = CONVERT(VARCHAR, GETDATE(), 12) + RIGHT('00' + CAST(DATEPART(SECOND, GETDATE()) AS VARCHAR(2)), 2)

    -- Tạo mã dịch vụ: DVyyMMddHHmmss
    SET @ServiceID = 'DV' + @CurrentDateTime;

    -- Trả về mã
    SELECT @ServiceID AS NewServiceCode;
END;

-- SP Lấy tên loại DV
CREATE PROCEDURE sp_GetAllDichVuWithLoai
AS
BEGIN
    SELECT 
        dv.MaDichVu,
        dv.TenDichVu,
        dv.MoTa,
        dv.GiaTien,
        ldv.TenLoai
    FROM DichVu dv
    LEFT JOIN LoaiDichVu ldv ON dv.MaLoaiDichVu = ldv.MaLoaiDichVu;
END;
-- SP lấy DV theo loại
CREATE PROCEDURE sp_GetDichVuByLoai
    @MaLoaiDichVu CHAR(20)
AS
BEGIN
    SELECT 
        dv.MaDichVu,
        dv.TenDichVu,
        dv.MoTa,
        dv.GiaTien,
        ldv.TenLoai
    FROM DichVu dv
    INNER JOIN LoaiDichVu ldv ON dv.MaLoaiDichVu = ldv.MaLoaiDichVu
    WHERE dv.MaLoaiDichVu = @MaLoaiDichVu;
END;

-- SP tìm kiếm DV 
CREATE PROCEDURE sp_SearchDichVuByTen
    @Keyword NVARCHAR(100)
AS
BEGIN
    SELECT 
        dv.MaDichVu,
        dv.TenDichVu,
        dv.MoTa,
        dv.GiaTien,
        ldv.TenLoai
    FROM DichVu dv
    LEFT JOIN LoaiDichVu ldv ON dv.MaLoaiDichVu = ldv.MaLoaiDichVu
    WHERE dv.TenDichVu LIKE '%' + @Keyword + '%';
END;
--Tạo mã DV đặt
CREATE PROCEDURE sp_CreateServiceOrdeID
AS
BEGIN
    DECLARE @ServiceOrderID VARCHAR(20);
    DECLARE @CurrentDateTime VARCHAR(14);  -- yyMMddHHmmss

    -- Lấy thời gian hiện tại theo định dạng yyMMddHHmmss
    SET @CurrentDateTime = CONVERT(VARCHAR, GETDATE(), 12) + RIGHT('00' + CAST(DATEPART(SECOND, GETDATE()) AS VARCHAR(2)), 2);

    -- Tạo mã dịch vụ đặt: DVDatyyMMddHHmmss
    SET @ServiceOrderID = 'DDV' + @CurrentDateTime;

    -- Trả về mã dịch vụ đặt mới
    SELECT @ServiceOrderID AS NewServiceOrderCode;
END;
-- SP chi tiết DV đặt
CREATE PROCEDURE sp_GetChiTietDichVuDat
    @MaChuNuoi CHAR(20),
    @NgayDat DATE = NULL,
    @TimKiem NVARCHAR(100) = NULL
AS
BEGIN
    SELECT 
        dvd.MaDichVuDat,
        dv.TenDichVu,
        dv.GiaTien,
        ldv.TenLoai,
        tc.TenThuCung,
        cn.HoTen,
        dvd.NgayDat,
        dvd.TrangThai
    FROM DichVuDat dvd
    INNER JOIN DichVu dv ON dvd.MaDichVu = dv.MaDichVu
    INNER JOIN LoaiDichVu ldv ON dv.MaLoaiDichVu = ldv.MaLoaiDichVu
    INNER JOIN ThuCung tc ON dvd.MaThuCung = tc.MaThuCung
    INNER JOIN ChuNuoi cn ON tc.MaChuNuoi = cn.MaChuNuoi
    WHERE 
        cn.MaChuNuoi = @MaChuNuoi
        AND (@NgayDat IS NULL OR CAST(dvd.NgayDat AS DATE) = @NgayDat)
        AND (@TimKiem IS NULL OR tc.TenThuCung LIKE N'%' + @TimKiem + N'%');
END

EXEC sp_GetChiTietDichVuDat @MaChuNuoi = 'KH001', @NgayDat = NULL, @TimKiem = NULL;

-- SP tạo mã KM
CREATE PROCEDURE sp_CreatePromotionID
AS
BEGIN
    DECLARE @PromotionID VARCHAR(20);
    DECLARE @CurrentDateTime VARCHAR(14); -- Định dạng yyMMddHHmmss

    -- Lấy thời gian hiện tại theo định dạng yyMMddHHmmss
    SET @CurrentDateTime = CONVERT(VARCHAR, GETDATE(), 12) + RIGHT('00' + CAST(DATEPART(SECOND, GETDATE()) AS VARCHAR(2)), 2);

    -- Tạo mã khuyến mãi: KMyyMMddHHmmss
    SET @PromotionID = 'KM' + @CurrentDateTime;

    -- Trả về mã khuyến mãi mới
    SELECT @PromotionID AS NewPromotionCode;
END
--sp tạo mã nhà cung cấp
CREATE PROCEDURE sp_CreateSupplierID
AS
BEGIN
    DECLARE @SupplierID VARCHAR(20);
    DECLARE @CurrentDateTime VARCHAR(14); -- Định dạng yyMMddHHmmss

    -- Lấy thời gian hiện tại theo định dạng yyMMddHHmmss
    SET @CurrentDateTime = CONVERT(VARCHAR, GETDATE(), 12) + RIGHT('00' + CAST(DATEPART(SECOND, GETDATE()) AS VARCHAR(2)), 2);

    -- Tạo mã nhà cung cấp: NCCyyMMddHHmmss
    SET @SupplierID = 'NCC' + @CurrentDateTime;

    -- Trả về mã khuyến mãi mới
    SELECT @SupplierID AS NewPromotionCode;
END
--sp thống kê doanh thu
CREATE PROCEDURE sp_ThongKeDoanhThu
    @FromDate DATE,
    @ToDate DATE,
    @Kieu NVARCHAR(10) -- 'Ngày', 'Tháng', 'Năm'
AS
BEGIN
    SET NOCOUNT ON;

    IF @Kieu = N'Ngày'
    BEGIN
        SELECT 
            CONVERT(varchar(10), NgayLap, 103) AS NhomThoiGian,  -- dd/MM/yyyy
            SUM(ThanhTien) AS TongTien
        FROM HoaDon
        WHERE NgayLap >= @FromDate AND NgayLap < DATEADD(DAY, 1, @ToDate)
        GROUP BY NgayLap
        ORDER BY MIN(NgayLap)
    END
    ELSE IF @Kieu = N'Tháng'
    BEGIN
        SELECT 
            RIGHT('00' + CAST(MONTH(NgayLap) AS VARCHAR(2)), 2) + '/' + CAST(YEAR(NgayLap) AS VARCHAR(4)) AS NhomThoiGian,
            SUM(ThanhTien) AS TongTien
        FROM HoaDon
        WHERE NgayLap BETWEEN @FromDate AND @ToDate
        GROUP BY YEAR(NgayLap), MONTH(NgayLap)
        ORDER BY YEAR(NgayLap), MONTH(NgayLap)
    END
    ELSE IF @Kieu = N'Năm'
    BEGIN
        SELECT 
            CAST(YEAR(NgayLap) AS VARCHAR(4)) AS NhomThoiGian,
            SUM(ThanhTien) AS TongTien
        FROM HoaDon
        WHERE NgayLap BETWEEN @FromDate AND @ToDate
        GROUP BY YEAR(NgayLap)
        ORDER BY YEAR(NgayLap)
    END
    ELSE
    BEGIN
        -- Trả về kết quả rỗng nếu kieu không hợp lệ
        SELECT CAST('' AS VARCHAR(50)) AS NhomThoiGian, 0 AS TongTien WHERE 1=0;
    END
END
--sp Thống kê nhập hàng
CREATE PROC sp_ThongKeNhapHang
	@FromDate DATE,
	@ToDate DATE,
	@Kieu NVARCHAR(10) --Ngày, Tháng, Năm
AS
BEGIN
	SET NOCOUNT ON;

	IF @Kieu = N'Ngày'
    BEGIN
        SELECT 
            CONVERT(varchar(10), pn.NgayNhap, 103) AS NhomThoiGian,
            SUM(ctpn.SoLuong * ctpn.DonGiaNhap) AS TongTien
        FROM PhieuNhap pn
        JOIN ChiTietPhieuNhap ctpn ON pn.MaPhieuNhap = ctpn.MaPhieuNhap
        WHERE pn.NgayNhap >= @FromDate AND pn.NgayNhap < DATEADD(DAY, 1, @ToDate)
        GROUP BY pn.NgayNhap
        ORDER BY MIN(pn.NgayNhap)
    END
    ELSE IF @Kieu = N'Tháng'
    BEGIN
        SELECT 
            RIGHT('00' + CAST(MONTH(pn.NgayNhap) AS VARCHAR(2)), 2) + '/' + CAST(YEAR(pn.NgayNhap) AS VARCHAR(4)) AS NhomThoiGian,
            SUM(ctpn.SoLuong * ctpn.DonGiaNhap) AS TongTien
        FROM PhieuNhap pn
        JOIN ChiTietPhieuNhap ctpn ON pn.MaPhieuNhap = ctpn.MaPhieuNhap
        WHERE pn.NgayNhap BETWEEN @FromDate AND @ToDate
        GROUP BY YEAR(pn.NgayNhap), MONTH(pn.NgayNhap)
        ORDER BY YEAR(pn.NgayNhap), MONTH(pn.NgayNhap)
    END
    ELSE IF @Kieu = N'Năm'
    BEGIN
        SELECT 
            CAST(YEAR(pn.NgayNhap) AS VARCHAR(4)) AS NhomThoiGian,
            SUM(ctpn.SoLuong * ctpn.DonGiaNhap) AS TongTien
        FROM PhieuNhap pn
        JOIN ChiTietPhieuNhap ctpn ON pn.MaPhieuNhap = ctpn.MaPhieuNhap
        WHERE pn.NgayNhap BETWEEN @FromDate AND @ToDate
        GROUP BY YEAR(pn.NgayNhap)
        ORDER BY YEAR(pn.NgayNhap)
    END
    ELSE
    BEGIN
        SELECT CAST('' AS VARCHAR(50)) AS NhomThoiGian, 0 AS TongTien WHERE 1=0;
    END
END