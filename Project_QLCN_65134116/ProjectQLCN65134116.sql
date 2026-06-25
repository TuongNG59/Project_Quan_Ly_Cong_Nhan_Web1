CREATE DATABASE PROJECT_QLCN_65134116
USE PROJECT_QLCN_65134116

--Bảng chuyên môn--
CREATE TABLE ChuyenMon (
    MaChuyenMon INT IDENTITY(1,1) PRIMARY KEY,
    TenChuyenMon NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255)
);


--Bảng bộ phận--
CREATE TABLE BoPhan (
    MaBoPhan INT IDENTITY(1,1) PRIMARY KEY,
    TenBoPhan NVARCHAR(100) NOT NULL,
    MoTa NVARCHAR(255)
);


--Bảng dự án--
CREATE TABLE DuAn (
    MaDuAn INT IDENTITY(1,1) PRIMARY KEY,
    TenDuAn NVARCHAR(200) NOT NULL,
    MoTa NVARCHAR(255),
    TrangThai NVARCHAR(50),
    NgayBatDau DATE,
    NgayKetThuc DATE
);


--Bảng công nhân--
CREATE TABLE CongNhan (
    MaCongNhan INT IDENTITY(1,1) PRIMARY KEY,
    HoTen NVARCHAR(100) NOT NULL,
    NgaySinh DATE,
    GioiTinh BIT NOT NULL,           -- 1: Nam | 0: Nữ
    QuocGia NVARCHAR(50),
    SoDienThoai VARCHAR(20),
    Email NVARCHAR(100),
    DiaChi NVARCHAR(255),
    NgayVaoLam DATE,
    MaChuyenMon INT NOT NULL,
    MaBoPhan INT NOT NULL,
    AnhDaiDien NVARCHAR(255),
    GhiChu NVARCHAR(255),

    CONSTRAINT FK_CongNhan_ChuyenMon FOREIGN KEY (MaChuyenMon)
        REFERENCES ChuyenMon(MaChuyenMon)
        ON UPDATE CASCADE
        ON DELETE CASCADE,

    CONSTRAINT FK_CongNhan_BoPhan FOREIGN KEY (MaBoPhan)
        REFERENCES BoPhan(MaBoPhan)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);


--Bảng chấm công--
CREATE TABLE ChamCong (
    MaChamCong INT IDENTITY(1,1) PRIMARY KEY,
    MaCongNhan INT NOT NULL,
    NgayLam DATE NOT NULL,
    GioVao TIME,
    GioRa TIME,
    TrangThai NVARCHAR(50),   -- Làm, Nghỉ, Trễ,...--
    GhiChu NVARCHAR(255),

    CONSTRAINT FK_ChamCong_CongNhan FOREIGN KEY (MaCongNhan)
        REFERENCES CongNhan(MaCongNhan)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);


--Bảng công nhân - dự án--
CREATE TABLE CongNhan_DuAn (
    MaCongNhan INT NOT NULL,
    MaDuAn INT NOT NULL,
    VaiTro NVARCHAR(100),
    GhiChu NVARCHAR(255),

    CONSTRAINT PK_CongNhan_DuAn PRIMARY KEY (MaCongNhan, MaDuAn),

    CONSTRAINT FK_CNDA_CongNhan FOREIGN KEY (MaCongNhan)
        REFERENCES CongNhan(MaCongNhan)
        ON UPDATE CASCADE
        ON DELETE CASCADE,

    CONSTRAINT FK_CNDA_DuAn FOREIGN KEY (MaDuAn)
        REFERENCES DuAn(MaDuAn)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);


--Bảng lương công nhân--
CREATE TABLE BangLuong (
    MaBangLuong INT IDENTITY(1,1) PRIMARY KEY,
    MaCongNhan INT NOT NULL,
    Thang INT NOT NULL,
    Nam INT NOT NULL,

    LuongCoBan FLOAT NOT NULL,
    SoNgayCong INT NOT NULL,

    PhuCap FLOAT DEFAULT 0,
    Thuong FLOAT DEFAULT 0,
    KhauTru FLOAT DEFAULT 0,

    TongLuong AS (LuongCoBan * SoNgayCong + PhuCap + Thuong - KhauTru),

    GhiChu NVARCHAR(255),

    CONSTRAINT FK_BangLuong_CongNhan FOREIGN KEY (MaCongNhan)
        REFERENCES CongNhan(MaCongNhan)
        ON UPDATE CASCADE
        ON DELETE CASCADE
);

-- Thêm Bộ phận
INSERT INTO BoPhan (TenBoPhan, MoTa) VALUES
(N'Xưởng vỏ tàu', N'Gia công thân vỏ'),
(N'Xưởng máy', N'Lắp đặt động cơ'),
(N'Xưởng điện', N'Hệ thống điện tàu'),
(N'Xưởng hoàn thiện', N'Sơn và hoàn thiện')
GO


-- Thêm Chuyên môn
INSERT INTO ChuyenMon (TenChuyenMon, MoTa) VALUES
(N'Hàn', N'Hàn thân tàu'),
(N'Cơ khí', N'Gia công cơ khí'),
(N'Điện tàu thủy', N'Lắp đặt điện'),
(N'Sơn tàu', N'Sơn và chống gỉ')
GO

GO
CREATE PROCEDURE CongNhan_TimKiem
    @HoTen NVARCHAR(100) = NULL,
    @GioiTinh BIT = NULL,
    @QuocGia NVARCHAR(50) = NULL,
    @MaBoPhan INT = NULL,
    @MaChuyenMon INT = NULL
AS
BEGIN
    SELECT 
        cn.*, 
        bp.TenBoPhan, 
        cm.TenChuyenMon
    FROM CongNhan cn
    JOIN BoPhan bp ON cn.MaBoPhan = bp.MaBoPhan
    JOIN ChuyenMon cm ON cn.MaChuyenMon = cm.MaChuyenMon
    WHERE
        (@HoTen IS NULL OR cn.HoTen LIKE N'%' + @HoTen + '%')
        AND (@GioiTinh IS NULL OR cn.GioiTinh = @GioiTinh)
        AND (@QuocGia IS NULL OR cn.QuocGia LIKE N'%' + @QuocGia + '%')
        AND (@MaBoPhan IS NULL OR cn.MaBoPhan = @MaBoPhan)
        AND (@MaChuyenMon IS NULL OR cn.MaChuyenMon = @MaChuyenMon)
END
GO

CREATE TABLE TaiKhoan_65134116 (
    MaTK INT IDENTITY PRIMARY KEY,
    TenDangNhap NVARCHAR(50) UNIQUE NOT NULL,
    MatKhau NVARCHAR(100) NOT NULL,
    HoTen NVARCHAR(100),
    VaiTro NVARCHAR(20) NOT NULL -- Admin / User
)


INSERT INTO TaiKhoan_65134116 VALUES
('admin65134116', '123', N'Quản trị', 'Admin'),
('user65134116', '123', N'Người dùng', 'User')

