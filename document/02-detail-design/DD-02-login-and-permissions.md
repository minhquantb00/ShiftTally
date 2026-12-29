# DD-02: Đăng nhập và phân quyền

| Trạng thái | Phiên bản | Cập nhật | Quy tắc liên quan |
|---|---|---|---|
| Đã duyệt; đã code trừ các API quản lý người dùng (bước 7) | 0.2 | 29/12/2026 | R12 |

## 1. Mục đích và phạm vi
Xác định ai đang dùng, thuộc xưởng nào, được làm gì; quản lý danh sách người dùng.

Không gồm: đăng nhập bằng Google hoặc Zalo, tự đăng ký tài khoản, quên mật khẩu qua email.

## 2. Người dùng và điều kiện

| Vai trò | Cách đăng nhập | Thời hạn phiên |
|---|---|---|
| Tổ trưởng, QC | QR của line + chọn tên + PIN 6 số | 12 giờ |
| Quản đốc, quản lý xưởng | Tên đăng nhập + mật khẩu | 12 giờ |

Bảng quyền đầy đủ: [01-overview.md mục 4](../01-business-overview/01-overview.md#quyền).

## 3. Luồng chính

**Tại line**
1. Quét QR, trình duyệt mở `/l/{qrToken}`.
2. Hiện tên line và danh sách: tổ trưởng được giao line đó, cùng mọi QC của xưởng.
3. Chọn tên, nhập PIN.
4. Đúng thì vào màn hình nhập của line (tổ trưởng) hoặc ghi lỗi (QC).

**Quản đốc, quản lý:** mở `/login`, nhập tên đăng nhập và mật khẩu.

**Thêm người dùng:** quản lý nhập tên, vai trò, line phụ trách, rồi đặt PIN hoặc mật khẩu ban đầu.

## 4. Trường hợp khác

| Tình huống | Cách xử lý |
|---|---|
| Sai PIN hoặc mật khẩu 5 lần liền | Khóa tài khoản đó 5 phút |
| Quên PIN | Quản lý đặt PIN mới; phiên cũ hết hiệu lực |
| Đổi tổ trưởng giữa ca | Bấm "Đổi người", chọn tên và nhập PIN |
| Còn lượt chưa gửi khi đổi người | Giữ nguyên, xem DD-06 mục 4 |
| QR cũ hoặc line ngừng dùng | "Mã QR không còn dùng. Báo quản lý xưởng." |
| Ngừng dùng quản lý cuối cùng | Không cho phép |

## 5. Màn hình
- **Chọn tên:** nút to, một cột trên điện thoại.
- **PIN:** bàn phím số trên màn hình, chỉ hiện chấm tròn, tự gửi khi đủ 6 số.
- Sai thì xóa ô PIN và báo "PIN chưa đúng".

## 6. Dữ liệu

| Bảng | Cột |
|---|---|
| `users` | `name`, `role`, `login_name` (null với tổ trưởng và QC), `secret_hash`, `failed_attempts`, `locked_until`, `session_version`, `is_active` |
| `user_lines` | `user_id`, `line_id` |

- `login_name` lưu chữ thường, duy nhất trên toàn hệ thống.
- `secret_hash` tạo bằng `PasswordHasher` của ASP.NET Core. PIN chỉ có 1 triệu khả năng, nên giới hạn số lần thử là lớp bảo vệ chính.
- Tăng `session_version` khi đổi PIN, đổi mật khẩu, đổi vai trò hoặc ngừng dùng. Mỗi yêu cầu so giá trị này với phiên, và kiểm tra lại: người dùng còn dùng, line còn dùng, tổ trưởng còn được giao line đó.

## 7. API

| API | Quyền | Việc |
|---|---|---|
| `GET /api/line-login/{qrToken}` | Không cần đăng nhập | Tên line, danh sách `{userId, name}` |
| `POST /api/line-login/{qrToken}` | Không cần đăng nhập | `{userId, pin}` → tạo phiên |
| `POST /api/login` | Không cần đăng nhập | `{loginName, password}` → tạo phiên |
| `POST /api/logout` | Đã đăng nhập | Xóa phiên |
| `GET /api/session` | Đã đăng nhập | Tên, vai trò, line |
| `GET`, `POST /api/users`, `PUT /api/users/{userId}` | Quản lý xưởng | Quản lý người dùng |
| `PUT /api/users/{userId}/secret` | Quản lý xưởng | Đặt lại PIN hoặc mật khẩu |

Ba API không cần đăng nhập có giới hạn số yêu cầu theo địa chỉ IP. Ngưỡng là 200 yêu cầu mỗi phút, vì cả xưởng thường ra Internet bằng **một** IP.

## 8. Xử lý ở máy chủ
1. Tra QR hoặc tên đăng nhập bằng hai hàm ở [00-common-design.md mục 2](00-common-design.md), rồi đặt mã xưởng.
2. Với QR: `userId` phải nằm trong danh sách của line đó.
3. Đang bị khóa thì từ chối, không kiểm tra PIN.
4. Sai: tăng `failed_attempts` bằng một câu `UPDATE`, để nhiều lần thử đồng thời vẫn đếm đủ. Việc tăng này phải được commit dù đăng nhập thất bại.
5. Đúng: đưa `failed_attempts` về 0, tạo phiên mới.
6. Mỗi lần đăng nhập dùng một `DbContext` riêng, để người đang có phiên ở xưởng A vẫn quét được QR của xưởng B.
7. Tên đăng nhập không tồn tại vẫn chạy một phép băm giả và trả cùng một lỗi, để không lộ tên nào có thật. Giới hạn đã biết: tên có thật sẽ báo khóa sau 5 lần sai, tên không có thật thì không.

## 9. Mã lỗi

| Mã | HTTP | Hiển thị |
|---|:-:|---|
| `QR_NOT_VALID` | 404 | Mã QR không còn dùng. Báo quản lý xưởng. |
| `WRONG_CREDENTIALS` | 401 | PIN chưa đúng / Tên đăng nhập hoặc mật khẩu chưa đúng |
| `ACCOUNT_LOCKED` | 423 | Nhập sai nhiều lần. Thử lại sau {n} phút. |
| `TOO_MANY_REQUESTS` | 429 | Có quá nhiều lượt đăng nhập. Đợi một phút rồi thử lại. |
| `LOGIN_NAME_ALREADY_USED` | 409 | Tên đăng nhập đã có |
| `LAST_MANAGER` | 409 | Xưởng phải còn ít nhất một quản lý |

## 10. Kiểm thử

| Mã | Tình huống | Kết quả |
|---|---|---|
| DD-02-TC01 | QR đúng, PIN đúng | Vào đúng line |
| DD-02-TC02 | Sai 5 lần rồi nhập đúng ngay | `ACCOUNT_LOCKED` |
| DD-02-TC03 | 10 yêu cầu sai cùng lúc | Tài khoản bị khóa, không đếm thiếu |
| DD-02-TC04 | Gửi `userId` của line khác hoặc xưởng khác | `WRONG_CREDENTIALS` |
| DD-02-TC05 | Ngừng dùng một người đang đăng nhập | Yêu cầu tiếp theo trả 401 |
| DD-02-TC06 | Mỗi vai trò gọi từng API | Đúng bảng quyền |
| DD-02-TC07 | Tổ trưởng Line 1 nhập cho Line 2 | 403 |
| DD-02-TC08 | Xem log sau khi đăng nhập | Không có PIN, mật khẩu, cookie |

## 11. Chưa chốt

| Câu hỏi | Tạm dùng | Chặn code |
|---|---|:-:|
| Một tổ trưởng có phụ trách nhiều line không? | Có hỗ trợ, qua `user_lines` | Không |
| PIN 4 hay 6 số? | Đã chốt 6 số | Không |
| Quản đốc phụ trách mọi line hay một nhóm line? | Mọi line trong xưởng | Không |
