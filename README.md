# ShiftTally

Phần mềm ghi sản lượng và hàng lỗi ngay tại line sản xuất.

| Thư mục | Nội dung |
|---|---|
| `src/ShiftTally.Core` | Quy tắc nghiệp vụ, không phụ thuộc database hay web |
| `src/ShiftTally.Data` | Đọc và ghi PostgreSQL bằng EF Core |
| `src/ShiftTally.Web` | Máy chủ và màn hình |
| `test/ShiftTally.Tests` | Kiểm thử tự động |
| `document` | Nghiệp vụ, Detail Design, quy tắc code |
| `deployment` | Cài máy chủ, sao lưu |

## Chạy lần đầu trên máy phát triển

Cần có .NET SDK 10 và PostgreSQL 18.

```
dotnet run --project src/ShiftTally.Web -- setup-dev
dotnet test
dotnet run --project src/ShiftTally.Web
```

Lệnh đầu hỏi mật khẩu của tài khoản `postgres`, rồi tạo tài khoản, bảng và một xưởng mẫu. Sau đó mở http://localhost:5080

Không lưu mật khẩu trong mã nguồn hoặc đưa lên Git.
