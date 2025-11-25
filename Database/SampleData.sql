-- =============================================
-- SCRIPT TẠO DỮ LIỆU MẪU
-- HỆ THỐNG THI TRẮC NGHIỆM PHÂN TÁN
-- =============================================

USE TN_CSDLPT
GO

-- =============================================
-- 1. Thêm dữ liệu Khoa
-- =============================================
PRINT N'Thêm dữ liệu Khoa...'
GO

IF NOT EXISTS (SELECT 1 FROM KHOA WHERE MAKH = 'CNTT')
    INSERT INTO KHOA (MAKH, TENKH) VALUES ('CNTT', N'Công nghệ thông tin')

IF NOT EXISTS (SELECT 1 FROM KHOA WHERE MAKH = 'KTDN')
    INSERT INTO KHOA (MAKH, TENKH) VALUES ('KTDN', N'Kinh tế doanh nghiệp')

IF NOT EXISTS (SELECT 1 FROM KHOA WHERE MAKH = 'KTQT')
    INSERT INTO KHOA (MAKH, TENKH) VALUES ('KTQT', N'Kinh tế quốc tế')
GO

-- =============================================
-- 2. Thêm dữ liệu Lớp
-- =============================================
PRINT N'Thêm dữ liệu Lớp...'
GO

IF NOT EXISTS (SELECT 1 FROM LOP WHERE MALOP = 'CNTT01')
    INSERT INTO LOP (MALOP, TENLOP, MAKH) VALUES ('CNTT01', N'Công nghệ thông tin 01', 'CNTT')

IF NOT EXISTS (SELECT 1 FROM LOP WHERE MALOP = 'CNTT02')
    INSERT INTO LOP (MALOP, TENLOP, MAKH) VALUES ('CNTT02', N'Công nghệ thông tin 02', 'CNTT')

IF NOT EXISTS (SELECT 1 FROM LOP WHERE MALOP = 'KTDN01')
    INSERT INTO LOP (MALOP, TENLOP, MAKH) VALUES ('KTDN01', N'Kinh tế doanh nghiệp 01', 'KTDN')

IF NOT EXISTS (SELECT 1 FROM LOP WHERE MALOP = 'KTDN02')
    INSERT INTO LOP (MALOP, TENLOP, MAKH) VALUES ('KTDN02', N'Kinh tế doanh nghiệp 02', 'KTDN')
GO

-- =============================================
-- 3. Thêm dữ liệu Môn học
-- =============================================
PRINT N'Thêm dữ liệu Môn học...'
GO

IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MAMH = 'CSDL')
    INSERT INTO MONHOC (MAMH, TENMH) VALUES ('CSDL', N'Cơ sở dữ liệu')

IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MAMH = 'CTRR')
    INSERT INTO MONHOC (MAMH, TENMH) VALUES ('CTRR', N'Cấu trúc rời rạc')

IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MAMH = 'HDH')
    INSERT INTO MONHOC (MAMH, TENMH) VALUES ('HDH', N'Hệ điều hành')

IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MAMH = 'MMT')
    INSERT INTO MONHOC (MAMH, TENMH) VALUES ('MMT', N'Mạng máy tính')

IF NOT EXISTS (SELECT 1 FROM MONHOC WHERE MAMH = 'KTLT')
    INSERT INTO MONHOC (MAMH, TENMH) VALUES ('KTLT', N'Kỹ thuật lập trình')
GO

-- =============================================
-- 4. Thêm dữ liệu Giảng viên
-- =============================================
PRINT N'Thêm dữ liệu Giảng viên...'
GO

IF NOT EXISTS (SELECT 1 FROM GIAOVIEN WHERE MAGV = 'GV001')
    INSERT INTO GIAOVIEN (MAGV, HO, TEN, MAKH, PASSWORD) 
    VALUES ('GV001', N'Nguyễn Văn', N'An', 'CNTT', '123456')

IF NOT EXISTS (SELECT 1 FROM GIAOVIEN WHERE MAGV = 'GV002')
    INSERT INTO GIAOVIEN (MAGV, HO, TEN, MAKH, PASSWORD) 
    VALUES ('GV002', N'Trần Thị', N'Bình', 'CNTT', '123456')

IF NOT EXISTS (SELECT 1 FROM GIAOVIEN WHERE MAGV = 'GV003')
    INSERT INTO GIAOVIEN (MAGV, HO, TEN, MAKH, PASSWORD) 
    VALUES ('GV003', N'Lê Văn', N'Cường', 'KTDN', '123456')

IF NOT EXISTS (SELECT 1 FROM GIAOVIEN WHERE MAGV = 'GV004')
    INSERT INTO GIAOVIEN (MAGV, HO, TEN, MAKH, PASSWORD) 
    VALUES ('GV004', N'Phạm Thị', N'Dung', 'KTDN', '123456')
GO

-- =============================================
-- 5. Thêm dữ liệu Sinh viên
-- =============================================
PRINT N'Thêm dữ liệu Sinh viên...'
GO

IF NOT EXISTS (SELECT 1 FROM SINHVIEN WHERE MASV = 'SV001')
    INSERT INTO SINHVIEN (MASV, HO, TEN, NGAYSINH, MALOP, PASSWORD) 
    VALUES ('SV001', N'Nguyễn', N'An', '2003-01-15', 'CNTT01', '123456')

IF NOT EXISTS (SELECT 1 FROM SINHVIEN WHERE MASV = 'SV002')
    INSERT INTO SINHVIEN (MASV, HO, TEN, NGAYSINH, MALOP, PASSWORD) 
    VALUES ('SV002', N'Trần', N'Bình', '2003-02-20', 'CNTT01', '123456')

IF NOT EXISTS (SELECT 1 FROM SINHVIEN WHERE MASV = 'SV003')
    INSERT INTO SINHVIEN (MASV, HO, TEN, NGAYSINH, MALOP, PASSWORD) 
    VALUES ('SV003', N'Lê', N'Cường', '2003-03-25', 'CNTT01', '123456')

IF NOT EXISTS (SELECT 1 FROM SINHVIEN WHERE MASV = 'SV004')
    INSERT INTO SINHVIEN (MASV, HO, TEN, NGAYSINH, MALOP, PASSWORD) 
    VALUES ('SV004', N'Phạm', N'Dung', '2003-04-30', 'CNTT02', '123456')

IF NOT EXISTS (SELECT 1 FROM SINHVIEN WHERE MASV = 'SV005')
    INSERT INTO SINHVIEN (MASV, HO, TEN, NGAYSINH, MALOP, PASSWORD) 
    VALUES ('SV005', N'Hoàng', N'Em', '2003-05-10', 'CNTT02', '123456')

IF NOT EXISTS (SELECT 1 FROM SINHVIEN WHERE MASV = 'SV006')
    INSERT INTO SINHVIEN (MASV, HO, TEN, NGAYSINH, MALOP, PASSWORD) 
    VALUES ('SV006', N'Vũ', N'Giang', '2003-06-15', 'KTDN01', '123456')

IF NOT EXISTS (SELECT 1 FROM SINHVIEN WHERE MASV = 'SV007')
    INSERT INTO SINHVIEN (MASV, HO, TEN, NGAYSINH, MALOP, PASSWORD) 
    VALUES ('SV007', N'Đỗ', N'Hồng', '2003-07-20', 'KTDN01', '123456')

IF NOT EXISTS (SELECT 1 FROM SINHVIEN WHERE MASV = 'SV008')
    INSERT INTO SINHVIEN (MASV, HO, TEN, NGAYSINH, MALOP, PASSWORD) 
    VALUES ('SV008', N'Bùi', N'Ích', '2003-08-25', 'KTDN02', '123456')
GO

-- =============================================
-- 6. Thêm dữ liệu Bộ đề (Câu hỏi)
-- =============================================
PRINT N'Thêm dữ liệu Bộ đề...'
GO

-- Câu hỏi môn Cơ sở dữ liệu
INSERT INTO BODE (MAMH, MAGV, TRINHDO, NOIDUNG, A, B, C, D, DAP_AN)
VALUES 
('CSDL', 'GV001', 'A', N'SQL là viết tắt của?', N'Structured Query Language', N'Simple Query Language', N'Standard Query Language', N'None of the above', 'A'),
('CSDL', 'GV001', 'A', N'Khóa chính trong cơ sở dữ liệu có tác dụng gì?', N'Xác định duy nhất một bản ghi', N'Tăng tốc độ truy vấn', N'Lưu trữ dữ liệu', N'Không có tác dụng', 'A'),
('CSDL', 'GV001', 'B', N'Câu lệnh nào dùng để lấy dữ liệu từ bảng?', N'INSERT', N'SELECT', N'UPDATE', N'DELETE', 'B'),
('CSDL', 'GV001', 'B', N'JOIN được sử dụng để làm gì?', N'Kết hợp dữ liệu từ nhiều bảng', N'Xóa dữ liệu', N'Cập nhật dữ liệu', N'Tạo bảng mới', 'A'),
('CSDL', 'GV001', 'C', N'ACID trong cơ sở dữ liệu là gì?', N'Atomicity, Consistency, Isolation, Durability', N'Access, Control, Integrity, Data', N'All, Create, Insert, Delete', N'None of the above', 'A'),
('CSDL', 'GV001', 'C', N'Normalization trong CSDL có mục đích gì?', N'Giảm dư thừa dữ liệu', N'Tăng tốc độ', N'Tạo backup', N'Xóa dữ liệu', 'A')

-- Câu hỏi môn Kỹ thuật lập trình
INSERT INTO BODE (MAMH, MAGV, TRINHDO, NOIDUNG, A, B, C, D, DAP_AN)
VALUES 
('KTLT', 'GV002', 'A', N'Biến trong lập trình là gì?', N'Vùng nhớ lưu trữ dữ liệu', N'Một hàm', N'Một lớp', N'Một object', 'A'),
('KTLT', 'GV002', 'A', N'Vòng lặp for dùng để làm gì?', N'Lặp lại một đoạn code', N'Kiểm tra điều kiện', N'Khai báo biến', N'Không làm gì', 'A'),
('KTLT', 'GV002', 'B', N'OOP là viết tắt của?', N'Object Oriented Programming', N'Online Operation Programming', N'Open Object Programming', N'None of the above', 'A'),
('KTLT', 'GV002', 'B', N'Đặc tính nào KHÔNG phải của OOP?', N'Encapsulation', N'Inheritance', N'Polymorphism', N'Compilation', 'D'),
('KTLT', 'GV002', 'C', N'Exception handling dùng để làm gì?', N'Xử lý lỗi', N'Tăng tốc độ', N'Tạo object', N'Khai báo biến', 'A'),
('KTLT', 'GV002', 'C', N'Interface khác class như thế nào?', N'Interface không có implementation', N'Interface có implementation', N'Không khác nhau', N'Interface là class', 'A')

-- Câu hỏi môn Hệ điều hành
INSERT INTO BODE (MAMH, MAGV, TRINHDO, NOIDUNG, A, B, C, D, DAP_AN)
VALUES 
('HDH', 'GV001', 'A', N'HDH là viết tắt của?', N'Hệ điều hành', N'Hệ thống điều khiển', N'Hệ thống dữ liệu', N'None of the above', 'A'),
('HDH', 'GV001', 'A', N'Process là gì?', N'Chương trình đang chạy', N'File trên đĩa', N'Thư mục', N'Không phải cái nào', 'A'),
('HDH', 'GV001', 'B', N'Thread khác process như thế nào?', N'Thread nhẹ hơn process', N'Thread nặng hơn process', N'Không khác nhau', N'Thread không tồn tại', 'A'),
('HDH', 'GV001', 'B', N'Deadlock xảy ra khi nào?', N'Các process chờ nhau', N'Process kết thúc', N'Thread bắt đầu', N'File được mở', 'A'),
('HDH', 'GV001', 'C', N'Virtual memory là gì?', N'Bộ nhớ ảo mở rộng RAM', N'Bộ nhớ thật', N'Bộ nhớ cache', N'Không tồn tại', 'A'),
('HDH', 'GV001', 'C', N'Scheduling algorithm nào tốt nhất?', N'Tùy vào yêu cầu', N'FCFS', N'Round Robin', N'Priority', 'A')
GO

PRINT N'Thêm dữ liệu mẫu thành công!'
GO
