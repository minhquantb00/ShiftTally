# Nguyên tắc code

Mức độ: **PHẢI** là bắt buộc. **NÊN** thì được làm khác nếu ghi lý do trong commit.

## 1. Chia lớp

| Lớp | Được chứa | Không được chứa |
|---|---|---|
| `Core` | Entity, quy tắc, phép tính | EF Core, SQL, HTTP, đọc file |
| `Data` | `DbContext`, cấu hình bảng, migration, truy vấn phức tạp | Quy tắc nghiệp vụ, HTTP |
| `Web` | API, đăng nhập, kiểm quyền, màn hình | Quy tắc nghiệp vụ |

- PHẢI: Core không phụ thuộc Data và Web. `ProjectStructureTests` kiểm tra việc này.
- PHẢI: không trả entity trực tiếp ra API; dùng request và response riêng.
- PHẢI: không tạo repository chung bọc ngoài `DbContext`.
- PHẢI: không thêm thư viện, microservices, MediatR, CQRS hay message queue khi chưa hỏi chủ dự án.
- NÊN: chỉ tạo interface khi có từ hai cách cài đặt, hoặc cần thay thế khi kiểm thử.

## 2. Quy tắc nghiệp vụ

- PHẢI: mỗi quy tắc nằm ở **một chỗ** trong Core. JavaScript có thể kiểm tra trước cho nhanh, nhưng máy chủ luôn kiểm tra lại.
- PHẢI: so sánh tỷ lệ bằng số nguyên, không dùng `double`.

```csharp
// R07: dưới ngưỡng thì cần lý do; bằng ngưỡng thì không.
public static bool RequiresSlowReason(int quantity, int? target, int thresholdPercent) =>
    target is > 0 && (long)quantity * 100 < (long)target * thresholdPercent;
```

## 3. C#

- PHẢI: bật `Nullable`; không dùng `!` để tắt cảnh báo khi chưa chắc giá trị khác null.
- PHẢI: không để thêm cảnh báo build.
- PHẢI: thao tác database dùng `async` và truyền `CancellationToken`. Không dùng `.Result` hay `.Wait()`.
- PHẢI: lấy giờ qua `TimeProvider`, không gọi `DateTime.Now` hay `DateTime.UtcNow`.
- PHẢI: thời điểm dùng `DateTimeOffset` ở UTC; ngày sản xuất dùng `DateOnly`; giờ của khung dùng `TimeOnly`.
- PHẢI: không bắt lỗi rồi bỏ qua. Bắt lỗi thì phải xử lý hoặc ném lại bằng `throw;`.
- NÊN: lỗi nghiệp vụ dự đoán được trả về kết quả có mã lỗi; exception dành cho lỗi bất ngờ.
- NÊN: một hàm làm một việc. Phải kéo màn hình mới đọc hết thì xem lại để tách.

## 4. Database và EF Core

- PHẢI: mọi thay đổi bảng đi qua migration. Đọc lại SQL của migration trước khi chạy.
- PHẢI: không sửa migration đã chạy ở máy chủ thật; tạo migration mới.
- PHẢI: cấu hình bằng `IEntityTypeConfiguration<T>` trong Data, không gắn attribute vào class của Core.
- PHẢI: bảng thuộc về xưởng có đủ `factory_id`, global query filter và Row-Level Security.
- PHẢI: khóa ngoại giữa hai bảng của xưởng gồm cả `factory_id`, vì PostgreSQL không áp dụng RLS khi kiểm tra khóa ngoại.
- PHẢI: không dùng `IgnoreQueryFilters()` trong Web.
- PHẢI: điều kiện "không được trùng" dùng khóa duy nhất của database, không chỉ kiểm tra bằng code.
- PHẢI: SQL viết tay dùng tham số, không nối chuỗi.
- NÊN: truy vấn chỉ đọc dùng `AsNoTracking()` và `Select` đúng cột cần.
- NÊN: không truy vấn trong vòng lặp.

## 5. Bảo mật

- PHẢI: mã xưởng và người dùng lấy từ phiên đăng nhập, không lấy từ dữ liệu trình duyệt gửi lên.
- PHẢI: mọi API kiểm tra quyền; API không cần đăng nhập phải ghi rõ `AllowAnonymous` và lý do.
- PHẢI: mật khẩu và PIN được băm; không ghi mật khẩu, PIN, cookie, chuỗi kết nối ra log.
- PHẢI: chuỗi kết nối nằm trong `dotnet user-secrets` (phát triển) hoặc biến môi trường (chạy thật).
- PHẢI: đưa chữ người dùng nhập lên trang bằng `textContent`, không dùng `innerHTML`.
- PHẢI: lỗi trả ra ngoài không chứa stack trace hay câu SQL.

## 6. JavaScript

- PHẢI: dùng `const` và `let`, ES module, `===`.
- PHẢI: lưu IndexedDB xong mới gửi lên máy chủ và mới báo "Đã lưu trên máy".
- PHẢI: khóa nút Lưu trong lúc đang lưu.
- PHẢI: mọi `fetch` xử lý đủ ba trường hợp: thành công, máy chủ từ chối, mất mạng.
- NÊN: không thêm framework cho màn hình nhập.

## 7. Kiểm thử

- PHẢI: mỗi quy tắc R có kiểm thử, gồm giá trị ngay dưới, bằng và ngay trên ranh giới.
- PHẢI: mỗi mã lỗi trong Detail Design có ít nhất một kiểm thử.
- PHẢI: kiểm thử database chạy trên PostgreSQL thật, bằng tài khoản **không phải** superuser. Superuser bỏ qua RLS nên kết quả sẽ sai.
- PHẢI: kiểm thử tự tạo dữ liệu, không phụ thuộc thứ tự chạy.
- PHẢI: không bỏ qua kiểm thử hỏng, không sửa kiểm thử cho khớp code sai.

## 8. Chú thích và log

- Chú thích giải thích **vì sao**, không kể lại code làm gì. Ghi mã R hoặc DD khi có.
- Log bằng tham số: `logger.LogInformation("Saved entry {EntryId}", id)`, không ghép chuỗi.
- `Error` khi cần người xử lý, `Warning` khi bất thường nhưng vẫn chạy, `Information` cho sự kiện nghiệp vụ.

## 9. Trước khi commit

- [ ] `dotnet build` không có cảnh báo mới
- [ ] `dotnet test` đạt hết
- [ ] Khớp Detail Design, hoặc đã sửa Detail Design
- [ ] Không có mật khẩu hay dữ liệu thật của khách hàng
- [ ] Đã đọc lại toàn bộ phần thay đổi
