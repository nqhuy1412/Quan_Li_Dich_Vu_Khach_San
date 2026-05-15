--Đồ án nhóm 1 

Create database QLKS
Use QLKS

--Tạo bảng dữ liệu
-- 1. KhachHang

CREATE TABLE KhachHang (
    MaKH char(5) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE CHECK (NgaySinh <= GETDATE()),
    GioiTinh NVARCHAR(10) CHECK (GioiTinh IN (N'Nam', N'Nữ')),
    CMND_CCCD NVARCHAR(20) UNIQUE NOT NULL,
    SoDienThoai NVARCHAR(15) UNIQUE,
    DiaChi NVARCHAR(200)
);

-- 2. LoaiDichVu
CREATE TABLE LoaiDichVu (
    MaLoaiDV char(5) PRIMARY KEY,
    TenLoai NVARCHAR(100) UNIQUE NOT NULL,
    MoTa NVARCHAR(200)
);

-- 3. DichVu
CREATE TABLE DichVu (
    MaDV char(5) PRIMARY KEY,
    TenDV NVARCHAR(100) UNIQUE NOT NULL,
    GiaDV DECIMAL(12,2) CHECK (GiaDV >= 0),
    MoTa NVARCHAR(200),
    GioPhucVu NVARCHAR(50) NOT NULL,
    TrangThai NVARCHAR(20) DEFAULT N'Còn' CHECK (TrangThai IN (N'Còn', N'Hết')),
    MaLoaiDV char(5) FOREIGN KEY REFERENCES LoaiDichVu(MaLoaiDV)
);


-- 4. PhieuDichVu
CREATE TABLE PhieuDichVu (
    MaPhieuDV char(5) PRIMARY KEY,
    MaKH char(5) FOREIGN KEY REFERENCES KhachHang(MaKH),
    NgaySuDung DATE NOT NULL,
    GhiChu NVARCHAR(200)
);

--5. Chức vụ
CREATE TABLE ChucVu (
    MaCV CHAR(5) PRIMARY KEY,
    TenCV NVARCHAR(50) UNIQUE NOT NULL
);

-- 6. NhanVien
CREATE TABLE NhanVien (
    MaNV char(5) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE CHECK (NgaySinh <= GETDATE()),
    SoDienThoai NVARCHAR(15) UNIQUE,
    DiaChi NVARCHAR(200),
    Luong DECIMAL(18,2) CHECK (Luong >= 0),
	MaCV CHAR(5) FOREIGN KEY REFERENCES ChucVu(MaCV)
);

-- 7. CaLamViec
CREATE TABLE CaLamViec (
    MaCa char(5) PRIMARY KEY,
    MaNV char(5) FOREIGN KEY REFERENCES NhanVien(MaNV),
    NgayLam DATE NOT NULL,
    GioBatDau TIME NOT NULL,
    GioKetThuc TIME NOT NULL
);
-- 8. ChiTietDichVu
CREATE TABLE ChiTietDichVu (
    MaChiTietDV char(5) PRIMARY KEY,
    MaPhieuDV char(5) FOREIGN KEY REFERENCES PhieuDichVu(MaPhieuDV),
    MaDV char(5) FOREIGN KEY REFERENCES DichVu(MaDV),
    MaNV char(5) FOREIGN KEY REFERENCES NhanVien(MaNV),   
    SoLuong INT CHECK (SoLuong > 0),
    GiamGia INT DEFAULT 0 CHECK (GiamGia BETWEEN 0 AND 100),
    TinhTrang NVARCHAR(10) DEFAULT N'Còn' CHECK (TinhTrang IN (N'Còn', N'Hết'))
);

-- 9. ThanhToanDV
CREATE TABLE ThanhToanDV (
    MaThanhToanDV char(5) PRIMARY KEY,
    MaPhieuDV char(5) FOREIGN KEY REFERENCES PhieuDichVu(MaPhieuDV),
    NgayThanhToan DATE NOT NULL,
    TongTien DECIMAL(18,2) CHECK (TongTien >= 0),
    PhuongThucTT NVARCHAR(20) CHECK (PhuongThucTT IN (N'Tiền mặt', N'Thẻ', N'Chuyển khoản')),
    TrangThai NVARCHAR(20) DEFAULT N'Chưa trả' CHECK (TrangThai IN (N'Đã trả', N'Chưa trả'))
);

-- 10. KhuyenMai
CREATE TABLE KhuyenMai (
    MaKM char(5) PRIMARY KEY,
    TenKM NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(200),
    GiaTriGiam INT CHECK (GiaTriGiam BETWEEN 0 AND 100),
    NgayBatDau DATE NOT NULL,
    NgayKetThuc DATE NOT NULL,
    MaKH char(5) FOREIGN KEY REFERENCES KhachHang(MaKH),
	TrangThai NVARCHAR(20) CHECK (TrangThai IN (N'Đang áp dụng', N'Hết hạn')),
	MaDV char(5) NULL FOREIGN KEY REFERENCES DichVu(MaDV)
);


-- 11. KhoVatTu
CREATE TABLE KhoVatTu (
    MaVT char(5) PRIMARY KEY,
    TenVT NVARCHAR(100) UNIQUE NOT NULL,
    SoLuongTon INT DEFAULT 0 CHECK (SoLuongTon >= 0),
    DonViTinh NVARCHAR(20) NOT NULL,
    NgayNhap DATE NOT NULL,
    HanSuDung DATE NULL,
    NhaCungCap NVARCHAR(100),
    MaChiTietDV char(5) FOREIGN KEY REFERENCES ChiTietDichVu(MaChiTietDV) 
);

--12. Đăng nhập
CREATE TABLE DangNhap (
    MaUser CHAR(5) PRIMARY KEY,
    TenDangNhap NVARCHAR(50) UNIQUE NOT NULL,
    MatKhau NVARCHAR(60) NOT NULL,
    MaCV CHAR(5) FOREIGN KEY REFERENCES ChucVu(MaCV)
);

--13. Đăng kí
CREATE TABLE DangKi (
    MaUser CHAR(5) FOREIGN KEY REFERENCES DangNhap(MaUser),
    HoTen NVARCHAR(50) NOT NULL,
    Email NVARCHAR(50) UNIQUE NOT NULL,
    SoDienThoai NVARCHAR(15),
    MaCV CHAR(5) FOREIGN KEY REFERENCES ChucVu(MaCV)
);

--14. Mẫu Ca 
CREATE TABLE MauCa (
    MaCaMau CHAR(5) PRIMARY KEY,
    TenCa NVARCHAR(100) NOT NULL,
    GioBatDau TIME NOT NULL,
    GioKetThuc TIME NOT NULL,
    MoTa NVARCHAR(200)
);
-- 15 Ca hằng ngày một ca thuộc mẫu trên một ngày cụ thể
CREATE TABLE CaHangNgay (
    MaCaHang CHAR(20) PRIMARY KEY,   
    MaCaMau CHAR(5) NOT NULL REFERENCES MauCa(MaCaMau),
    Ngay DATE NOT NULL,
    SoLuongChoPhep INT NULL,        
    CONSTRAINT UQ_CaHangNgay UNIQUE (MaCaMau, Ngay)
);

-- 16 Đăng kí ca
CREATE TABLE DangKyCa (
    MaDK CHAR(8) PRIMARY KEY,      
    MaNV CHAR(5) NOT NULL REFERENCES NhanVien(MaNV),
    MaCaHang CHAR(20) NOT NULL REFERENCES CaHangNgay(MaCaHang),
    NgayDangKy DATETIME2 DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_DangKy UNIQUE (MaNV, MaCaHang)  
);


CREATE TRIGGER trg_TinhTongTienThanhToan
ON ThanhToanDV
AFTER INSERT
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaPhieuDV char(5);
    DECLARE @MaKH char(5);
    DECLARE @NgayThanhToan DATE;
    
    SELECT @MaPhieuDV = i.MaPhieuDV, @NgayThanhToan = i.NgayThanhToan FROM inserted i;
    SELECT @MaKH = MaKH FROM PhieuDichVu WHERE MaPhieuDV = @MaPhieuDV;
    DECLARE @TongTienGoc DECIMAL(18,2);

    SELECT @TongTienGoc = SUM(dv.GiaDV * ctdv.SoLuong)
    FROM ChiTietDichVu ctdv
    JOIN DichVu dv ON dv.MaDV = ctdv.MaDV
    WHERE ctdv.MaPhieuDV = @MaPhieuDV;
    DECLARE @GiamGiaKhuyenMai DECIMAL(18,2);
    
    SELECT TOP 1 @GiamGiaKhuyenMai = ISNULL(km.GiaTriGiam, 0) / 100.0
    FROM KhuyenMai km
    WHERE km.MaKH = @MaKH 
      AND @NgayThanhToan BETWEEN km.NgayBatDau AND km.NgayKetThuc
      AND km.TrangThai = N'Đang áp dụng'
      AND (
          km.MaDV IS NULL 
          OR km.MaDV IN (
              SELECT ctdv.MaDV 
              FROM ChiTietDichVu ctdv 
              WHERE ctdv.MaPhieuDV = @MaPhieuDV
          )
      )
    ORDER BY km.GiaTriGiam DESC;

    IF @GiamGiaKhuyenMai IS NULL
        SET @GiamGiaKhuyenMai = 0;
    UPDATE tt
    SET tt.TongTien = @TongTienGoc * (1 - @GiamGiaKhuyenMai)
    FROM ThanhToanDV tt
    INNER JOIN inserted i ON tt.MaPhieuDV = i.MaPhieuDV;
END;
GO
-----------------------------------------------------------------
IF OBJECT_ID('trg_TinhTongTienThanhToan', 'TR') IS NOT NULL
    DROP TRIGGER trg_TinhTongTienThanhToan;
GO


--Thêm dữ liệu vào bản
-- 1. KhachHang
INSERT INTO KhachHang VALUES
('KH001', N'Nguyễn Văn A', '1990-05-10', N'Nam', '111111111', '0909000001', N'Hà Nội'),
('KH002', N'Trần Thị B', '1992-03-15', N'Nữ', '222222222', '0909000002', N'Hồ Chí Minh'),
('KH003', N'Lê Văn C', '1988-07-21', N'Nam', '333333333', '0909000003', N'Đà Nẵng'),
('KH004', N'Phạm Thị D', '1995-09-09', N'Nữ', '444444444', '0909000004', N'Huế'),
('KH005', N'Hoàng Văn E', '1991-11-01', N'Nam', '555555555', '0909000005', N'Hải Phòng'),
('KH006', N'Đỗ Thị F', '1993-06-25', N'Nữ', '666666666', '0909000006', N'Quảng Ninh'),
('KH007', N'Ngô Văn G', '1989-01-12', N'Nam', '777777777', '0909000007', N'Cần Thơ'),
('KH008', N'Vũ Thị H', '1996-12-30', N'Nữ', '888888888', '0909000008', N'Nha Trang'),
('KH009', N'Bùi Văn I', '1994-04-04', N'Nam', '999999999', '0909000009', N'Đà Lạt'),
('KH010', N'Đặng Thị K', '1997-08-18', N'Nữ', '101010101', '0909000010', N'Phú Quốc');

-- 2. LoaiDichVu
INSERT INTO LoaiDichVu VALUES
('LDV01', N'Spa', N'Dịch vụ làm đẹp'),
('LDV02', N'Gym', N'Trung tâm thể hình'),
('LDV03', N'Buffet', N'Ăn uống tự chọn'),
('LDV04', N'Thuê xe', N'Dịch vụ cho thuê xe du lịch'),
('LDV05', N'Giặt ủi', N'Dịch vụ giặt ủi quần áo'),
('LDV06', N'Bar', N'Dịch vụ quầy bar'),
('LDV07', N'Hồ bơi', N'Dịch vụ bể bơi'),
('LDV08', N'Karaoke', N'Giải trí karaoke'),
('LDV09', N'Massage', N'Dịch vụ thư giãn'),
('LDV10', N'Cafe', N'Quán cafe khách sạn');

--3 Chức vụ
INSERT INTO ChucVu (MaCV, TenCV)
VALUES 
('CV001', N'Quản trị viên'),
('CV002', N'Quản lí'),
('CV004', N'Nhân viên phục vụ'),
('CV005', N'Khách hàng');

-- 4. NhanVien
INSERT INTO NhanVien VALUES
('NV001', N'Nguyễn Văn L', '1995-02-10', '0911111111', N'Hà Nội', 8000000, 'CV001'),
('NV002', N'Trần Thị M', '1988-07-22', '0922222222', N'Hồ Chí Minh', 15000000, 'CV002'),
('NV003', N'Lê Văn N', '1997-10-05', '0933333333', N'Đà Nẵng', 6000000, 'CV002'),
('NV004', N'Phạm Thị O', '1993-03-15', '0944444444', N'Hải Phòng', 10000000, 'CV004'),
('NV005', N'Hoàng Văn P', '1990-11-20', '0955555555', N'Hà Nội', 7000000, 'CV004'),
('NV006', N'Đỗ Thị Q', '1996-08-12', '0966666666', N'Huế', 6500000, 'CV004'),
('NV007', N'Ngô Văn R', '1992-01-19', '0977777777', N'Nha Trang', 6200000, 'CV004'),
('NV008', N'Vũ Thị S', '1994-12-25', '0988888888', N'Cần Thơ', 6800000, 'CV004'),
('NV009', N'Bùi Văn T', '1991-05-05', '0999999999', N'Quảng Ninh', 6000000, 'CV004'),
('NV010', N'Đặng Thị U', '1998-09-09', '0901010101', N'Đà Lạt', 6200000, 'CV004');

-- 5. DichVu
INSERT INTO DichVu VALUES
('DV001', N'Massage Thái', 300000, N'Thư giãn toàn thân', N'08h-22h', N'Còn', 'LDV01'),
('DV002', N'Xông hơi Sauna', 200000, N'Xông hơi thư giãn', N'08h-20h', N'Còn', 'LDV01'),
('DV003', N'Tập Gym', 150000, N'Phòng tập hiện đại', N'06h-22h', N'Còn', 'LDV02'),
('DV004', N'Buffet Sáng', 250000, N'Buffet đa dạng món', N'06h-09h', N'Còn', 'LDV03'),
('DV005', N'Thuê xe 4 chỗ', 500000, N'Thuê xe du lịch 4 chỗ', N'24/24', N'Còn', 'LDV04'),
('DV006', N'Giặt ủi nhanh', 100000, N'Giặt và ủi lấy ngay', N'08h-18h', N'Còn', 'LDV05'),
('DV007', N'Cocktail Bar', 180000, N'Đồ uống tại quầy bar', N'18h-23h', N'Còn', 'LDV06'),
('DV008', N'Hồ bơi ngoài trời', 120000, N'Hồ bơi sạch sẽ', N'06h-21h', N'Còn', 'LDV07'),
('DV009', N'Karaoke phòng VIP', 400000, N'Phòng karaoke cao cấp', N'14h-00h', N'Còn', 'LDV08'),
('DV010', N'Cà phê Capuccino', 80000, N'Pha chế Ý', N'07h-23h', N'Còn', 'LDV10'),
('DV011', N'Massage đá nóng', 350000, N'Thư giãn với đá nóng thiên nhiên', N'08h-22h', N'Còn', 'LDV09'),
('DV012', N'Huấn luyện cá nhân', 500000, N'Tập cùng huấn luyện viên riêng', N'06h-21h', N'Còn', 'LDV02'),
('DV013', N'Buffet tối hải sản', 450000, N'Hải sản tươi ngon mỗi tối', N'18h-22h', N'Còn', 'LDV03'),
('DV014', N'Thuê xe 7 chỗ', 700000, N'Thuê xe du lịch 7 chỗ', N'24/24', N'Còn', 'LDV04'),
('DV015', N'Giặt ủi cao cấp', 150000, N'Giặt hấp cho quần áo sang trọng', N'08h-18h', N'Còn', 'LDV05'),
('DV016', N'Rượu vang đỏ', 250000, N'Phục vụ tại quầy bar', N'18h-23h', N'Còn', 'LDV06'),
('DV017', N'Hồ bơi trong nhà', 130000, N'Hồ bơi ấm quanh năm', N'06h-21h', N'Còn', 'LDV07'),
('DV018', N'Phòng karaoke thường', 250000, N'Phòng karaoke tiêu chuẩn', N'14h-00h', N'Còn', 'LDV08'),
('DV019', N'Cà phê mocha', 85000, N'Đậm đà vị socola', N'07h-23h', N'Còn', 'LDV10'),
('DV020', N'Gói chăm sóc da mặt', 400000, N'Dưỡng da chuyên sâu', N'09h-20h', N'Còn', 'LDV01');

-- 6. PhieuDichVu
INSERT INTO PhieuDichVu VALUES
('PDV01', 'KH001', '2025-09-10', N'Dùng thử dịch vụ'),
('PDV02', 'KH002', '2025-09-11', N'Khách VIP'),
('PDV03', 'KH003', '2025-09-12', N'Khách đoàn'),
('PDV04', 'KH004', '2025-09-12', N'Khách nước ngoài'),
('PDV05', 'KH005', '2025-09-13', N'Dịch vụ khuyến mãi'),
('PDV06', 'KH006', '2025-09-13', N'Khách thường'),
('PDV07', 'KH007', '2025-09-14', N'Sử dụng nhiều dịch vụ'),
('PDV08', 'KH008', '2025-09-14', N'Dịch vụ combo'),
('PDV09', 'KH009', '2025-09-15', N'Khách công ty'),
('PDV10', 'KH010', '2025-09-15', N'Khách hội nghị');

-- 7. ChiTietDichVu
INSERT INTO ChiTietDichVu VALUES
('CT001', 'PDV01', 'DV001', 'NV006', 2, 10, N'Còn'),
('CT002', 'PDV02', 'DV002', 'NV006', 1, 0, N'Còn'),
('CT003', 'PDV03', 'DV003', 'NV007', 3, 5, N'Còn'),
('CT004', 'PDV04', 'DV004', 'NV003', 2, 0, N'Hết'),
('CT005', 'PDV05', 'DV005', 'NV005', 1, 15, N'Còn'),
('CT006', 'PDV06', 'DV006', 'NV009', 4, 0, N'Còn'),
('CT007', 'PDV07', 'DV007', 'NV008', 2, 0, N'Còn'),
('CT008', 'PDV08', 'DV008', 'NV005', 1, 0, N'Còn'),
('CT009', 'PDV09', 'DV009', 'NV003', 5, 20, N'Còn'),
('CT010', 'PDV10', 'DV010', 'NV010', 2, 0, N'Còn');

-- 8. ThanhToanDV
INSERT INTO ThanhToanDV (MaThanhToanDV, MaPhieuDV, NgayThanhToan, PhuongThucTT, TrangThai)
VALUES
('TT001', 'PDV01', '2025-09-10', N'Tiền mặt', N'Đã trả'),
('TT002', 'PDV02', '2025-09-11', N'Thẻ', N'Đã trả'),
('TT003', 'PDV03', '2025-09-12', N'Tiền mặt', N'Chưa trả'),
('TT004', 'PDV04', '2025-09-12', N'Thẻ', N'Đã trả'),
('TT005', 'PDV05', '2025-09-13', N'Chuyển khoản', N'Đã trả'),
('TT006', 'PDV06', '2025-09-13', N'Tiền mặt', N'Chưa trả'),
('TT007', 'PDV07', '2025-09-14', N'Thẻ', N'Đã trả'),
('TT008', 'PDV08', '2025-09-14', N'Tiền mặt', N'Chưa trả'),
('TT009', 'PDV09', '2025-09-15', N'Chuyển khoản', N'Đã trả'),
('TT010', 'PDV10', '2025-09-15', N'Tiền mặt', N'Chưa trả');

-- 9. KhuyenMai

INSERT INTO KhuyenMai VALUES
('KM001', N'Giảm giá Spa', N'Giảm 20% cho dịch vụ Spa', 20, '2025-09-01', '2025-09-15', 'KH001', N'Hết hạn', 'DV001'),
('KM002', N'Giảm Buffet', N'Buffet sáng giảm 10%', 10, '2025-09-05', '2025-09-20', 'KH001', N'Hết hạn', 'DV004'),
('KM003', N'Khuyến mãi Gym', N'Giảm giá 15% tập Gym', 15, '2025-09-10', '2025-12-30', 'KH002', N'Đang áp dụng', 'DV003'),
('KM004', N'Thuê xe ưu đãi', N'Giảm 25% thuê xe 4 chỗ', 25, '2025-09-12', '2025-12-25', 'KH003', N'Đang áp dụng', 'DV005'),
('KM005', N'Giảm giặt ủi', N'Giảm 30% dịch vụ giặt ủi', 30, '2025-09-15', '2026-01-28', 'KH004', N'Đang áp dụng', 'DV006'),
('KM006', N'Buffet cuối tuần', N'Buffet hải sản giảm 20% ', 20, '2025-09-20', '2026-01-27', 'KH005', N'Đang áp dụng', 'DV013'),
('KM007', N'Giảm Massage', N'Massage đá nóng giảm 15%', 15, '2025-09-01', '2025-09-10', 'KH006', N'Hết hạn', 'DV011'),
('KM008', N'Tặng nước uống', N'Giảm 5% khi dùng Buffet hải sản', 5, '2025-12-05', '2025-09-30', 'KH007', N'Đang áp dụng', 'DV013'),
('KM009', N'Giảm giá Karaoke', N'Giảm 40% dịch vụ Karaoke', 40, '2025-09-18', '2025-12-28', 'KH008', N'Đang áp dụng', 'DV018'),
('KM010', N'Khuyến mãi Hồ bơi', N'Giảm 50% vé hồ bơi', 50, '2025-09-10', '2025-09-20', 'KH009', N'Hết hạn', 'DV008');

-- 10. CaLamViec
INSERT INTO CaLamViec VALUES
('CA001', 'NV001', '2025-09-10', '08:00', '16:00'),
('CA002', 'NV002', '2025-09-10', '09:00', '17:00'),
('CA003', 'NV003', '2025-09-10', '14:00', '22:00'),
('CA004', 'NV004', '2025-09-11', '08:00', '16:00'),
('CA005', 'NV005', '2025-09-11', '20:00', '06:00'),
('CA006', 'NV006', '2025-09-11', '10:00', '18:00'),
('CA007', 'NV007', '2025-09-12', '06:00', '14:00'),
('CA008', 'NV008', '2025-09-12', '14:00', '22:00'),
('CA009', 'NV009', '2025-09-13', '08:00', '16:00'),
('CA010', 'NV010', '2025-09-13', '09:00', '17:00');


-- 11. KhoVatTu
INSERT INTO KhoVatTu VALUES
('VT001', N'Khăn tắm', 200, N'Cái', '2025-09-01', '2026-09-01', N'Công ty Dệt Việt', 'CT001'),
('VT002', N'Xà phòng', 500, N'Bánh', '2025-09-02', '2026-03-01', N'Hóa mỹ phẩm Hà Nội', 'CT002'),
('VT003', N'Shampoo', 300, N'Chai', '2025-09-03', '2026-03-01', N'Hóa mỹ phẩm Sài Gòn', 'CT001'),
('VT004', N'Ga trải giường', 150, N'Cái', '2025-09-04', '2027-09-04', N'May mặc Bình Dương', 'CT004'),
('VT005', N'Gối', 100, N'Cái', '2025-09-05', '2027-09-05', N'Công ty Chăn Ga Nệm', 'CT001'),
('VT006', N'Ly thủy tinh', 250, N'Cái', '2025-09-06', '2027-09-06', N'Pha lê Việt', 'CT007'),
('VT007', N'Khăn giấy', 600, N'Gói', '2025-09-07', '2026-03-07', N'Công ty Giấy Sài Gòn', 'CT004'),
('VT008', N'Nước suối', 1000, N'Chai', '2025-09-08', '2026-09-08', N'Nước khoáng Lavie', 'CT007'),
('VT009', N'Cà phê bột', 80, N'Kg', '2025-09-09', '2026-09-09', N'Trang trại Cà phê Buôn Mê', 'CT010'),
('VT010', N'Trà túi lọc', 200, N'Hộp', '2025-09-10', '2026-09-10', N'Trà Thái Nguyên', 'CT010');

--12 Đăng nhập
INSERT INTO DangNhap (MaUser, TenDangNhap, MatKhau, MaCV)
VALUES
('US001', 'admin01', 'admin@123', 'CV001'),   
('US002', 'quanli01', 'quanli@123', 'CV002'),   
('US004', 'nhanvienphucvu01', 'nhanvien@123', 'CV004'), 
('US005', 'khach01', 'khach@123', 'CV005');   

INSERT INTO MauCa (MaCaMau, TenCa, GioBatDau, GioKetThuc, MoTa)
VALUES
('MC001', N'Ca sáng', '08:00', '16:00', N'Ca làm việc buổi sáng'),
('MC002', N'Ca chiều', '14:00', '22:00', N'Ca làm việc buổi chiều'),
('MC003', N'Ca tối', '20:00', '06:00', N'Ca làm việc buổi tối - qua đêm'),
('MC004', N'Ca trưa', '10:00', '18:00', N'Ca làm việc buổi trưa');


INSERT INTO CaHangNgay (MaCaHang, MaCaMau, Ngay, SoLuongChoPhep)
VALUES
('CH20250910_1', 'MC001', '2025-09-10', 3),
('CH20250910_2', 'MC002', '2025-09-10', 3),
('CH20250910_3', 'MC003', '2025-09-10', 2),
('CH20250911_1', 'MC001', '2025-09-11', 3),
('CH20250911_2', 'MC003', '2025-09-11', 2),
('CH20250911_3', 'MC004', '2025-09-11', 2),
('CH20250912_1', 'MC001', '2025-09-12', 3),
('CH20250912_2', 'MC002', '2025-09-12', 3),
('CH20250913_1', 'MC001', '2025-09-13', 3),
('CH20250913_2', 'MC004', '2025-09-13', 2);


INSERT INTO DangKyCa (MaDK, MaNV, MaCaHang)
VALUES
('DK000001', 'NV001', 'CH20250910_1'),
('DK000002', 'NV002', 'CH20250910_2'),
('DK000003', 'NV001', 'CH20250910_2'),
('DK000004', 'NV001', 'CH20250911_1'),
('DK000005', 'NV002', 'CH20250911_2'),
('DK000006', 'NV003', 'CH20250911_3'),
('DK000007', 'NV004', 'CH20250912_1'),
('DK000008', 'NV005', 'CH20250912_2'),
('DK000009', 'NV001', 'CH20250913_1'),
('DK000010', 'NV010', 'CH20250913_2');

--Các cài đặt chức năng
--------------------------------------------------------Store Proceduce--------------------------------------------------------
--Proc: Thêm mới phiếu dịch vụ + tự động in ra mã phiếu vừa thêm.(Nguyen Quoc Huy)

CREATE PROCEDURE ThemPhieuDichVu
    @MaKH CHAR(5),
    @NgaySuDung DATE,
    @GhiChu NVARCHAR(200)
AS
BEGIN
    DECLARE @NewID CHAR(5);
    DECLARE @SoLuong INT;
    SELECT @SoLuong = COUNT(*) 
    FROM PhieuDichVu;
    SET @NewID = 'PDV' + RIGHT('00' + CONVERT(VARCHAR, @SoLuong + 1), 2);
    INSERT INTO PhieuDichVu (MaPhieuDV, MaKH, NgaySuDung, GhiChu)
    VALUES (@NewID, @MaKH, @NgaySuDung, @GhiChu);
    PRINT N'Đã thêm phiếu dịch vụ mới với mã: ' + @NewID;
    SELECT @NewID AS MaPhieuMoi;
END;
GO

-- 1. Xem số lượng trước khi thêm
SELECT COUNT(*) AS SoLuongTruoc FROM PhieuDichVu;

-- 2. Thực thi procedure (Dùng KH001 có sẵn)
EXEC ThemPhieuDichVu 
    @MaKH = 'KH001',
    @NgaySuDung = '2025-11-28',
    @GhiChu = N'Test';

-- 3. Kiểm tra kết quả (Lấy phiếu mới nhất vừa thêm)
SELECT TOP 1 * FROM PhieuDichVu ORDER BY MaPhieuDV DESC;
GO


-- Stored Procedure Thong Ke So Khach Theo Loai Trong Thang (Nguyễn Thị Quyên)
CREATE PROCEDURE sp_ThongKeSoKhachTheoLoaiTrongThang
@MaLoaiDV CHAR(5),
@Thang INT,
@Nam INT
AS
BEGIN
SET NOCOUNT ON;

IF @MaLoaiDV IS NULL OR LEN(RTRIM(@MaLoaiDV)) = 0
BEGIN
RAISERROR(N'MaLoaiDV không hợp lệ.', 16, 1);
RETURN;
END;

IF @Thang NOT BETWEEN 1 AND 12
BEGIN
RAISERROR(N'Thang phải nằm trong khoảng 1..12.', 16, 1);
RETURN;
END
-- Trả về kết quả: MaLoaiDV, TenLoai, Thang, Nam, SoKhach
SELECT
ldv.MaLoaiDV,
ldv.TenLoai,
@Thang AS Thang,
@Nam AS Nam,
COUNT(DISTINCT pdv.MaKH) AS SoKhach
FROM LoaiDichVu ldv
LEFT JOIN DichVu dv ON dv.MaLoaiDV = ldv.MaLoaiDV
LEFT JOIN ChiTietDichVu ctdv ON ctdv.MaDV = dv.MaDV
LEFT JOIN PhieuDichVu pdv ON pdv.MaPhieuDV = ctdv.MaPhieuDV
WHERE ldv.MaLoaiDV = @MaLoaiDV
AND pdv.NgaySuDung IS NOT NULL
AND MONTH(pdv.NgaySuDung) = @Thang
AND YEAR(pdv.NgaySuDung) = @Nam
GROUP BY ldv.MaLoaiDV, ldv.TenLoai;
END
go

-- Thống kê dịch vụ Spa (LDV01) trong tháng 9 năm 2025
EXEC sp_ThongKeSoKhachTheoLoaiTrongThang @MaLoaiDV = 'LDV01', @Thang = 9, @Nam = 2025;


--Liệt kê danh sách dịch vụ mà 1 khách hàng đã sử dụng trong một ngày. (Trần Trọng Trí)
CREATE PROCEDURE LietKeDichVu_TrongNgay
    @MaKH CHAR(5),
    @NgaySuDung DATE
AS
BEGIN
    SELECT 
        KH.HoTen AS TenKhachHang,
        DV.MaDV, 
        DV.TenDV, 
        DV.GiaDV,
        CTDV.SoLuong,
        CTDV.GiamGia,
        (DV.GiaDV * CTDV.SoLuong * (100 - CTDV.GiamGia) / 100) AS ThanhTien,
        NV.HoTen AS NhanVienPhucVu
    FROM PhieuDichVu PDV
    JOIN ChiTietDichVu CTDV ON PDV.MaPhieuDV = CTDV.MaPhieuDV
    JOIN DichVu DV ON CTDV.MaDV = DV.MaDV
    JOIN KhachHang KH ON PDV.MaKH = KH.MaKH
    JOIN NhanVien NV ON CTDV.MaNV = NV.MaNV
    WHERE PDV.MaKH = @MaKH
      AND PDV.NgaySuDung = @NgaySuDung;
END;
GO

-- Dựa trên dữ liệu mẫu của KH001 ngày 2025-09-10 (Phiếu PDV01).
EXEC LietKeDichVu_TrongNgay 
    @MaKH = 'KH001',
    @NgaySuDung = '2025-09-10';
GO

--Proc cập nhật thông tin khách hàng (Phan Anh Thư)
CREATE PROCEDURE sp_CapNhatThongTinKhachHang
    @MaKH CHAR(5),
    @SoDienThoai NVARCHAR(15) = NULL,
    @DiaChi NVARCHAR(200) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE KhachHang
    SET 
        SoDienThoai = COALESCE(@SoDienThoai, SoDienThoai),
        DiaChi = COALESCE(@DiaChi, DiaChi)
    WHERE MaKH = @MaKH;
END;
GO

EXEC sp_CapNhatThongTinKhachHang @MAKH='KH001', @SoDienThoai='0909123456';
EXEC sp_CapNhatThongTinKhachHang @MAKH='KH002', @DIACHI=N'123 Đường ABC, Quận 1';
EXEC sp_CapNhatThongTinKhachHang @MAKH='KH003', @SoDienThoai='0987654321', @DIACHI=N'456 Đường XYZ, Quận 5';

-- Proc: Tìm khách hàng theo địa chỉ (Hoàng Văn Hoan)
CREATE PROC sp_TimKhachHangTheoDiaChi @DiaChi NVARCHAR(200)
AS
BEGIN
	SELECT MaKH, HoTen, NgaySinh, GioiTinh, SoDienThoai, DiaChi
	FROM KhachHang
	WHERE DiaChi = @DiaChi
END

EXEC sp_TimKhachHangTheoDiaChi @DiaChi = N'Hà Nội'

--------------------------------------------------------Function--------------------------------------------------------

--Funtion: Tính tổng số dịch vụ một khách hàng đã sử dụng từ đầu tháng đến nay.(Nguyen Quoc Huy)
CREATE FUNCTION TongDichVu_TrongThang
(
    @MaKH CHAR(5)
)
RETURNS INT
AS
BEGIN
    DECLARE @Tong INT;

    SELECT @Tong = ISNULL(SUM(SoLuong), 0)
    FROM ChiTietDichVu
    WHERE MaPhieuDV IN (
        SELECT MaPhieuDV
        FROM PhieuDichVu
        WHERE MaKH = @MaKH
          AND NgaySuDung >= DATEADD(DAY, 1 - DAY(GETDATE()), CONVERT(DATE, GETDATE())) -- đầu tháng
          AND NgaySuDung <= CONVERT(DATE, GETDATE()) -- đến hôm nay
    );

    RETURN @Tong;
END;
GO
	

DECLARE @KQ INT;
SELECT @KQ = dbo.TongDichVu_TrongThang('KH010');
PRINT N'Tổng số dịch vụ đã dùng từ đầu tháng: ' + CONVERT(VARCHAR, @KQ);
	

---Function: Tính trung bình số lượng vật tư theo loại(Nguyễn Thị Quyên)
CREATE FUNCTION fn_AvgSoLuongVatTuTheoLoai
(
@MaLoaiDV CHAR(5)
)
RETURNS DECIMAL(18,2)
AS
BEGIN
DECLARE @Result DECIMAL(18,2);

SELECT @Result = AVG(CAST(kv.SoLuongTon AS DECIMAL(18,2)))
FROM KhoVatTu kv
INNER JOIN ChiTietDichVu ctdv ON kv.MaChiTietDV = ctdv.MaChiTietDV
INNER JOIN DichVu dv ON ctdv.MaDV = dv.MaDV
WHERE dv.MaLoaiDV = @MaLoaiDV;
IF @Result IS NULL SET @Result = 0.00;
RETURN @Result;
END
GO

SELECT dbo.fn_AvgSoLuongVatTuTheoLoai('LDV01') AS AvgSoLuongTheoLoai;

--Tính tổng số giờ làm việc trong ngày của một nhân viên dựa trên lịch CaLamViec. (Trần Trọng Trí)
  CREATE FUNCTION TongGioLamTrongNgay
(
    @MaNV CHAR(5),
    @NgayLam DATE
)
RETURNS DECIMAL(5,2)
AS
BEGIN
    DECLARE @TongGio DECIMAL(5,2);

    SELECT @TongGio = ISNULL(SUM(DATEDIFF(MINUTE, GioBatDau, GioKetThuc)) / 60.0, 0)
    FROM CaLamViec
    WHERE MaNV = @MaNV
      AND NgayLam = @NgayLam;

    RETURN @TongGio;
END;
GO

DECLARE @MaNV CHAR(5) = 'NV001';
DECLARE @NgayLam DATE = '2025-09-10';

SELECT 
    @MaNV AS MaNV, 
    @NgayLam AS Ngay,
    dbo.TongGioLamTrongNgay(@MaNV, @NgayLam) AS TongGioLam;
GO

-- Function: Tính số ngày còn lại của một chương trình khuyến mãi.(Phan Anh Thu)

CREATE FUNCTION fn_SoNgayConLai (@MAKM CHAR(5))
RETURNS INT
AS
BEGIN
    DECLARE @SoNgay INT;

    SELECT @SoNgay = DATEDIFF(DAY, GETDATE(), NgayKetThuc)
    FROM KhuyenMai
    WHERE MaKM = @MAKM;
    IF @SoNgay < 0 
        SET @SoNgay = 0;

    RETURN @SoNgay;
END;
GO

Select * from KhuyenMai
SELECT dbo.fn_SoNgayConLai('KM001') AS SoNgayConLai;
SELECT dbo.fn_SoNgayConLai('KM005') AS SoNgayConLai;

--Tính tổng tiền của một phiếu dịch vụ (theo số lượng, giá, giảm giá).(Hoàng Văn Hoan)

CREATE FUNCTION TinhTongTienPhieuDichVu (@MaPhieuDV CHAR(5))
RETURNS DECIMAL (18, 2)
AS
BEGIN
	DECLARE @TongTien DECIMAL(18, 2)
	
	SELECT  @TongTien = SUM(ctdv.SoLuong * dv.GiaDV * (1 - ctdv.GiamGia / 100))

	FROM ChiTietDichVu as ctdv

	INNER JOIN DichVu as dv on ctdv.MaDV = dv.MaDV

	WHERE ctdv.MaPhieuDV = @MaPhieuDV

	RETURN ISNULL (@TongTien, 0)
END

SELECT dbo.TinhTongTienPhieuDichVu('PDV01') AS TongTienPhieuDV01;

PRINT N'--- TEST 5: Function TinhTongTienPhieuDichVu ---';

DECLARE @MaPDV CHAR(5) = 'PDV01';

SELECT 
    @MaPDV AS MaPhieu,
    dbo.TinhTongTienPhieuDichVu(@MaPDV) AS TongTienThucTe;

-- Kiểm tra lại bằng tính toán thủ công để so sánh
SELECT 
    ctdv.MaPhieuDV,
    dv.TenDV,
    dv.GiaDV,
    ctdv.SoLuong,
    ctdv.GiamGia,
    (ctdv.SoLuong * dv.GiaDV * (1 - ctdv.GiamGia / 100.0)) AS ThanhTienDong
FROM ChiTietDichVu ctdv
JOIN DichVu dv ON ctdv.MaDV = dv.MaDV
WHERE ctdv.MaPhieuDV = 'PDV01';
GO
--------------------------------------------------------------------Trigger--------------------------------------------------------------------

-- Trigger tự động cập nhật trạng thái khi thêm hoặc sửa khuyến mãi (Nguyễn Quốc Huy)
CREATE TRIGGER trg_CapNhatTrangThaiKhuyenMai
ON KhuyenMai
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE KhuyenMai
    SET TrangThai = 
        CASE 
            WHEN NgayKetThuc < GETDATE() THEN N'Hết hạn'
            ELSE N'Đang áp dụng'
        END
    WHERE MaKM IN (SELECT MaKM FROM inserted);
END;
GO

-- B1: Xem trạng thái gốc của KM003 (NgayKT: 2025-12-30, TrangThai: Đang áp dụng)
SELECT MaKM, NgayKetThuc, TrangThai FROM KhuyenMai WHERE MaKM = 'KM003';

-- B2: UPDATE NgayKetThuc thành ngày cũ (Trigger sẽ đổi TrangThai thành N'Hết hạn')
UPDATE KhuyenMai
SET NgayKetThuc = '2025-01-01'
WHERE MaKM = 'KM003';

-- Dọn dẹp: Đưa về trạng thái ban đầu
UPDATE KhuyenMai
SET NgayKetThuc = '2025-12-30' 
WHERE MaKM = 'KM003';
GO



--Kiểm tra hợp lệ ngày thanh toán (Trần Trọng Trí)
CREATE TRIGGER trg_KiemTraNgayThanhToan
ON ThanhToanDV
FOR INSERT
AS
BEGIN
    DECLARE @MaPhieuDV CHAR(5), @NgayThanhToan DATE, @NgaySuDung DATE;

    SELECT 
        @MaPhieuDV = i.MaPhieuDV,
        @NgayThanhToan = i.NgayThanhToan
    FROM inserted i;

    SELECT @NgaySuDung = NgaySuDung
    FROM PhieuDichVu
    WHERE MaPhieuDV = @MaPhieuDV;

    IF @NgayThanhToan < @NgaySuDung
    BEGIN
        RAISERROR (N'Ngày thanh toán không hợp lệ! (Trước ngày sử dụng dịch vụ)', 16, 1);
        ROLLBACK TRANSACTION;
    END
END;
GO

-- Xóa Trigger kiểm tra ngày (gây lỗi không cho trả trước/trả sau)
IF OBJECT_ID('trg_KiemTraNgayThanhToan', 'TR') IS NOT NULL
    DROP TRIGGER trg_KiemTraNgayThanhToan;
GO

-- Trigger: kiểm tra số lượng dịch vụ trong phiếu (Hoàng Văn Hoan)
CREATE TRIGGER trg_KiemTraSoLuongDichVu
ON ChiTietDichVu
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF EXISTS (
        SELECT 1 
        FROM ChiTietDichVu AS ctdv
        JOIN inserted AS i ON ctdv.MaPhieuDV = i.MaPhieuDV
        GROUP BY ctdv.MaPhieuDV
        HAVING SUM(ctdv.SoLuong) > 5
    )
    BEGIN
        -- Nếu tìm thấy phiếu vi phạm, hủy toàn bộ giao dịch.
        RAISERROR (N'LỖI NGHIỆP VỤ: Tối thiểu một phiếu dịch vụ bị ảnh hưởng có tổng số lượng vượt quá giới hạn 5 dịch vụ.', 16, 1);
        ROLLBACK TRANSACTION;
        RETURN;
    END
END;
GO
-- B1: Xem số lượng gốc của CT003
SELECT MaChiTietDV, SoLuong FROM ChiTietDichVu WHERE MaChiTietDV = 'CT003';

-- B2: Thực hiện UPDATE tăng số lượng lên 6
BEGIN TRY 
    UPDATE ChiTietDichVu
    SET SoLuong = 6
    WHERE MaChiTietDV = 'CT003';
    PRINT N'LỖI: Trigger không hoạt động. Lệnh UPDATE đã thành công.';
END TRY
BEGIN CATCH
    PRINT ERROR_MESSAGE();
END CATCH


--- Trigger: Ghi log khi thêm Phiếu dịch vụ (Nguyễn Thị Quyên)
CREATE TABLE Log_PhieuDichVu (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    MaPhieuDV CHAR(5) NOT NULL,
    MaKH CHAR(5) NOT NULL,
    NgaySuDung DATE NOT NULL,
    NgayGhiLog DATETIME DEFAULT GETDATE(),
    TacVu NVARCHAR(50) DEFAULT N'INSERT'
);
--------------------------------------------------
CREATE TRIGGER TR_PhieuDichVu_INSERT_Log
ON PhieuDichVu
AFTER INSERT
AS
BEGIN
    INSERT INTO Log_PhieuDichVu (MaPhieuDV, MaKH, NgaySuDung)
    SELECT
        MaPhieuDV,
        MaKH,
        NgaySuDung
    FROM
        inserted;
END;
---------------------------------------------------
INSERT INTO PhieuDichVu VALUES
('PDV11', 'KH001', '2025-10-15', N'Phiếu dịch vụ mới');
SELECT * FROM Log_PhieuDichVu;

--Tự động cập nhật trạng thái dịch vụ khi vật tư hết (Phan Anh Thư)
CREATE TRIGGER trg_CapNhatTrangThaiDichVu
ON KhoVatTu
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dv
    SET dv.TrangThai = 
        CASE 
            WHEN kv.SoLuongTon <= 0 THEN N'Hết'
            ELSE N'Còn'
        END
    FROM DichVu dv
    INNER JOIN ChiTietDichVu ctdv ON dv.MaDV = ctdv.MaDV
    INNER JOIN KhoVatTu kv ON kv.MaChiTietDV = ctdv.MaChiTietDV
    WHERE kv.MaVT IN (SELECT MaVT FROM inserted);
END;
GO

--------------------------------------------------------------------Cursor--------------------------------------------------------------------
-- Cursor kiểm tra khuyến mãi sắp hết hạn(Nguyễn Quốc Huy)
CREATE PROCEDURE SP_KiemTraKhuyenMaiHetHan
AS
BEGIN
    SET NOCOUNT ON; -- Tắt thông báo số dòng bị ảnh hưởng

    DECLARE @MaKM CHAR(5), @TenKM NVARCHAR(100), @NgayKT DATE, @SoNgayCon INT;
    DECLARE @NgayHienTai DATE = GETDATE(); -- Lấy ngày hiện tại một lần

    -- Khởi tạo Cursor để lặp qua tất cả các chương trình khuyến mãi
    DECLARE cur_KhuyenMai CURSOR LOCAL FOR
    SELECT MaKM, TenKM, NgayKetThuc
    FROM KhuyenMai;

    OPEN cur_KhuyenMai;
    FETCH NEXT FROM cur_KhuyenMai INTO @MaKM, @TenKM, @NgayKT;

    WHILE @@FETCH_STATUS = 0
    BEGIN
        SET @SoNgayCon = DATEDIFF(DAY, @NgayHienTai, @NgayKT);

        -- Trường hợp 1: Sắp hết hạn (còn 1 đến 7 ngày)
        IF @SoNgayCon BETWEEN 1 AND 7
        BEGIN
            PRINT N' KHẨN CẤP: Khuyến mãi "' + @TenKM +  
                  N'" (Mã: ' + @MaKM + N') sẽ hết hạn sau ' 
                  + CAST(@SoNgayCon AS NVARCHAR(5)) + N' ngày.';
        END
        -- Trường hợp 2: Đã hết hạn (<= 0 ngày)
        ELSE IF @SoNgayCon <= 0
        BEGIN
            PRINT N' HẾT HẠN: Khuyến mãi "' + @TenKM +  
                  N'" (Mã: ' + @MaKM + N') đã hết hạn.';
            
            -- **BỔ SUNG:** Cập nhật trạng thái trong bảng KhuyenMai
            UPDATE KhuyenMai
            SET TrangThai = N'Đã hết hạn'
            WHERE MaKM = @MaKM AND TrangThai = N'Đang áp dụng';
        END

        FETCH NEXT FROM cur_KhuyenMai INTO @MaKM, @TenKM, @NgayKT;
    END

    CLOSE cur_KhuyenMai;
    DEALLOCATE cur_KhuyenMai;
    
    PRINT N'--- Kiểm tra Khuyến mãi hoàn tất ---';
END
GO
EXEC SP_KiemTraKhuyenMaiHetHan;

-- Kiểm tra vật tư sắp hết hạn sử dụng (trong vòng 30 ngày) (Trần Trọng Trí)
DECLARE @MaVT CHAR(5), @TenVT NVARCHAR(100), @HanSuDung DATE, @SoNgayConLai INT;

DECLARE VatTu_Cursor CURSOR FOR
SELECT MaVT, TenVT, HanSuDung
FROM KhoVatTu
WHERE HanSuDung IS NOT NULL;

OPEN VatTu_Cursor;
FETCH NEXT FROM VatTu_Cursor INTO @MaVT, @TenVT, @HanSuDung;

WHILE @@FETCH_STATUS = 0
BEGIN
    SET @SoNgayConLai = DATEDIFF(DAY, GETDATE(), @HanSuDung);

    IF @SoNgayConLai BETWEEN 0 AND 30
        PRINT N'Vật tư ' + @TenVT + N' (Mã ' + @MaVT + N') sắp hết hạn trong ' + CONVERT(NVARCHAR, @SoNgayConLai) + N' ngày.';
    ELSE IF @SoNgayConLai < 0
        PRINT N'Vật tư ' + @TenVT + N' (Mã ' + @MaVT + N') đã hết hạn sử dụng.';

    FETCH NEXT FROM VatTu_Cursor INTO @MaVT, @TenVT, @HanSuDung;
END

CLOSE VatTu_Cursor;
DEALLOCATE VatTu_Cursor;
GO

--Duyệt danh sách khách hàng sử dụng dịch vụ nhiều lần (Hoàng Văn Hoan)

CREATE OR ALTER PROCEDURE sp_Cursor_DuyetKhachHangThanThiet
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaKH CHAR(5);
    DECLARE @HoTen NVARCHAR(100);
    DECLARE @SoLanSuDung INT;

    DECLARE kh_cursor CURSOR FOR
        SELECT KH.MaKH, KH.HoTen, COUNT(PDV.MaPhieuDV) AS SoLanSuDung
        FROM KhachHang KH
        JOIN PhieuDichVu PDV ON KH.MaKH = PDV.MaKH
        GROUP BY KH.MaKH, KH.HoTen
        HAVING COUNT(PDV.MaPhieuDV) > 1;

    OPEN kh_cursor;

    FETCH NEXT FROM kh_cursor INTO @MaKH, @HoTen, @SoLanSuDung;

    PRINT N'DANH SÁCH KHÁCH HÀNG SỬ DỤNG DỊCH VỤ NHIỀU LẦN (TỪ 2 LẦN TRỞ LÊN)';

    WHILE @@FETCH_STATUS = 0
    BEGIN
        PRINT N'Khách Hàng: ' + @MaKH + N' - ' + @HoTen + N' | Số lần: ' + CAST(@SoLanSuDung AS NVARCHAR);

        FETCH NEXT FROM kh_cursor INTO @MaKH, @HoTen, @SoLanSuDung;
    END

    CLOSE kh_cursor;
    DEALLOCATE kh_cursor;
END;
GO

EXEC sp_Cursor_DuyetKhachHangThanThiet;

-- Cursor: Thống kê nhân viên làm việc nhiều giờ nhất(Nguyễn Thị Quyên)
IF OBJECT_ID('dbo.fn_TongGioLamViec', 'FN') IS NOT NULL
    DROP FUNCTION dbo.fn_TongGioLamViec;
GO

IF OBJECT_ID('dbo.proc_ThongKeVaGoiFunction', 'P') IS NOT NULL
    DROP PROCEDURE dbo.proc_ThongKeVaGoiFunction;
GO

CREATE PROCEDURE dbo.proc_ThongKeVaGoiFunction
AS
BEGIN
    -- Biến lưu thông tin nhân viên có tổng giờ làm việc cao nhất
    DECLARE @MaNV_Max CHAR(5);
    DECLARE @HoTen_Max NVARCHAR(100);
    DECLARE @TongGio_Max DECIMAL(18, 2) = -1; 

    -- Biến Cursor: Dùng để lưu dữ liệu của dòng hiện tại
    DECLARE @MaNV_Current CHAR(5);
    DECLARE @HoTen_Current NVARCHAR(100);
    DECLARE @TongGio_Current DECIMAL(18, 2); -- Biến sẽ lưu kết quả từ Function

    -- 1. Khai báo Cursor để duyệt qua tất cả nhân viên
    DECLARE NV_Cursor CURSOR FOR
    SELECT MaNV, HoTen
    FROM NhanVien
    ORDER BY MaNV;

    -- 2. Mở Cursor
    OPEN NV_Cursor;

    -- 3. Lấy dòng dữ liệu đầu tiên
    FETCH NEXT FROM NV_Cursor INTO @MaNV_Current, @HoTen_Current;

    -- 4. Bắt đầu vòng lặp Cursor
    WHILE @@FETCH_STATUS = 0
    BEGIN
        
        -------------------------------------------------------------
        -- *** BƯỚC QUAN TRỌNG: GỌI FUNCTION VÀO TRONG CURSOR ***
        -- Gán kết quả trả về của Function vào biến @TongGio_Current
        SET @TongGio_Current = dbo.fn_TongGioLamViec(@MaNV_Current);
        -------------------------------------------------------------

        -- (Optional: Hiển thị kết quả của Function)
        PRINT N'NV: ' + @HoTen_Current + N' (Mã: ' + @MaNV_Current + N') có tổng giờ làm: ' + CAST(@TongGio_Current AS NVARCHAR(20)) + N' giờ.';
        
        -- Logic so sánh và tìm nhân viên làm nhiều giờ nhất
        IF @TongGio_Current > @TongGio_Max
        BEGIN
            SET @TongGio_Max = @TongGio_Current;
            SET @MaNV_Max = @MaNV_Current;
            SET @HoTen_Max = @HoTen_Current;
        END

        -- 5. Lấy dòng dữ liệu tiếp theo
        FETCH NEXT FROM NV_Cursor INTO @MaNV_Current, @HoTen_Current;
    END

    -- 6. Đóng và giải phóng Cursor
    CLOSE NV_Cursor;
    DEALLOCATE NV_Cursor;
    
    -- In kết quả cuối cùng
    IF @TongGio_Max > -1
    BEGIN
        SELECT 
            @MaNV_Max AS MaNV, 
            @HoTen_Max AS HoTen, 
            @TongGio_Max AS TongGioLamViec;
    END
END;
GO
EXEC dbo.proc_ThongKeVaGoiFunction;

IF OBJECT_ID('dbo.proc_TimNVNhieuGioLamViecNhat', 'P') IS NOT NULL
    DROP PROCEDURE dbo.proc_TimNVNhieuGioLamViecNhat;
GO

CREATE PROCEDURE dbo.proc_TimNVNhieuGioLamViecNhat
AS
BEGIN
    -- Biến lưu thông tin nhân viên có tổng giờ làm việc cao nhất
    DECLARE @MaNV_Max CHAR(5);
    DECLARE @HoTen_Max NVARCHAR(100);
    DECLARE @TongGio_Max DECIMAL(18, 2) = -1; -- Khởi tạo bằng giá trị âm để đảm bảo cập nhật lần đầu

    -- Biến Cursor
    DECLARE @MaNV_Current CHAR(5);
    DECLARE @HoTen_Current NVARCHAR(100);
    DECLARE @TongGio_Current DECIMAL(18, 2);

    -- 1. Khai báo Cursor để duyệt qua tất cả nhân viên
    DECLARE NV_Cursor CURSOR FOR
    SELECT MaNV, HoTen
    FROM NhanVien;

    -- 2. Mở Cursor
    OPEN NV_Cursor;

    -- 3. Lấy dòng dữ liệu đầu tiên
    FETCH NEXT FROM NV_Cursor INTO @MaNV_Current, @HoTen_Current;

    -- 4. Bắt đầu vòng lặp Cursor
    WHILE @@FETCH_STATUS = 0
    BEGIN
        -- 5. Gọi Function để tính tổng giờ làm việc của nhân viên hiện tại
        SET @TongGio_Current = dbo.fn_TongGioLamViec(@MaNV_Current);

        -- 6. So sánh và cập nhật nhân viên có tổng giờ làm việc cao nhất
        IF @TongGio_Current > @TongGio_Max
        BEGIN
            SET @TongGio_Max = @TongGio_Current;
            SET @MaNV_Max = @MaNV_Current;
            SET @HoTen_Max = @HoTen_Current;
        END

        -- 7. Lấy dòng dữ liệu tiếp theo
        FETCH NEXT FROM NV_Cursor INTO @MaNV_Current, @HoTen_Current;
    END

    -- 8. Đóng và giải phóng Cursor
    CLOSE NV_Cursor;
    DEALLOCATE NV_Cursor;

    -- 9. In kết quả
    IF @TongGio_Max > -1
    BEGIN
        SELECT 
            @MaNV_Max AS MaNV, 
            @HoTen_Max AS HoTen, 
            @TongGio_Max AS TongGioLamViec
        -- IN Kết quả thống kê
        PRINT N'=================================================';
        PRINT N'NHÂN VIÊN LÀM VIỆC NHIỀU GIỜ NHẤT';
        PRINT N'=================================================';
        PRINT N'Mã NV: ' + @MaNV_Max;
        PRINT N'Họ Tên: ' + @HoTen_Max;
        PRINT N'Tổng giờ làm: ' + CAST(@TongGio_Max AS NVARCHAR(20)) + ' giờ';
        PRINT N'=================================================';
    END
    ELSE
    BEGIN
        PRINT N'Không tìm thấy nhân viên nào trong hệ thống.';
    END
END;
GO
EXEC dbo.proc_TimNVNhieuGioLamViecNhat;

--Duyệt danh sách phiếu dịch vụ chưa thanh toán (Phan Anh Thư)
DECLARE @MaPhieuDV CHAR(5), @MaKH CHAR(5), @HoTen NVARCHAR(100), @TongTien DECIMAL(18,2);

DECLARE cur_PDV_ChuaThanhToan CURSOR FOR
SELECT 
    tt.MaPhieuDV, 
    kh.MaKH, 
    kh.HoTen,
    tt.TongTien
FROM ThanhToanDV tt
JOIN PhieuDichVu pdv ON tt.MaPhieuDV = pdv.MaPhieuDV
JOIN KhachHang kh ON pdv.MaKH = kh.MaKH
WHERE tt.TrangThai = N'Chưa trả';

OPEN cur_PDV_ChuaThanhToan;
FETCH NEXT FROM cur_PDV_ChuaThanhToan INTO @MaPhieuDV, @MaKH, @HoTen, @TongTien;

PRINT N'Danh sách phiếu dịch vụ chưa thanh toán:';
WHILE @@FETCH_STATUS = 0
BEGIN
    PRINT N'Mã phiếu: ' + @MaPhieuDV + 
          N' | Khách hàng: ' + @HoTen + 
          N' | Mã KH: ' + @MaKH + 
          N' | Tổng tiền: ' + CAST(@TongTien AS NVARCHAR(20));
    FETCH NEXT FROM cur_PDV_ChuaThanhToan INTO @MaPhieuDV, @MaKH, @HoTen, @TongTien;
END;

CLOSE cur_PDV_ChuaThanhToan;
DEALLOCATE cur_PDV_ChuaThanhToan;
GO

--------------------------------------------------------------------Trassaction--------------------------------------------------------------------

-- Transaction: Cập nhật tồn kho vật tư khi khách hàng sử dụng dịch vụ(Nguyễn Quốc Huy)

CREATE PROCEDURE SP_CapNhatTonKhoVatTu
AS
BEGIN
    -- Kiểm tra và đóng bất kỳ Transaction nào còn sót lại (Thực hành tốt nhất)
    IF @@TRANCOUNT > 0 AND XACT_STATE() = 1
        COMMIT TRANSACTION;

    BEGIN TRY
        -- Bắt đầu giao dịch (Transaction)
        BEGIN TRANSACTION CapNhatTonKho

        -- Khai báo biến
        DECLARE @MaChiTietDV CHAR(5), @SoLuong INT, @SoLuongTon INT;
        
        -- Khởi tạo Cursor
        DECLARE cur_CapNhatTonKho CURSOR LOCAL FOR
        SELECT MaChiTietDV, SoLuong
        FROM ChiTietDichVu
        WHERE MaChiTietDV IN ('CT008', 'CT009', 'CT010');

        OPEN cur_CapNhatTonKho;
        FETCH NEXT FROM cur_CapNhatTonKho INTO @MaChiTietDV, @SoLuong;

        WHILE @@FETCH_STATUS = 0
        BEGIN
            -- Lấy số lượng tồn kho hiện tại
            SELECT @SoLuongTon = SoLuongTon
            FROM KhoVatTu
            WHERE MaChiTietDV = @MaChiTietDV; 

            -- Kiểm tra tồn kho trước khi trừ
            IF @SoLuongTon IS NULL OR @SoLuongTon < @SoLuong
            BEGIN
                
                -- SỬA LỖI: Tính toán giá trị ISNULL và gán vào biến tạm trước khi dùng trong RAISERROR
                DECLARE @SoLuongTonThuc INT = ISNULL(@SoLuongTon, 0); 

                RAISERROR (N'Số lượng vật tư không đủ trong kho cho dịch vụ có mã %s! Tồn kho hiện tại: %d, Số lượng cần: %d', 16, 1, @MaChiTietDV, @SoLuongTonThuc, @SoLuong);

                -- Thực hiện ROLLBACK
                ROLLBACK TRANSACTION CapNhatTonKho;
                
                -- Đóng và giải phóng Cursor
                CLOSE cur_CapNhatTonKho;
                DEALLOCATE cur_CapNhatTonKho;

                RETURN;
            END;

            -- Giảm tồn kho
            UPDATE KhoVatTu
            SET SoLuongTon = SoLuongTon - @SoLuong
            WHERE MaChiTietDV = @MaChiTietDV;

            FETCH NEXT FROM cur_CapNhatTonKho INTO @MaChiTietDV, @SoLuong;
        END;

        -- Đóng và giải phóng Cursor sau khi hoàn tất
        CLOSE cur_CapNhatTonKho;
        DEALLOCATE cur_CapNhatTonKho;

        -- Xác nhận giao dịch thành công
        COMMIT TRANSACTION CapNhatTonKho;
        PRINT N'Cập nhật tồn kho vật tư thành công.';

    END TRY
    BEGIN CATCH
        -- Bắt đầu Khối Xử lý Lỗi
        IF XACT_STATE() <> 0 -- Kiểm tra nếu Transaction vẫn đang tồn tại
        BEGIN
            -- Nếu có lỗi làm cho giao dịch không thể commit (-1) hoặc vẫn có thể commit (1), thực hiện ROLLBACK
            IF XACT_STATE() = -1 OR XACT_STATE() = 1
            BEGIN
                ROLLBACK TRANSACTION CapNhatTonKho;
            END
        END

        -- 2. Giải phóng Cursor 
        IF CURSOR_STATUS('local', 'cur_CapNhatTonKho') = 1 
        BEGIN
            CLOSE cur_CapNhatTonKho;
        END
        IF CURSOR_STATUS('local', 'cur_CapNhatTonKho') IN (1, 0)
        BEGIN
            DEALLOCATE cur_CapNhatTonKho;
        END

        -- 3. In thông báo lỗi
        PRINT N'Đã xảy ra lỗi hệ thống. Hệ thống hoàn tác cập nhật tồn kho. Lỗi: ' + ERROR_MESSAGE();
        
    END CATCH
END
GO


SELECT 
    MaVT, 
    TenVT, 
    SoLuongTon 
FROM 
    KhoVatTu 
WHERE 
    MaVT IN ('VT008', 'VT009', 'VT010');

EXEC SP_CapNhatTonKhoVatTu;

---

SELECT 
    MaVT, 
    TenVT, 
    SoLuongTon 
FROM 
    KhoVatTu 
WHERE 
    MaVT IN ('VT008', 'VT009', 'VT010');

-- TRANSACTION: Thêm mới chương trình khuyến mãi và ghi log thay đổi (Phan Anh Thư)
----- TRANSACTION: Cập nhật thông tin nhân viên + ca làm việc (Phan Anh Thư)
CREATE PROCEDURE sp_CapNhatNhanVienVaCaLam
(
    @MaNV CHAR(5),
    @Luong DECIMAL(18,2),
    @DiaChi NVARCHAR(200),
    @SoDienThoai NVARCHAR(15),
    @MaCa CHAR(5),
    @NgayLam DATE,
    @GioBD TIME,
    @GioKT TIME
)
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION;
        IF NOT EXISTS (SELECT 1 FROM NhanVien WHERE MaNV = @MaNV)
        BEGIN
            RAISERROR(N'Không tồn tại nhân viên này!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        UPDATE NhanVien
        SET Luong = @Luong,
            DiaChi = @DiaChi,
            SoDienThoai = @SoDienThoai
        WHERE MaNV = @MaNV;

        IF NOT EXISTS (SELECT 1 FROM CaLamViec WHERE MaCa = @MaCa)
        BEGIN
            RAISERROR(N'Mã ca làm không tồn tại!', 16, 1);
            ROLLBACK TRANSACTION;
            RETURN;
        END

        UPDATE CaLamViec
        SET NgayLam = @NgayLam,
            GioBatDau = @GioBD,
            GioKetThuc = @GioKT
        WHERE MaCa = @MaCa;

        COMMIT TRANSACTION;
        PRINT N'Cập nhật thông tin nhân viên và ca làm thành công.';
    END TRY

    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        PRINT N'Lỗi: ' + ERROR_MESSAGE();
    END CATCH
END;
GO

EXEC sp_CapNhatNhanVienVaCaLam
    @MaNV = 'NV004',
    @Luong = 12000000,
    @DiaChi = N'Hồ Chí Minh',
    @SoDienThoai = '0901112233',
    @MaCa = 'CA004',
    @NgayLam = '2025-10-01',
    @GioBD = '09:00',
    @GioKT = '17:00';

select * from NhanVien
select * from CaLamViec

--Thêm mới khách hàng và phiếu dịch vụ trong cùng giao dịch (Trần Trọng Trí)
CREATE PROCEDURE sp_ThemKhachVaPhieuDichVu
    @MaKH CHAR(5),
    @HoTen NVARCHAR(100),
    @NgaySinh DATE,
    @GioiTinh NVARCHAR(10),
    @CMND_CCCD NVARCHAR(20),
    @SoDienThoai NVARCHAR(15),
    @DiaChi NVARCHAR(200),
    @NgaySuDung DATE,
    @GhiChu NVARCHAR(200)
AS
BEGIN
    BEGIN TRY
        BEGIN TRANSACTION; 
        INSERT INTO KhachHang (MaKH, HoTen, NgaySinh, GioiTinh, CMND_CCCD, SoDienThoai, DiaChi)
        VALUES (@MaKH, @HoTen, @NgaySinh, @GioiTinh, @CMND_CCCD, @SoDienThoai, @DiaChi);
        DECLARE @SoLuong INT, @NewPhieu CHAR(5);
        SELECT @SoLuong = COUNT(*) FROM PhieuDichVu;
        SET @NewPhieu = 'PDV' + RIGHT('00' + CONVERT(VARCHAR, @SoLuong + 1), 2);
        INSERT INTO PhieuDichVu (MaPhieuDV, MaKH, NgaySuDung, GhiChu)
        VALUES (@NewPhieu, @MaKH, @NgaySuDung, @GhiChu);
        COMMIT TRANSACTION; 
        PRINT N' Thêm khách hàng và phiếu dịch vụ thành công. Mã phiếu: ' + @NewPhieu;
        SELECT @NewPhieu AS MaPhieuMoi;
    END TRY
    BEGIN CATCH
        ROLLBACK TRANSACTION; 
        PRINT N' Lỗi: ' + ERROR_MESSAGE();
    END CATCH
END;
GO

EXEC sp_ThemKhachVaPhieuDichVu 
    @MaKH = 'KH012',
    @HoTen = N'Nguyễn Thị Vân',
    @NgaySinh = '1998-11-11',
    @GioiTinh = N'Nữ',
    @CMND_CCCD = N'123456789',
    @SoDienThoai = N'0909123456',
    @DiaChi = N'Đà Nẵng',
    @NgaySuDung = '2025-10-01',
    @GhiChu = N'Dịch vụ Spa & Buffet sáng';

-- Transaction : Xóa Khách hàng và toàn bộ các phiếu dịch vụ liên quan (Nguyễn Thị Quyên)
CREATE PROCEDURE sp_XoaKhachHangVaDuLieuLienQuan
    @MaKH CHAR(5)
AS
BEGIN
    SET NOCOUNT ON;
    DECLARE @MaPhieuDV TABLE (MaPhieuDV CHAR(5));
    
    BEGIN TRY
        BEGIN TRANSACTION;
        INSERT INTO @MaPhieuDV (MaPhieuDV)
        SELECT MaPhieuDV FROM PhieuDichVu WHERE MaKH = @MaKH;
        DELETE FROM KhoVatTu 
        WHERE MaChiTietDV IN (
            SELECT MaChiTietDV 
            FROM ChiTietDichVu 
            WHERE MaPhieuDV IN (SELECT MaPhieuDV FROM @MaPhieuDV)
        );
        DELETE FROM ChiTietDichVu 
        WHERE MaPhieuDV IN (SELECT MaPhieuDV FROM @MaPhieuDV);
        DELETE FROM ThanhToanDV 
        WHERE MaPhieuDV IN (SELECT MaPhieuDV FROM @MaPhieuDV);
        DELETE FROM PhieuDichVu 
        WHERE MaKH = @MaKH;
        DELETE FROM KhuyenMai 
        WHERE MaKH = @MaKH;
        DELETE FROM KhachHang 
        WHERE MaKH = @MaKH;

        IF @@ROWCOUNT = 0
        BEGIN
            RAISERROR(N'Không tìm thấy Khách hàng có mã %s để xóa.', 16, 1, @MaKH);
        END
        
        COMMIT TRANSACTION;
        PRINT N'Xóa Khách hàng và toàn bộ dữ liệu liên quan thành công cho mã: ' + @MaKH;

    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;
        PRINT N'Lỗi khi thực hiện giao tác: ' + ERROR_MESSAGE();
        THROW; 
    END CATCH
END;
GO
EXEC sp_XoaKhachHangVaDuLieuLienQuan @MaKH = 'KH001';
GO

SELECT * FROM KhachHang WHERE MaKH = 'KH001';
SELECT * FROM PhieuDichVu WHERE MaKH = 'KH001';
SELECT * FROM KhuyenMai WHERE MaKH = 'KH001';
SELECT * FROM ThanhToanDV;
GO

EXEC sp_XoaKhachHangVaDuLieuLienQuan @MaKH = 'KH011';
GO

-- TRANSACTION: Cập nhật đồng thời Giá Dịch Vụ và Giá trị giảm của Khuyến Mãi liên quan (Hoàng Văn Hoan)

CREATE OR ALTER PROCEDURE sp_CapNhatGiaVaKhuyenMai
    @MaDV CHAR(5),        
    @GiaMoi DECIMAL(12,2),  
    @MaKM CHAR(5),         
    @GiamGiaMoi INT        
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRANSACTION CapNhatDichVuVaKhuyenMai;

    BEGIN TRY
        UPDATE DichVu
        SET GiaDV = @GiaMoi
        WHERE MaDV = @MaDV;
        
        PRINT N'1. Đã cập nhật giá dịch vụ thành công.';

        UPDATE KhuyenMai
        SET GiaTriGiam = @GiamGiaMoi
        WHERE MaKM = @MaKM;

        PRINT N'2. Đã cập nhật giá trị giảm cho khuyến mãi thành công.';
      
        COMMIT TRANSACTION CapNhatDichVuVaKhuyenMai;
        PRINT N'Giao dịch cập nhật dịch vụ và khuyến mãi đã hoàn tất thành công.';
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
        BEGIN
            ROLLBACK TRANSACTION CapNhatDichVuVaKhuyenMai;
            PRINT N'Giao dịch cập nhật dịch vụ và khuyến mãi đã thất bại.';
        END

        DECLARE @ErrorMessage NVARCHAR(MAX), @ErrorSeverity INT, @ErrorState INT;
        SELECT 
            @ErrorMessage = ERROR_MESSAGE(), 
            @ErrorSeverity = ERROR_SEVERITY(), 
            @ErrorState = ERROR_STATE();

        RAISERROR(@ErrorMessage, @ErrorSeverity, @ErrorState);
    END CATCH
END;
GO

EXEC sp_CapNhatGiaVaKhuyenMai 
    @MaDV = 'DV001', 
    @GiaMoi = 500000, 
    @MaKM = 'KM001', 
    @GiamGiaMoi = 10;

--------------------------------------------------------------------Role--------------------------------------------------------------------

--Phân quyền cho nhân viên
CREATE LOGIN NhanVien WITH PASSWORD = '123';
CREATE USER NhanVien_User FOR LOGIN NhanVien;
CREATE ROLE Role_NhanVien;
GRANT SELECT ON dbo.DichVu TO Role_NhanVien;
GRANT SELECT ON dbo.PhieuDichVu TO Role_NhanVien;
GRANT SELECT ON dbo.KhachHang TO Role_NhanVien;
GRANT SELECT ON dbo.CaLamViec TO Role_NhanVien;
EXEC sp_addrolemember 'Role_NhanVien', 'NhanVien_User';

--Phân quyền cho Quản trị viên
CREATE LOGIN QuanTriVien WITH PASSWORD = '123';
CREATE USER QuanTriVien_User FOR LOGIN QuanTriVien;
CREATE ROLE Role_QuanTriVien;
GRANT CONTROL ON DATABASE::QLKS TO Role_QuanTriVien;
GRANT ALTER ANY USER TO Role_QuanTriVien;
GRANT ALTER ANY ROLE TO Role_QuanTriVien;
GRANT ALTER ANY LOGIN TO Role_QuanTriVien;--
GRANT BACKUP DATABASE TO Role_QuanTriVien;
GRANT BACKUP LOG TO Role_QuanTriVien;
GRANT SELECT, INSERT, UPDATE, DELETE ON dbo.CaLamViec TO Role_QuanTriVien;
EXEC sp_addrolemember 'Role_QuanTriVien', 'QuanTriVien_User';

--Phân quyền cho Khách hàng
CREATE LOGIN KhachHang WITH PASSWORD = '123', CHECK_POLICY = OFF;
CREATE USER KhachHang_User FOR LOGIN KhachHang;
CREATE ROLE Role_KhachHang;
GRANT SELECT ON dbo.DichVu TO Role_KhachHang;
GRANT SELECT ON dbo.KhuyenMai TO Role_KhachHang;
GRANT INSERT ON dbo.DangKi TO Role_KhachHang;
GRANT SELECT ON dbo.DangNhap TO Role_KhachHang;
GRANT EXECUTE ON sp_TaoPhieuVaThanhToan TO Role_KhachHang;
EXEC sp_addrolemember 'Role_KhachHang', 'KhachHang_User';
-------------------------------------------------------------
CREATE TYPE ChiTietDVType AS TABLE
(
    MaDV CHAR(5),
    MaNV CHAR(5),
    SoLuong INT,
    GiamGia INT DEFAULT 0
);
-------------------------------------------------------------
CREATE OR ALTER PROCEDURE sp_TaoPhieuVaThanhToan
    @MaKH CHAR(5),
    @NgaySuDung DATE,
    @GhiChu NVARCHAR(200),
    @DV_ChiTiet ChiTietDVType READONLY,
    @PhuongThucTT NVARCHAR(20) 
AS
BEGIN
    SET NOCOUNT ON;

    -- SINH MÃ PHIẾU DỊCH VỤ (AN TOÀN)
    DECLARE @NextID INT = 1;
    DECLARE @MaPhieuDV CHAR(5);
    SELECT @NextID = ISNULL(MAX(CAST(SUBSTRING(MaPhieuDV, 4, 10) AS INT)), 0) + 1 
    FROM PhieuDichVu WHERE ISNUMERIC(SUBSTRING(MaPhieuDV, 4, 10)) = 1;

    SET @MaPhieuDV = 'PDV' + RIGHT('000' + CAST(@NextID AS VARCHAR(10)), 3);
    WHILE EXISTS (SELECT 1 FROM PhieuDichVu WHERE MaPhieuDV = @MaPhieuDV)
    BEGIN
        SET @NextID = @NextID + 1;
        SET @MaPhieuDV = 'PDV' + RIGHT('000' + CAST(@NextID AS VARCHAR(10)), 3);
    END

    INSERT INTO PhieuDichVu(MaPhieuDV, MaKH, NgaySuDung, GhiChu)
    VALUES (@MaPhieuDV, @MaKH, @NgaySuDung, @GhiChu);

    -- SINH MÃ CHI TIẾT DỊCH VỤ (MAX + ROW_NUMBER)
    DECLARE @MaxCT INT = 0;
    SELECT @MaxCT = ISNULL(MAX(CAST(SUBSTRING(MaChiTietDV, 3, 10) AS INT)), 0) 
    FROM ChiTietDichVu WHERE ISNUMERIC(SUBSTRING(MaChiTietDV, 3, 10)) = 1;

    INSERT INTO ChiTietDichVu(MaChiTietDV, MaPhieuDV, MaDV, MaNV, SoLuong, GiamGia, TinhTrang)
    SELECT 
        'CT' + RIGHT('000' + CAST(@MaxCT + ROW_NUMBER() OVER(ORDER BY MaDV) AS VARCHAR(10)), 3),
        @MaPhieuDV, MaDV, MaNV, SoLuong, ISNULL(GiamGia,0), N'Còn'
    FROM @DV_ChiTiet;

    -- TÍNH TỔNG TIỀN (LOGIC MỚI: CHECK MÃ DỊCH VỤ)
    DECLARE @TongTien DECIMAL(18,2);
    
    SELECT @TongTien = SUM(ct.SoLuong * ct.GiaDV * (1 - ISNULL(ct.GiamGia/100.0,0)))
    FROM (
        SELECT ctdv.SoLuong, 
               dv.GiaDV,
               -- Tìm KM khớp cả MaKH và MaDV
               ISNULL((SELECT TOP 1 km.GiaTriGiam 
                       FROM KhuyenMai km
                       WHERE km.MaKH = @MaKH 
                         AND @NgaySuDung BETWEEN km.NgayBatDau AND km.NgayKetThuc
                         AND km.MaDV = dv.MaDV -- Chỉ giảm nếu đúng dịch vụ
                       ORDER BY km.GiaTriGiam DESC), 0) AS GiamGia
        FROM ChiTietDichVu ctdv
        JOIN DichVu dv ON ctdv.MaDV = dv.MaDV
        WHERE ctdv.MaPhieuDV = @MaPhieuDV
    ) AS ct;

    -- SINH MÃ THANH TOÁN
    DECLARE @NextTT INT = 1;
    DECLARE @MaThanhToanDV CHAR(5);
    SELECT @NextTT = ISNULL(MAX(CAST(SUBSTRING(MaThanhToanDV, 3, 10) AS INT)), 0) + 1 
    FROM ThanhToanDV WHERE ISNUMERIC(SUBSTRING(MaThanhToanDV, 3, 10)) = 1;

    SET @MaThanhToanDV = 'TT' + RIGHT('000' + CAST(@NextTT AS VARCHAR(10)), 3);
    WHILE EXISTS (SELECT 1 FROM ThanhToanDV WHERE MaThanhToanDV = @MaThanhToanDV)
    BEGIN
        SET @NextTT = @NextTT + 1;
        SET @MaThanhToanDV = 'TT' + RIGHT('000' + CAST(@NextTT AS VARCHAR(10)), 3);
    END

    INSERT INTO ThanhToanDV(MaThanhToanDV, MaPhieuDV, NgayThanhToan, TongTien, PhuongThucTT, TrangThai)
    VALUES (@MaThanhToanDV, @MaPhieuDV, @NgaySuDung, @TongTien, @PhuongThucTT, N'Đã trả');
    SELECT 
        (SELECT NgaySuDung FROM PhieuDichVu WHERE MaPhieuDV = @MaPhieuDV) AS NgaySuDung,
        (SELECT GhiChu FROM PhieuDichVu WHERE MaPhieuDV = @MaPhieuDV) AS GhiChu,
        (SELECT TenDV FROM DichVu WHERE MaDV = ctdv.MaDV) AS TenDV,
        ctdv.SoLuong,
        -- Hiển thị mức giảm giá đã áp dụng
        ISNULL((SELECT TOP 1 km.GiaTriGiam 
                FROM KhuyenMai km
                WHERE km.MaKH = @MaKH 
                  AND @NgaySuDung BETWEEN km.NgayBatDau AND km.NgayKetThuc
                  AND km.MaDV = ctdv.MaDV
                ORDER BY km.GiaTriGiam DESC), 0) AS GiamGia,
        (SELECT TongTien FROM ThanhToanDV WHERE MaPhieuDV = @MaPhieuDV) AS TongTien,
        (SELECT PhuongThucTT FROM ThanhToanDV WHERE MaPhieuDV = @MaPhieuDV) AS PhuongThucTT,
        (SELECT TrangThai FROM ThanhToanDV WHERE MaPhieuDV = @MaPhieuDV) AS TrangThai
    FROM ChiTietDichVu ctdv
    WHERE ctdv.MaPhieuDV = @MaPhieuDV;
END
GO


DECLARE @DV ChiTietDVType;

INSERT INTO @DV(MaDV, MaNV, SoLuong, GiamGia) VALUES ('DV001','NV004',1,0);
EXEC sp_TaoPhieuVaThanhToan 'KH011', '2025-11-14', N'Dịch vụ spa', @DV, N'Tiền mặt';


-- Phân quyền quản lí dữ liệu khách sạn
GRANT SELECT ON SCHEMA::dbo TO Role_QuanLy;

CREATE LOGIN QuanLi WITH PASSWORD = '123'
CREATE USER QuanLi_User FOR LOGIN QuanLi
CREATE ROLE Role_QuanLy
GRANT INSERT, UPDATE, DELETE ON DichVu TO Role_QuanLy
GRANT INSERT, UPDATE, DELETE ON LoaiDichVu TO Role_QuanLy
GRANT INSERT, UPDATE, DELETE ON KhuyenMai TO Role_QuanLy
GRANT INSERT, UPDATE, DELETE ON NhanVien TO Role_QuanLy
GRANT INSERT, UPDATE, DELETE ON KhachHang TO Role_QuanLy
GRANT INSERT, UPDATE, DELETE ON KhoVatTu TO Role_QuanLy
GRANT EXECUTE ON OBJECT::sp_ThongKeSoKhachTheoLoaiTrongThang TO Role_QuanLy
GRANT EXECUTE ON OBJECT::TongDichVu_TrongThang TO Role_QuanLy
GRANT EXECUTE ON OBJECT::fn_AvgSoLuongVatTuTheoLoai TO Role_QuanLy
GRANT EXECUTE ON OBJECT::TinhTongTienPhieuDichVu TO Role_QuanLy
GRANT UPDATE, DELETE ON PhieuDichVu TO Role_QuanLy
GRANT UPDATE, DELETE ON ChiTietDichVu TO Role_QuanLy
GRANT SELECT, UPDATE ON ThanhToanDV TO Role_QuanLy
EXEC sp_addrolemember 'Role_QuanLy', 'QuanLi_User'
 -----------------------------------------Lập lịch tự động-----------------------------------------

-- Đường dẫn lưu tệp Differential Backup
DECLARE @DiffPath NVARCHAR(1000) = 'D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\DoAn_HeQuanTriCSDL_Nhom1\QL_KHACHSAN_Diff.bak';

BACKUP DATABASE QL_KHACHSAN
TO DISK = @DiffPath
WITH DIFFERENTIAL, INIT, NAME = N'QL_KHACHSAN Differential Backup 1';
GO
PRINT N'Đã hoàn thành Differential Backup, lưu tại: D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\DoAn_HeQuanTriCSDL_Nhom1\QL_KHACHSAN_Diff.bak';
-- Đường dẫn lưu tệp Log Backup lần 1
DECLARE @LogPath1 NVARCHAR(1000) = 'D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\DoAn_HeQuanTriCSDL_Nhom1\QL_KHACHSAN_Log_1.trn';

BACKUP LOG QL_KHACHSAN
TO DISK = @LogPath1
WITH INIT, NAME = N'QL_KHACHSAN Log Backup 1';
GO
PRINT N'Đã hoàn thành Transaction Log Backup lần 1, lưu tại: D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\DoAn_HeQuanTriCSDL_Nhom1\QL_KHACHSAN_Log_1.trn';

-- Thực hiện thêm một Log Backup lần nữa để minh họa chuỗi Log
DECLARE @LogPath2 NVARCHAR(1000) = 'D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\DoAn_HeQuanTriCSDL_Nhom1\QL_KHACHSAN_Log_2.trn';

BACKUP LOG QL_KHACHSAN
TO DISK = @LogPath2
WITH INIT, NAME = N'QL_KHACHSAN Log Backup 2';
GO

PRINT N'Đã hoàn thành Transaction Log Backup lần 2, lưu tại: D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\DoAn_HeQuanTriCSDL_Nhom1\QL_KHACHSAN_Log_2.trn';


USE master;
-- 1. Phục hồi Full Backup (Không phục hồi)
RESTORE DATABASE QL_KHACHSAN 
FROM DISK = 'D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\DoAn_HeQuanTriCSDL_Nhom1\QL_KHACHSAN_Full.bak'
WITH NORECOVERY, REPLACE;
GO
PRINT N'1. Phục hồi Full Backup hoàn tất (NORECOVERY).';

-- 2. Phục hồi Differential Backup (Không phục hồi)
RESTORE DATABASE QL_KHACHSAN
FROM DISK = 'D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\DoAn_HeQuanTriCSDL_Nhom1\QL_KHACHSAN_Diff.bak'
WITH NORECOVERY;
GO
PRINT N'2. Phục hồi Differential Backup hoàn tất (NORECOVERY).';

-- 3. Phục hồi Log Backup 1 (Không phục hồi)
RESTORE LOG QL_KHACHSAN
FROM DISK = 'D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\DoAn_HeQuanTriCSDL_Nhom1\QL_KHACHSAN_Log_1.trn'
WITH NORECOVERY;
GO
PRINT N'3. Phục hồi Log Backup 1 hoàn tất (NORECOVERY).';

-- 4. Phục hồi Log Backup 2 (Phục hồi hoàn tất CSDL)
RESTORE LOG QL_KHACHSAN
FROM DISK = 'D:\Soulrain(I)\Word\DoAnMonHoc_HK5\HeQuanTriCoSoDuLieu\DoAn_HeQuanTriCSDL_Nhom1\QL_KHACHSAN_Log_2.trn'
WITH RECOVERY;
GO
PRINT N'4. Phục hồi Log Backup 2 hoàn tất (WITH RECOVERY). CSDL QL_KHACHSAN đã ONLINE.';





