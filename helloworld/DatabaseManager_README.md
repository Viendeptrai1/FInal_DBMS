# DatabaseManager - Quản lý ADO.NET

## Tổng quan
`DatabaseManager` là một class tiện ích để quản lý kết nối và thao tác với database SQL Server sử dụng ADO.NET. Class này cung cấp các phương thức đơn giản và an toàn để thực hiện các thao tác CRUD, gọi stored procedures, và quản lý transaction.

## Tính năng chính

### 🔗 Quản lý kết nối
- Tự động quản lý kết nối database
- Hỗ trợ kết nối bất đồng bộ (async/await)
- Kiểm tra trạng thái kết nối
- Tự động đóng kết nối khi dispose

### 🔄 Transaction Management
- Hỗ trợ transaction với isolation level
- Commit và rollback transaction
- Kiểm tra trạng thái transaction

### 📊 Thao tác dữ liệu
- **ExecuteNonQuery**: Thực thi SQL không trả về dữ liệu
- **ExecuteScalar**: Thực thi SQL trả về giá trị đơn
- **ExecuteDataTable**: Thực thi SQL trả về DataTable
- **ExecuteReader**: Thực thi SQL trả về DataReader

### 🛠️ Stored Procedures
- **ExecuteStoredProcedure**: Gọi stored procedure không trả về dữ liệu
- **ExecuteStoredProcedureDataTable**: Gọi stored procedure trả về DataTable
- **ExecuteStoredProcedureScalar**: Gọi stored procedure trả về giá trị đơn

### 🛡️ Xử lý lỗi
- Exception tùy chỉnh `DatabaseException`
- Xử lý lỗi SQL Server
- Logging lỗi chi tiết

## Cách sử dụng

### 1. Khởi tạo DatabaseManager

```csharp
// Sử dụng connection string từ App.config
var dbManager = new DatabaseManager();

// Hoặc sử dụng connection string tùy chỉnh
var dbManager = new DatabaseManager("your_connection_string");
```

### 2. Thao tác cơ bản

```csharp
// Thêm dữ liệu
string sql = "INSERT INTO nha_cung_cap (ma_ncc, ten_ncc) VALUES (@ma_ncc, @ten_ncc)";
var parameters = new SqlParameter[]
{
    DatabaseManager.CreateParameter("@ma_ncc", "NCC001"),
    DatabaseManager.CreateParameter("@ten_ncc", "Công ty ABC")
};
int rowsAffected = dbManager.ExecuteNonQuery(sql, parameters);

// Lấy dữ liệu
DataTable data = dbManager.ExecuteDataTable("SELECT * FROM nha_cung_cap");

// Cập nhật dữ liệu
string updateSql = "UPDATE nha_cung_cap SET ten_ncc = @ten_ncc WHERE id = @id";
var updateParams = new SqlParameter[]
{
    DatabaseManager.CreateParameter("@id", 1),
    DatabaseManager.CreateParameter("@ten_ncc", "Công ty ABC Updated")
};
dbManager.ExecuteNonQuery(updateSql, updateParams);
```

### 3. Sử dụng Stored Procedures

```csharp
// Gọi stored procedure
var parameters = new SqlParameter[]
{
    DatabaseManager.CreateParameter("@ten_dang_nhap", "admin"),
    DatabaseManager.CreateParameter("@mat_khau", "123456")
};
DataTable result = dbManager.ExecuteStoredProcedureDataTable("SP_KiemTraDangNhap", parameters);
```

### 4. Sử dụng Transaction

```csharp
try
{
    dbManager.BeginTransaction();
    
    // Thực hiện các thao tác database
    dbManager.ExecuteNonQuery(sql1, params1);
    dbManager.ExecuteNonQuery(sql2, params2);
    
    // Commit nếu thành công
    dbManager.CommitTransaction();
}
catch (DatabaseException ex)
{
    // Rollback nếu có lỗi
    dbManager.RollbackTransaction();
    MessageBox.Show($"Lỗi: {ex.Message}");
}
```

### 5. Sử dụng bất đồng bộ

```csharp
// Mở kết nối bất đồng bộ
await dbManager.OpenConnectionAsync();

// Thực thi SQL bất đồng bộ
int rowsAffected = await dbManager.ExecuteNonQueryAsync(sql, parameters);

// Lấy dữ liệu bất đồng bộ
DataTable data = await dbManager.ExecuteDataTableAsync(sql);
```

## Ví dụ thực tế

### Thêm nhà cung cấp mới
```csharp
public bool ThemNhaCungCap(string maNcc, string tenNcc, string diaChi = null)
{
    try
    {
        string sql = @"
            INSERT INTO nha_cung_cap (ma_ncc, ten_ncc, dia_chi) 
            VALUES (@ma_ncc, @ten_ncc, @dia_chi)";

        var parameters = new SqlParameter[]
        {
            DatabaseManager.CreateParameter("@ma_ncc", maNcc, SqlDbType.NVarChar, 20),
            DatabaseManager.CreateParameter("@ten_ncc", tenNcc, SqlDbType.NVarChar, 255),
            DatabaseManager.CreateParameter("@dia_chi", diaChi, SqlDbType.NVarChar, 500)
        };

        int rowsAffected = _dbManager.ExecuteNonQuery(sql, parameters);
        return rowsAffected > 0;
    }
    catch (DatabaseException ex)
    {
        MessageBox.Show($"Lỗi: {ex.Message}");
        return false;
    }
}
```

### Lấy báo cáo tồn kho
```csharp
public DataTable LayBaoCaoTonKho()
{
    try
    {
        return _dbManager.ExecuteDataTable("SELECT * FROM V_BaoCaoTonKhoChiTiet ORDER BY ten_sp");
    }
    catch (DatabaseException ex)
    {
        MessageBox.Show($"Lỗi: {ex.Message}");
        return new DataTable();
    }
}
```

## Lưu ý quan trọng

### 🔒 Bảo mật
- Luôn sử dụng SqlParameter để tránh SQL Injection
- Không hardcode connection string trong code
- Sử dụng connection string từ App.config

### 🚀 Hiệu suất
- Sử dụng `using` statement để tự động dispose
- Đóng kết nối khi không sử dụng
- Sử dụng transaction cho các thao tác phức tạp

### 🛠️ Xử lý lỗi
- Luôn bắt exception `DatabaseException`
- Log lỗi chi tiết để debug
- Rollback transaction khi có lỗi

## Cấu trúc file

- `DatabaseManager.cs`: Class chính quản lý database
- `DatabaseManagerExample.cs`: Ví dụ sử dụng chi tiết
- `DatabaseManager_README.md`: Tài liệu hướng dẫn này

## Yêu cầu hệ thống

- .NET Framework 4.7.2 trở lên
- SQL Server 2012 trở lên
- System.Data.SqlClient namespace
- System.Configuration namespace

## Kết luận

`DatabaseManager` cung cấp một cách đơn giản và an toàn để làm việc với database SQL Server trong ứng dụng WinForms. Với các tính năng đầy đủ và dễ sử dụng, class này sẽ giúp bạn phát triển ứng dụng quản lý nhập hàng một cách hiệu quả.
