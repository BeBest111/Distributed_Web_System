# REVISE - CHUẨN BỊ CÂU TRẢ LỜI BẢO VỆ ĐỀ TÀI
## HỆ THỐNG THI TRẮC NGHIỆM PHÂN TÁN

---

## I. KIẾN THỨC CƠ SỞ DỮ LIỆU PHÂN TÁN

### 1. Định nghĩa Giao tác phân tán (Distributed Transaction)
**Câu hỏi:** Định nghĩa giao tác phân tán?

**Trả lời:**
- Giao tác phân tán là một giao tác thực hiện trên nhiều site (node) khác nhau trong hệ thống CSDL phân tán
- Các thao tác của giao tác có thể truy cập dữ liệu ở nhiều site khác nhau
- Phải đảm bảo tính ACID (Atomicity, Consistency, Isolation, Durability) trên toàn bộ hệ thống phân tán
- Sử dụng giao thức 2PC (Two-Phase Commit) để đảm bảo tính nhất quán

**Ví dụ trong dự án:**
```sql
-- Giao tác đăng ký thi: cập nhật ở cơ sở hiện tại và đồng bộ sang cơ sở khác
BEGIN DISTRIBUTED TRANSACTION
    -- Thêm vào GIAOVIEN_DANGKY tại site hiện tại
    INSERT INTO GIAOVIEN_DANGKY(...)
    -- Đồng bộ sang site còn lại qua Merge Replication
COMMIT TRANSACTION
```

---

### 2. Phân loại phân mảnh (Fragmentation)
**Câu hỏi:** Các loại phân mảnh trong CSDL phân tán?

**Trả lời:**

#### a. Phân mảnh ngang (Horizontal Fragmentation)
- Chia bảng theo hàng (rows) dựa trên điều kiện
- Mỗi fragment chứa tập con các bản ghi thỏa mãn điều kiện

**Ví dụ trong dự án:**
```sql
-- KHOA phân mảnh ngang theo MACS
-- Fragment 1 (CS1): WHERE MACS = 'CS1'
-- Fragment 2 (CS2): WHERE MACS = 'CS2'

-- LOP phân mảnh ngang dựa trên KHOA
-- Fragment 1 (CS1): JOIN với KHOA WHERE MACS = 'CS1'
-- Fragment 2 (CS2): JOIN với KHOA WHERE MACS = 'CS2'
```

#### b. Phân mảnh dọc (Vertical Fragmentation)
- Chia bảng theo cột (columns)
- Mỗi fragment chứa tập con các thuộc tính
- Phải giữ khóa chính ở tất cả các fragment

**Ví dụ:**
```sql
-- Bảng GIAOVIEN có thể phân mảnh dọc:
-- Fragment 1: MAGV, HO, TEN, DIACHI (thông tin cá nhân)
-- Fragment 2: MAGV, LUONG, CHUCVU (thông tin công việc)
```

#### c. Phân mảnh hỗn hợp (Mixed/Hybrid Fragmentation)
- Kết hợp phân mảnh ngang và dọc

**Trong dự án sử dụng:**
- **Phân mảnh ngang:** KHOA, LOP, SINHVIEN, GIAOVIEN (theo cơ sở)
- **Nhân bản:** MONHOC, BODE (toàn bộ ở cả 2 site)

---

### 3. Ưu/Khuyết điểm khi nhân bản dữ liệu
**Câu hỏi:** Ưu và khuyết điểm của việc nhân bản một quan hệ?

**Trả lời:**

#### Ưu điểm:
1. **Tăng tính sẵn sàng (Availability):**
   - Nếu một site bị lỗi, các site khác vẫn có dữ liệu
   - Hệ thống vẫn hoạt động bình thường

2. **Tăng hiệu năng truy vấn (Query Performance):**
   - Truy vấn cục bộ nhanh hơn truy vấn từ xa
   - Giảm tải mạng, không cần truy cập site khác

3. **Tăng khả năng mở rộng (Scalability):**
   - Phân tải truy vấn đọc ra nhiều site

**Ví dụ trong dự án:**
```sql
-- MONHOC được nhân bản toàn bộ ở CS1 và CS2
-- Khi sinh viên CS1 thi, truy vấn trực tiếp MONHOC tại CS1
-- Khi sinh viên CS2 thi, truy vấn trực tiếp MONHOC tại CS2
-- Không cần Linked Server -> nhanh hơn
```

#### Khuyết điểm:
1. **Tốn không gian lưu trữ:**
   - Dữ liệu bị trùng lặp ở nhiều site
   
2. **Phức tạp trong đồng bộ:**
   - Phải đảm bảo tính nhất quán giữa các bản sao
   - Cần cơ chế đồng bộ (Merge Replication, Transactional Replication)

3. **Chi phí cập nhật cao:**
   - Mỗi lần cập nhật phải đồng bộ sang tất cả các site
   - Có thể xảy ra conflict khi cập nhật đồng thời

**Trong dự án:**
```sql
-- MONHOC nhân bản toàn bộ
-- Ưu: Sinh viên cả 2 CS đều truy vấn nhanh
-- Khuyết: Khi thêm/sửa môn học phải đồng bộ qua Merge Replication

-- BODE nhân bản toàn bộ  
-- Ưu: Lấy câu hỏi thi nhanh, không cần Linked Server
-- Khuyết: Khi giảng viên thêm đề mới phải chờ đồng bộ
```

---

### 4. Tính trong suốt phân tán (Transparency)
**Câu hỏi:** Các loại tính trong suốt trong CSDL phân tán?

**Trả lời:**

#### a. Tính trong suốt về vị trí (Location Transparency)
- Người dùng không cần biết dữ liệu lưu ở site nào
- Truy vấn như CSDL tập trung

**Trong dự án:**
```sql
-- View để ẩn vị trí dữ liệu
CREATE VIEW VW_ALL_SINHVIEN AS
SELECT * FROM SINHVIEN  -- Site hiện tại
UNION ALL
SELECT * FROM [LINK_CS2].TN_CSDLPT.dbo.SINHVIEN  -- Site từ xa
```

#### b. Tính trong suốt về phân mảnh (Fragmentation Transparency)
- Người dùng không cần biết dữ liệu bị phân mảnh như thế nào
- Truy vấn toàn bộ bảng logic

**Trong dự án:**
```sql
-- Stored Procedure ẩn phân mảnh
CREATE PROCEDURE SP_BAO_CAO_DANG_KY_THI
    @TUNGAY DATE,
    @DENNGAY DATE,
    @COSO NVARCHAR(10)
AS
BEGIN
    -- Logic tự động lọc theo COSO mà user không cần biết
    WHERE K.MACS = @COSO
END
```

#### c. Tính trong suốt về nhân bản (Replication Transparency)
- Người dùng không biết dữ liệu được nhân bản
- Hệ thống tự động chọn bản sao gần nhất

**Trong dự án:**
```sql
-- MONHOC có 2 bản tại CS1 và CS2
-- Application tự động truy vấn bản local
DataProvider.CurrentCoSo = "CS1"; // Tự động dùng MONHOC tại CS1
```

---

### 5. Tối ưu truy vấn trên HTPT
**Câu hỏi:** Các kỹ thuật tối ưu truy vấn trên hệ thống phân tán?

**Trả lời:**

#### a. Giảm truyền dữ liệu giữa các site (Reduce Data Transfer)
```sql
-- SAI: Lấy toàn bộ dữ liệu về rồi lọc
SELECT * FROM [LINK_CS2].TN_CSDLPT.dbo.BANGDIEM
WHERE MASV = '001'  -- Lọc sau khi lấy về

-- ĐÚNG: Lọc tại site từ xa
SELECT * FROM OPENQUERY(LINK_CS2, 
    'SELECT * FROM TN_CSDLPT.dbo.BANGDIEM WHERE MASV = ''001'''
)  -- Lọc trước khi truyền
```

#### b. Sử dụng Semijoin
```sql
-- Thay vì JOIN trực tiếp, gửi danh sách khóa trước
DECLARE @DanhSachMASV TABLE (MASV NVARCHAR(10))
INSERT INTO @DanhSachMASV SELECT MASV FROM SINHVIEN WHERE MALOP = 'CS1-01'

-- Chỉ lấy bản ghi cần thiết từ site từ xa
SELECT * FROM [LINK_CS2].TN_CSDLPT.dbo.BANGDIEM
WHERE MASV IN (SELECT MASV FROM @DanhSachMASV)
```

#### c. Sử dụng index phù hợp
```sql
-- Tạo index trên cột thường dùng trong JOIN/WHERE
CREATE INDEX IX_BANGDIEM_MASV ON BANGDIEM(MASV)
CREATE INDEX IX_GIAOVIEN_DANGKY_NGAYTHI ON GIAOVIEN_DANGKY(NGAYTHI)
```

#### d. Partition Elimination
```sql
-- Stored Procedure có WHERE theo COSO -> chỉ truy vấn 1 partition
WHERE K.MACS = @COSO  -- Không cần quét toàn bộ KHOA
```

#### e. Caching/Materialized View
```sql
-- Tạo View có index để cache kết quả thường dùng
CREATE VIEW VW_THONG_KE_DIEM
WITH SCHEMABINDING
AS
SELECT L.MALOP, MH.MAMH, AVG(BD.DIEM) AS DIEMTB
FROM dbo.BANGDIEM BD
JOIN dbo.LOP L ON ...
GROUP BY L.MALOP, MH.MAMH

CREATE UNIQUE CLUSTERED INDEX IX_VW ON VW_THONG_KE_DIEM(MALOP, MAMH)
```

**5 phương pháp tối ưu truy vấn phân tán:**
1. **Reduce data transfer** (giảm truyền dữ liệu)
2. **Semijoin** (nửa kết nối)
3. **Push selection/projection** (đẩy lọc/chiếu xuống site)
4. **Parallel execution** (thực thi song song)
5. **Caching/Materialized views** (cache kết quả)

---

## II. KIẾN TRÚC HỆ THỐNG

### 6. Sơ đồ Linked Server
**Câu hỏi:** Vẽ sơ đồ và giải thích cách tạo Linked Server?

**Trả lời:**

```
┌─────────────────────────────────────────────────────────┐
│                   PUBLISHER (CS1)                       │
│  Server: .\CSDLPT_NHOM11                               │
│  Database: TN_CSDLPT                                   │
│  - KHOA (CS1)                                          │
│  - LOP (CS1)                                           │
│  - SINHVIEN (CS1)                                      │
│  - GIAOVIEN (CS1)                                      │
│  - MONHOC (replicated)                                 │
│  - BODE (replicated)                                   │
│                                                         │
│  Linked Server: LINK_CS2 ────────────────────┐        │
└─────────────────────────────────────────────┼─────────┘
                                              │
                              Merge Replication (bidirectional)
                                              │
┌─────────────────────────────────────────────┼─────────┐
│  Linked Server: LINK_CS1 ───────────────────┘        │
│                                                        │
│                   SUBSCRIBER (CS2)                    │
│  Server: .\CSDLPT_NHOM11_CS2                         │
│  Database: TN_CSDLPT                                 │
│  - KHOA (CS2)                                        │
│  - LOP (CS2)                                         │
│  - SINHVIEN (CS2)                                    │
│  - GIAOVIEN (CS2)                                    │
│  - MONHOC (replicated)                               │
│  - BODE (replicated)                                 │
└──────────────────────────────────────────────────────┘
```

**Câu lệnh tạo Linked Server:**
```sql
-- Tại CS1, tạo Linked Server tới CS2
EXEC sp_addlinkedserver 
    @server = 'LINK_CS2',
    @srvproduct = '',
    @provider = 'SQLNCLI',
    @datasrc = '.\CSDLPT_NHOM11_CS2'

EXEC sp_addlinkedsrvlogin 
    @rmtsrvname = 'LINK_CS2',
    @useself = 'FALSE',
    @rmtuser = 'sa',
    @rmtpassword = '123456'

-- Test kết nối
SELECT * FROM [LINK_CS2].TN_CSDLPT.dbo.KHOA
```

---

### 7. Merge Replication vs Transactional Replication
**Câu hỏi:** Giải thích sự khác biệt và khi nào dùng?

**Trả lời:**

#### Merge Replication (Dùng trong dự án)
- **Đặc điểm:**
  - Cập nhật 2 chiều (bidirectional)
  - Publisher và Subscriber đều có thể cập nhật
  - Tự động giải quyết conflict
  
- **Khi nào dùng:**
  - Nhiều site cần cập nhật cùng dữ liệu
  - Cho phép offline, sync sau
  - Ưu tiên tính sẵn sàng hơn tính nhất quán tức thì

**Trong dự án:**
```sql
-- MONHOC: Giảng viên CS1 thêm môn mới -> sync sang CS2
-- BODE: Giảng viên CS2 thêm đề thi -> sync sang CS1
-- Nếu conflict (cùng MAMH), dùng rule: "Latest Wins"
```

#### Transactional Replication
- **Đặc điểm:**
  - Cập nhật 1 chiều (Publisher -> Subscriber)
  - Đồng bộ gần real-time
  - Subscriber chỉ đọc

- **Khi nào dùng:**
  - Cần đồng bộ tức thì
  - Subscriber chỉ đọc dữ liệu
  - Reporting, Data Warehouse

---

### 8. Article trong Replication
**Câu hỏi:** Article là gì? Cấu hình như thế nào?

**Trả lời:**

**Article** là đơn vị nhỏ nhất được nhân bản trong Replication, có thể là:
- Toàn bộ bảng
- Một subset của bảng (filter rows/columns)
- Stored Procedure
- View
- User-Defined Function

**Cấu hình Article trong dự án:**

```sql
-- Bảng MONHOC - nhân bản toàn bộ
Article: MONHOC
  - Type: Table
  - Filter: None (toàn bộ dữ liệu)
  - Column Filter: All columns
  - Conflict Resolution: Latest Wins

-- Bảng BODE - nhân bản toàn bộ
Article: BODE
  - Type: Table
  - Filter: None
  - Column Filter: All columns
  - Conflict Resolution: Latest Wins

-- Bảng BANGDIEM - có thể filter theo MACS
Article: BANGDIEM_CS1
  - Type: Table  
  - Row Filter: JOIN với SINHVIEN -> LOP -> KHOA WHERE MACS='CS1'
  - Conflict Resolution: Latest Wins
```

**Lưu ý về User/Role trong Article:**
- **SAI:** Replicate User/Role từ system tables
- **ĐÚNG:** Tạo User/Role riêng tại mỗi Subscriber
- Hoặc dùng script tạo login/user tự động

---

## III. QUI TẮC RÀNG BUỘC

### 9. Các qui tắc trong hệ thống phân tán
**Câu hỏi:** Nêu các qui tắc kiểm tra ràng buộc trong dự án?

**Trả lời:**

#### Qui tắc 1: Kiểm tra MANV trùng trên toàn hệ thống
```sql
-- Khi thêm giảng viên mới, phải kiểm tra cả 2 site
CREATE TRIGGER TRG_CHECK_MAGV_DUPLICATE
ON GIAOVIEN
INSTEAD OF INSERT
AS
BEGIN
    -- Kiểm tra site hiện tại
    IF EXISTS (SELECT 1 FROM GIAOVIEN WHERE MAGV IN (SELECT MAGV FROM inserted))
    BEGIN
        RAISERROR(N'Mã giảng viên đã tồn tại tại site này!', 16, 1)
        RETURN
    END
    
    -- Kiểm tra site từ xa
    IF EXISTS (
        SELECT 1 FROM [LINK_CS2].TN_CSDLPT.dbo.GIAOVIEN 
        WHERE MAGV IN (SELECT MAGV FROM inserted)
    )
    BEGIN
        RAISERROR(N'Mã giảng viên đã tồn tại tại site khác!', 16, 1)
        RETURN
    END
    
    -- OK, thêm vào
    INSERT INTO GIAOVIEN SELECT * FROM inserted
END
```

#### Qui tắc 2: Không cho xóa giảng viên đang có đề thi
```sql
CREATE TRIGGER TRG_DELETE_GIAOVIEN
ON GIAOVIEN
INSTEAD OF DELETE
AS
BEGIN
    -- Kiểm tra có đề thi không (cả 2 site)
    IF EXISTS (
        SELECT 1 FROM BODE WHERE MAGV IN (SELECT MAGV FROM deleted)
        UNION
        SELECT 1 FROM [LINK_CS2].TN_CSDLPT.dbo.BODE 
        WHERE MAGV IN (SELECT MAGV FROM deleted)
    )
    BEGIN
        RAISERROR(N'Không thể xóa giảng viên đang có đề thi!', 16, 1)
        RETURN
    END
    
    DELETE FROM GIAOVIEN WHERE MAGV IN (SELECT MAGV FROM deleted)
END
```

#### Qui tắc 3: Kiểm tra điểm hợp lệ (0-10)
```sql
CREATE TRIGGER TRG_CHECK_DIEM
ON BANGDIEM
AFTER INSERT, UPDATE
AS
BEGIN
    IF EXISTS (SELECT 1 FROM inserted WHERE DIEM < 0 OR DIEM > 10)
    BEGIN
        RAISERROR(N'Điểm phải trong khoảng 0-10!', 16, 1)
        ROLLBACK TRANSACTION
    END
END
```

**Quan hệ giữa các qui tắc khi phân tán:**
- Qui tắc trên dữ liệu cục bộ: Trigger tại mỗi site
- Qui tắc trên dữ liệu toàn cục: Phải kiểm tra qua Linked Server
- Qui tắc trên dữ liệu nhân bản: Merge Replication tự động đồng bộ

---

## IV. XỬ LÝ TRONG ỨNG DỤNG

### 10. Xử lý đăng nhập phân quyền
**Câu hỏi:** Giải thích flow đăng nhập và phân quyền?

**Trả lời:**

```csharp
// LoginController.cs
public IActionResult Login(string username, string password)
{
    // 1. Kiểm tra trong bảng QUANTRI
    DataTable dt = ExecuteQuery(
        "SELECT * FROM QUANTRI WHERE TENDN = @user AND MATKHAU = @pass",
        username, password
    );
    
    if (dt.Rows.Count > 0)
    {
        string role = dt.Rows[0]["VAITRO"].ToString();  // TRUSOCHINH / COSO
        string coSo = dt.Rows[0]["COSO"].ToString();     // CS1 / CS2
        
        // 2. Lưu vào Session
        Session["Username"] = username;
        Session["Role"] = "QuanTri";
        Session["VaiTro"] = role;   // TRUSOCHINH hoặc COSO
        Session["CoSo"] = coSo;      // CS1 hoặc CS2
        
        // 3. Set DataProvider.CurrentCoSo để truy vấn đúng site
        DataProvider.CurrentCoSo = coSo;
        
        // 4. Redirect theo vai trò
        if (role == "TRUSOCHINH")
            return RedirectToAction("AdminDashboard");
        else
            return RedirectToAction("CoSoDashboard");
    }
    
    // Tương tự với GIAOVIEN, SINHVIEN...
}
```

**Phân quyền trong BaseController:**
```csharp
public class BaseController : Controller
{
    protected override void OnActionExecuting(ActionExecutingContext context)
    {
        var username = HttpContext.Session.GetString("Username");
        var role = HttpContext.Session.GetString("Role");
        var vaiTro = HttpContext.Session.GetString("VaiTro");
        var coSo = HttpContext.Session.GetString("CoSo");
        
        // Kiểm tra đăng nhập
        if (string.IsNullOrEmpty(username))
        {
            context.Result = new RedirectResult("/Login");
            return;
        }
        
        // Set CoSo để truy vấn đúng
        DataProvider.CurrentCoSo = coSo;
        
        base.OnActionExecuting(context);
    }
}
```

**Role mapping:**
- `admin` → VaiTro = TRUSOCHINH → Xem cả CS1 và CS2
- `cs1admin` → VaiTro = COSO, CoSo = CS1 → Chỉ xem CS1
- `cs2admin` → VaiTro = COSO, CoSo = CS2 → Chỉ xem CS2

---

### 11. Xử lý xem báo cáo theo quyền
**Câu hỏi:** Admin xem cả 2 cơ sở, cs1admin/cs2admin chỉ xem cơ sở mình?

**Trả lời:**

```csharp
[HttpGet]
public JsonResult GetDanhSachDangKy(DateTime tuNgay, DateTime denNgay)
{
    var vaiTro = HttpContext.Session.GetString("VaiTro");
    var coSo = HttpContext.Session.GetString("CoSo");
    
    if (vaiTro == "TRUSOCHINH")
    {
        // Admin: Lấy cả 2 cơ sở
        DataTable dtCS1 = ThiBLL.Instance.GetBaoCaoDangKy(tuNgay, denNgay, "CS1");
        DataTable dtCS2 = ThiBLL.Instance.GetBaoCaoDangKy(tuNgay, denNgay, "CS2");
        
        var result = new
        {
            success = true,
            cs1 = ConvertDataTable(dtCS1),
            cs2 = ConvertDataTable(dtCS2)
        };
        return Json(result);
    }
    else
    {
        // cs1admin / cs2admin: Chỉ lấy cơ sở mình
        DataTable dt = ThiBLL.Instance.GetBaoCaoDangKy(tuNgay, denNgay, coSo);
        
        var result = new
        {
            success = true,
            data = ConvertDataTable(dt),
            coSo = coSo
        };
        return Json(result);
    }
}
```

**JavaScript hiển thị:**
```javascript
function xemBaoCao() {
    $.get('/BaoCao/GetDanhSachDangKy', { tuNgay, denNgay }, function(result) {
        if (result.cs1 && result.cs2) {
            // Admin: Hiển thị 2 bảng
            hienThiBaoCaoCS1(result.cs1);
            hienThiBaoCaoCS2(result.cs2);
        } else {
            // cs1admin/cs2admin: Hiển thị 1 bảng
            hienThiBaoCao(result.data, result.coSo);
        }
    });
}
```

---

### 12. Xử lý chuyển nhân viên giữa các cơ sở
**Câu hỏi:** Xử lý chuyển giảng viên từ CS1 sang CS2?

**Trả lời:**

```sql
CREATE PROCEDURE SP_CHUYEN_GIAOVIEN
    @MAGV NVARCHAR(10),
    @COSO_MOI NVARCHAR(10)
AS
BEGIN
    DECLARE @COSO_CU NVARCHAR(10)
    
    -- 1. Xác định cơ sở cũ
    IF EXISTS (SELECT 1 FROM GIAOVIEN WHERE MAGV = @MAGV)
        SET @COSO_CU = (SELECT MACS FROM KHOA K 
                        JOIN GIAOVIEN GV ON ... 
                        WHERE GV.MAGV = @MAGV)
    
    -- 2. Kiểm tra có thể chuyển không
    IF EXISTS (SELECT 1 FROM BODE WHERE MAGV = @MAGV)
    BEGIN
        RAISERROR(N'Không thể chuyển GV đang có đề thi!', 16, 1)
        RETURN
    END
    
    -- 3. Copy sang site mới
    IF @COSO_MOI = 'CS2'
    BEGIN
        INSERT INTO [LINK_CS2].TN_CSDLPT.dbo.GIAOVIEN
        SELECT * FROM GIAOVIEN WHERE MAGV = @MAGV
    END
    
    -- 4. Xóa ở site cũ
    DELETE FROM GIAOVIEN WHERE MAGV = @MAGV
    
    PRINT N'Chuyển giảng viên thành công!'
END
```

**Xử lý chuyển ngược lại:**
- Dùng SP tương tự, chỉ đổi chiều INSERT/DELETE
- Hoặc dùng parameter `@DIRECTION` để linh hoạt

---

### 13. Xử lý tồn kho/số lượng
**Câu hỏi:** Xử lý số câu thi khi 2 VT trùng nhau trên 1 phiếu?

**Trả lời:**

**Vấn đề:** Trong bảng GIAOVIEN_DANGKY, nếu cùng 1 lớp thi 2 lần (LAN=1, LAN=2) với cùng môn học, số câu thi khác nhau.

```sql
-- Stored Procedure lấy câu hỏi phải lọc đúng LAN
CREATE PROCEDURE SP_LAY_CAU_THI_NGAU_NHIEN
    @MAMH NVARCHAR(10),
    @TRINHDO NCHAR(1),
    @SOCAU INT,  -- Số câu thi của lần thi này
    @COSO NVARCHAR(10),
    @LAN INT     -- Thêm parameter LAN
AS
BEGIN
    -- Lấy đúng SOCAU theo LAN
    SELECT TOP (@SOCAU) * 
    FROM BODE 
    WHERE MAMH = @MAMH AND TRINHDO = @TRINHDO
    ORDER BY NEWID()
END
```

**Tương tự với Phiếu Xuất vật tư:**
- Kiểm tra tồn kho trước khi xuất
- Nếu xuất 2 dòng cùng VT, cộng dồn số lượng

---

## V. CÂU HỎI NÂNG CAO

### 14. Xử lý song song (Parallel Processing)
**Câu hỏi:** Dự án có xử lý song song không?

**Trả lời:**

**Hiện tại:** CHƯA CÓ xử lý song song

**Có thể cải tiến:**

```csharp
// Sử dụng Task.WhenAll để truy vấn song song 2 site
public async Task<JsonResult> GetBaoCaoAdmin(DateTime tuNgay, DateTime denNgay)
{
    var taskCS1 = Task.Run(() => GetBaoCaoCS1(tuNgay, denNgay));
    var taskCS2 = Task.Run(() => GetBaoCaoCS2(tuNgay, denNgay));
    
    await Task.WhenAll(taskCS1, taskCS2);
    
    return Json(new { 
        cs1 = taskCS1.Result, 
        cs2 = taskCS2.Result 
    });
}
```

**Hoặc dùng SQL Server Query Parallelism:**
```sql
-- SQL Server tự động chia query thành nhiều thread
SELECT * FROM BANGDIEM
WHERE MASV IN (...)
OPTION (MAXDOP 4)  -- Dùng tối đa 4 CPU cores
```

---

### 15. Tính tái thiết (Recovery)
**Câu hỏi:** Xử lý tái thiết khi 1 site bị lỗi?

**Trả lời:**

#### a. Khi CS2 bị lỗi:
1. **CS1 vẫn hoạt động bình thường:**
   - Sinh viên CS1 vẫn thi được (dữ liệu local)
   - Sinh viên CS2 KHÔNG thi được (site chết)

2. **Khôi phục CS2:**
   ```sql
   -- Restore database từ backup
   RESTORE DATABASE TN_CSDLPT
   FROM DISK = 'D:\Backup\TN_CSDLPT_CS2.bak'
   WITH REPLACE
   
   -- Reinitialize Replication Subscription
   EXEC sp_reinitmergepullsubscription
   ```

3. **Merge Replication tự động đồng bộ:**
   - Các thay đổi ở CS1 trong lúc CS2 chết sẽ được sync lại

#### b. Khi cả 2 site đều sống:
- **Agent Service** chạy định kỳ để đồng bộ
- Conflict tự động giải quyết theo rule "Latest Wins"

---

### 16. Stored Procedure trong suốt phân tán
**Câu hỏi:** SP có trong suốt phân tán không?

**Trả lời:**

**CÓ - Stored Procedure ẩn đi logic phân tán:**

```sql
CREATE PROCEDURE SP_BAO_CAO_DANG_KY_THI
    @TUNGAY DATE,
    @DENNGAY DATE,
    @COSO NVARCHAR(10)
AS
BEGIN
    -- User chỉ cần gọi SP với @COSO
    -- SP tự động JOIN với KHOA để lọc theo COSO
    -- User không cần biết dữ liệu bị phân mảnh
    
    SELECT ...
    FROM GIAOVIEN_DANGKY GD
    JOIN KHOA K ON ...
    WHERE K.MACS = @COSO  -- Ẩn logic phân mảnh
END
```

**Application gọi:**
```csharp
// Developer không cần biết dữ liệu ở đâu
DataTable dt = ExecuteStoredProcedure("SP_BAO_CAO_DANG_KY_THI", 
    tuNgay, denNgay, "CS1");
```

---

### 17. Agent Service để đồng bộ
**Câu hỏi:** Dùng Agent Service như thế nào?

**Trả lời:**

**SQL Server Agent Jobs:**

```sql
-- Job 1: Merge Replication Agent (tự động tạo khi setup Replication)
Job Name: CSDLPT_NHOM11-TN_CSDLPT-Merge-1
Schedule: Chạy mỗi 5 phút
Step: EXEC sp_replmerge

-- Job 2: Cleanup old data (tự tạo)
Job Name: Cleanup_Old_Exam_Data
Schedule: Chạy hàng ngày lúc 2h sáng
Step: DELETE FROM BANGDIEM WHERE NGAYTHI < DATEADD(YEAR, -2, GETDATE())
```

**Kiểm tra Agent:**
```sql
-- Xem lịch sử chạy Job
EXEC msdb.dbo.sp_help_jobhistory @job_name = 'CSDLPT_NHOM11-TN_CSDLPT-Merge-1'

-- Chạy Job thủ công
EXEC msdb.dbo.sp_start_job @job_name = 'Cleanup_Old_Exam_Data'
```

---

## VI. CHECKLIST TRƯỚC KHI BẢO VỆ

### ✅ Kiến thức phải nắm vững:
- [ ] Định nghĩa giao tác phân tán
- [ ] 3 loại phân mảnh: ngang, dọc, hỗn hợp
- [ ] Ưu/khuyết điểm nhân bản dữ liệu
- [ ] 3 loại tính trong suốt
- [ ] 5 phương pháp tối ưu truy vấn phân tán
- [ ] Cách tạo Linked Server
- [ ] Sự khác biệt Merge vs Transactional Replication
- [ ] Cấu hình Article trong Replication
- [ ] 3 qui tắc ràng buộc trong dự án
- [ ] Flow đăng nhập và phân quyền
- [ ] Xử lý báo cáo theo vai trò (admin vs cs1admin/cs2admin)

### ✅ Thực hành phải làm được:
- [ ] Vẽ sơ đồ kiến trúc hệ thống
- [ ] Demo đăng nhập với 3 tài khoản: admin, cs1admin, cs2admin
- [ ] Demo CRUD: Thêm môn học ở CS1 → tự động sync sang CS2
- [ ] Demo báo cáo: Admin xem cả 2 CS, cs1admin chỉ xem CS1
- [ ] Demo xử lý conflict khi 2 site cùng cập nhật
- [ ] Giải thích code Trigger kiểm tra MAGV trùng
- [ ] Giải thích code SP tối ưu (OPENQUERY vs truy vấn thường)

### ✅ Câu hỏi có thể bị hỏi thêm:
1. Nếu 2 GV cùng thêm đề thi với CAUHOI trùng nhau ở 2 site, xử lý thế nào?
2. Tại sao không dùng Transactional Replication cho MONHOC?
3. Nếu CS2 chết 3 ngày, CS1 có thể xem điểm SV CS2 không?
4. Khi nào nên tạo index trên bảng phân tán?
5. So sánh Linked Server vs OPENQUERY vs Distributed Query?

---

## TÀI LIỆU THAM KHẢO

1. **Distributed Database Systems** - M. Tamer Özsu
2. **SQL Server Replication Guide** - Microsoft Docs
3. **Query Optimization in Distributed Databases** - Research Papers
4. **Merge Replication Conflict Resolution** - Microsoft Docs

---

**Ghi chú:** Tài liệu này tổng hợp các câu hỏi thầy đã hỏi các nhóm khác. Cần chuẩn bị kỹ từng câu trả lời và thực hành demo trước khi bảo vệ.
