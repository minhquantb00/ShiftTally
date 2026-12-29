# ShiftTally

Phần mềm ghi sản lượng và hàng lỗi ngay tại line sản xuất.

| Thư mục | Nội dung |
|---|---|
| `src/ShiftTally.Core` | Quy tắc nghiệp vụ, không phụ thuộc database hay web |
| `src/ShiftTally.Data` | Đọc và ghi PostgreSQL |
| `src/ShiftTally.Web` | Máy chủ và màn hình |
| `test/ShiftTally.Tests` | Kiểm thử tự động |
| `deployment` | Cài máy chủ, sao lưu |

Cần có: .NET SDK 10, PostgreSQL 18.

```
dotnet test
dotnet run --project src/ShiftTally.Web
```

Mở http://localhost:5080

Không lưu mật khẩu trong mã nguồn hoặc đưa lên Git.
