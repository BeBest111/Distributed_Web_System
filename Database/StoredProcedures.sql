-- =============================================
-- SCRIPT TẠO STORED PROCEDURES VÀ TRIGGERS
-- HỆ THỐNG THI TRẮC NGHIỆM PHÂN TÁN
-- =============================================

USE TN_CSDLPT
GO

-- =============================================
-- 1. STORED PROCEDURE: Đăng ký thi
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'SP_DANG_KY_THI') AND type = 'P')
    DROP PROCEDURE SP_DANG_KY_THI
GO

CREATE PROCEDURE SP_DANG_KY_THI
    @MAGV NVARCHAR(10),
    @MALOP NVARCHAR(10),
    @MAMH NVARCHAR(10),
    @TRINHDO NVARCHAR(1),
    @NGAYTHI DATE,
    @LANTHI INT,
    @SOCAU INT,
    @THOIGIAN INT
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra lớp có tồn tại không
    IF NOT EXISTS (SELECT 1 FROM LOP WHERE MALOP = @MALOP)
    BEGIN
        RAISERROR(N'Lớp không tồn tại!', 16, 1)
        RETURN
    END
    
    -- Kiểm tra môn học có tồn tại không
    IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MAMH = @MAMH)
    BEGIN
        RAISERROR(N'Môn học không tồn tại!', 16, 1)
        RETURN
    END
    
    -- Kiểm tra đã đăng ký chưa
    IF EXISTS (SELECT 1 FROM GIAOVIEN_DANGKY 
               WHERE MALOP = @MALOP AND MAMH = @MAMH AND LANTHI = @LANTHI)
    BEGIN
        RAISERROR(N'Lớp đã đăng ký thi môn này ở lần thi này!', 16, 1)
        RETURN
    END
    
    -- Kiểm tra số câu hỏi có đủ không
    DECLARE @SoCauCoSan INT
    SELECT @SoCauCoSan = COUNT(*) 
    FROM BODE 
    WHERE MAMH = @MAMH AND TRINHDO = @TRINHDO
    
    IF @SoCauCoSan < @SOCAU
    BEGIN
        RAISERROR(N'Không đủ số câu hỏi trong bộ đề!', 16, 1)
        RETURN
    END
    
    -- Thêm đăng ký thi
    INSERT INTO GIAOVIEN_DANGKY (MAGV, MALOP, MAMH, TRINHDO, NGAYTHI, LANTHI, SOCAU, THOIGIAN)
    VALUES (@MAGV, @MALOP, @MAMH, @TRINHDO, @NGAYTHI, @LANTHI, @SOCAU, @THOIGIAN)
    
    PRINT N'Đăng ký thi thành công!'
END
GO

-- =============================================
-- 2. STORED PROCEDURE: Lấy câu hỏi thi ngẫu nhiên
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'SP_LAY_CAU_THI_NGAU_NHIEN') AND type = 'P')
    DROP PROCEDURE SP_LAY_CAU_THI_NGAU_NHIEN
GO

CREATE PROCEDURE SP_LAY_CAU_THI_NGAU_NHIEN
    @MAMH NVARCHAR(10),
    @TRINHDO NVARCHAR(1),
    @SOCAU INT,
    @COSO NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Tính toán số câu theo tỷ lệ
    DECLARE @SoCauChinh INT = CEILING(@SOCAU * 0.7)  -- 70% câu trình độ chính
    DECLARE @SoCauPhu INT = @SOCAU - @SoCauChinh     -- 30% câu trình độ thấp hơn
    
    -- Lấy câu hỏi trình độ chính (ưu tiên cơ sở hiện tại)
    DECLARE @CauTrinhDoChinh TABLE (
        CATH INT,
        MAMH NVARCHAR(10),
        MAGV NVARCHAR(10),
        TRINHDO NVARCHAR(1),
        NOIDUNG NVARCHAR(MAX),
        A NVARCHAR(MAX),
        B NVARCHAR(MAX),
        C NVARCHAR(MAX),
        D NVARCHAR(MAX),
        DAP_AN NVARCHAR(1)
    )
    
    -- Lấy câu hỏi trình độ chính
    INSERT INTO @CauTrinhDoChinh
    SELECT TOP (@SoCauChinh) *
    FROM BODE
    WHERE MAMH = @MAMH AND TRINHDO = @TRINHDO
    ORDER BY NEWID()
    
    -- Xác định trình độ thấp hơn
    DECLARE @TrinhDoThap NVARCHAR(1)
    IF @TRINHDO = 'C' SET @TrinhDoThap = 'B'
    ELSE IF @TRINHDO = 'B' SET @TrinhDoThap = 'A'
    ELSE SET @TrinhDoThap = NULL
    
    -- Lấy câu hỏi trình độ thấp hơn (nếu có)
    DECLARE @CauTrinhDoThap TABLE (
        CATH INT,
        MAMH NVARCHAR(10),
        MAGV NVARCHAR(10),
        TRINHDO NVARCHAR(1),
        NOIDUNG NVARCHAR(MAX),
        A NVARCHAR(MAX),
        B NVARCHAR(MAX),
        C NVARCHAR(MAX),
        D NVARCHAR(MAX),
        DAP_AN NVARCHAR(1)
    )
    
    IF @TrinhDoThap IS NOT NULL AND @SoCauPhu > 0
    BEGIN
        INSERT INTO @CauTrinhDoThap
        SELECT TOP (@SoCauPhu) *
        FROM BODE
        WHERE MAMH = @MAMH AND TRINHDO = @TrinhDoThap
        ORDER BY NEWID()
    END
    
    -- Kết hợp và trả về kết quả
    SELECT * FROM @CauTrinhDoChinh
    UNION ALL
    SELECT * FROM @CauTrinhDoThap
    ORDER BY NEWID()
END
GO

-- =============================================
-- 3. TRIGGER: Kiểm tra điểm khi thêm vào bảng điểm
-- =============================================
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'TRG_CHECK_DIEM')
    DROP TRIGGER TRG_CHECK_DIEM
GO

CREATE TRIGGER TRG_CHECK_DIEM
ON BANGDIEM
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM inserted WHERE DIEM < 0 OR DIEM > 10)
    BEGIN
        RAISERROR(N'Điểm phải nằm trong khoảng từ 0 đến 10!', 16, 1)
        ROLLBACK TRANSACTION
        RETURN
    END
END
GO

-- =============================================
-- 4. TRIGGER: Kiểm tra trình độ
-- =============================================
IF EXISTS (SELECT * FROM sys.triggers WHERE name = 'TRG_CHECK_TRINHDO')
    DROP TRIGGER TRG_CHECK_TRINHDO
GO

CREATE TRIGGER TRG_CHECK_TRINHDO
ON BODE
AFTER INSERT, UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    
    IF EXISTS (SELECT 1 FROM inserted WHERE TRINHDO NOT IN ('A', 'B', 'C'))
    BEGIN
        RAISERROR(N'Trình độ phải là A, B hoặc C!', 16, 1)
        ROLLBACK TRANSACTION
        RETURN
    END
END
GO

-- =============================================
-- 5. STORED PROCEDURE: Báo cáo đăng ký thi theo cơ sở
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'SP_BAO_CAO_DANG_KY_THI') AND type = 'P')
    DROP PROCEDURE SP_BAO_CAO_DANG_KY_THI
GO

CREATE PROCEDURE SP_BAO_CAO_DANG_KY_THI
    @TUNGAY DATE,
    @DENNGAY DATE,
    @COSO NVARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;
    
    SELECT 
        ROW_NUMBER() OVER (ORDER BY GD.NGAYTHI) AS STT,
        L.TENLOP,
        MH.TENMH,
        GV.HO + ' ' + GV.TEN AS GIANGVIEN,
        GD.SOCAUTHI,
        GD.NGAYTHI,
        GD.LAN,
        CASE 
            WHEN EXISTS (SELECT 1 FROM BANGDIEM BD 
                        INNER JOIN SINHVIEN SV ON BD.MASV = SV.MASV
                        WHERE SV.MALOP = GD.MALOP 
                        AND BD.MAMH = GD.MAMH 
                        AND BD.LAN = GD.LAN)
            THEN 'X'
            ELSE ''
        END AS DATHI,
        '' AS GHICHU
    FROM GIAOVIEN_DANGKY GD
    INNER JOIN LOP L ON GD.MALOP = L.MALOP
    INNER JOIN MONHOC MH ON GD.MAMH = MH.MAMH
    INNER JOIN GIAOVIEN GV ON GD.MAGV = GV.MAGV
    INNER JOIN KHOA K ON L.MAKH = K.MAKH
    WHERE GD.NGAYTHI BETWEEN @TUNGAY AND @DENNGAY
        AND K.MACS = @COSO
    ORDER BY GD.NGAYTHI
END
GO

-- =============================================
-- 6. VIEW: Thống kê điểm theo lớp
-- =============================================
IF EXISTS (SELECT * FROM sys.views WHERE name = 'VW_THONG_KE_DIEM')
    DROP VIEW VW_THONG_KE_DIEM
GO

CREATE VIEW VW_THONG_KE_DIEM
AS
SELECT 
    L.MALOP,
    L.TENLOP,
    MH.MAMH,
    MH.TENMH,
    BD.LANTHI,
    COUNT(BD.MASV) AS SOSINHVIEN,
    AVG(BD.DIEM) AS DIEMTRUNGBINH,
    MAX(BD.DIEM) AS DIEMCAONHAT,
    MIN(BD.DIEM) AS DIEMTHAPNHAT,
    SUM(CASE WHEN BD.DIEM >= 5 THEN 1 ELSE 0 END) AS SOSVDAT,
    SUM(CASE WHEN BD.DIEM < 5 THEN 1 ELSE 0 END) AS SOSVKHONGDAT
FROM BANGDIEM BD
INNER JOIN SINHVIEN SV ON BD.MASV = SV.MASV
INNER JOIN LOP L ON SV.MALOP = L.MALOP
INNER JOIN MONHOC MH ON BD.MAMH = MH.MAMH
GROUP BY L.MALOP, L.TENLOP, MH.MAMH, MH.TENMH, BD.LANTHI
GO

-- =============================================
-- 7. FUNCTION: Tính điểm chữ
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'FN_TINH_DIEM_CHU') AND type = 'FN')
    DROP FUNCTION FN_TINH_DIEM_CHU
GO

CREATE FUNCTION FN_TINH_DIEM_CHU(@DIEM FLOAT)
RETURNS NVARCHAR(2)
AS
BEGIN
    DECLARE @DIEMCHU NVARCHAR(2)
    
    IF @DIEM >= 9 SET @DIEMCHU = 'A+'
    ELSE IF @DIEM >= 8.5 SET @DIEMCHU = 'A'
    ELSE IF @DIEM >= 8 SET @DIEMCHU = 'B+'
    ELSE IF @DIEM >= 7 SET @DIEMCHU = 'B'
    ELSE IF @DIEM >= 6.5 SET @DIEMCHU = 'C+'
    ELSE IF @DIEM >= 5.5 SET @DIEMCHU = 'C'
    ELSE IF @DIEM >= 5 SET @DIEMCHU = 'D+'
    ELSE IF @DIEM >= 4 SET @DIEMCHU = 'D'
    ELSE SET @DIEMCHU = 'F'
    
    RETURN @DIEMCHU
END
GO

-- =============================================
-- 8. STORED PROCEDURE: Thêm sinh viên
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'SP_THEM_SINHVIEN') AND type = 'P')
    DROP PROCEDURE SP_THEM_SINHVIEN
GO

CREATE PROCEDURE SP_THEM_SINHVIEN
    @MASV NVARCHAR(10),
    @HO NVARCHAR(50),
    @TEN NVARCHAR(20),
    @NGAYSINH DATE,
    @MALOP NVARCHAR(10),
    @PASSWORD NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra mã sinh viên đã tồn tại chưa
    IF EXISTS (SELECT 1 FROM SINHVIEN WHERE MASV = @MASV)
    BEGIN
        RAISERROR(N'Mã sinh viên đã tồn tại!', 16, 1)
        RETURN
    END
    
    -- Kiểm tra lớp có tồn tại không
    IF NOT EXISTS (SELECT 1 FROM LOP WHERE MALOP = @MALOP)
    BEGIN
        RAISERROR(N'Lớp không tồn tại!', 16, 1)
        RETURN
    END
    
    -- Thêm sinh viên
    INSERT INTO SINHVIEN (MASV, HO, TEN, NGAYSINH, MALOP, PASSWORD)
    VALUES (@MASV, @HO, @TEN, @NGAYSINH, @MALOP, @PASSWORD)
    
    PRINT N'Thêm sinh viên thành công!'
END
GO

-- =============================================
-- 9. STORED PROCEDURE: Thêm giảng viên
-- =============================================
IF EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'SP_THEM_GIAOVIEN') AND type = 'P')
    DROP PROCEDURE SP_THEM_GIAOVIEN
GO

CREATE PROCEDURE SP_THEM_GIAOVIEN
    @MAGV NVARCHAR(10),
    @HO NVARCHAR(50),
    @TEN NVARCHAR(20),
    @MAKH NVARCHAR(10),
    @PASSWORD NVARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;
    
    -- Kiểm tra mã giảng viên đã tồn tại chưa
    IF EXISTS (SELECT 1 FROM GIAOVIEN WHERE MAGV = @MAGV)
    BEGIN
        RAISERROR(N'Mã giảng viên đã tồn tại!', 16, 1)
        RETURN
    END
    
    -- Kiểm tra khoa có tồn tại không
    IF NOT EXISTS (SELECT 1 FROM KHOA WHERE MAKH = @MAKH)
    BEGIN
        RAISERROR(N'Khoa không tồn tại!', 16, 1)
        RETURN
    END
    
    -- Thêm giảng viên
    INSERT INTO GIAOVIEN (MAGV, HO, TEN, MAKH, PASSWORD)
    VALUES (@MAGV, @HO, @TEN, @MAKH, @PASSWORD)
    
    PRINT N'Thêm giảng viên thành công!'
END
GO

PRINT N'Tạo stored procedures và triggers thành công!'
GO
