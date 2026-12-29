# Thiết kế dùng chung

| Trạng thái | Phiên bản | Cập nhật | Quy tắc liên quan |
|---|---|---|---|
| Đã duyệt mục 1, 2, 5; mục 3 và 4 còn Nháp | 0.3 | 29/12/2026 | R03, R12 |

## 1. Cột chung

Mọi bảng thuộc về xưởng có:

| Cột | Kiểu | Ghi chú |
|---|---|---|
| `id` | `uuid` | Khóa chính. Bảng nhập từ thiết bị thì `id` do thiết bị tạo, còn lại do máy chủ tạo |
| `factory_id` | `uuid` | Không null |

Các DD không nhắc lại hai cột này. Bảng được bảng khác tham chiếu thì có thêm khóa duy nhất `(factory_id, id)`, để khóa ngoại dùng cả hai cột.

## 2. Tách dữ liệu từng xưởng

**Hai tài khoản database:**

| Tài khoản | Dùng cho | Quyền |
|---|---|---|
| `shifttally_owner` | Chạy migration | Chủ bảng |
| `shifttally_app` | Ứng dụng web | Chỉ `SELECT`, `INSERT`, `UPDATE` và `DELETE` ở bảng cần; không superuser, không `BYPASSRLS` |

**Chính sách cho mỗi bảng** (ví dụ `lines`):

```sql
alter table lines enable row level security;
create policy rls_lines_factory on lines
  using      (factory_id = nullif(current_setting('app.factory_id', true), '')::uuid)
  with check (factory_id = nullif(current_setting('app.factory_id', true), '')::uuid);
```

**Mỗi yêu cầu:** mở transaction → đặt mã xưởng → làm việc → commit.

```sql
select set_config('app.factory_id', @factoryId, true);  -- true: chỉ có hiệu lực trong transaction này
```

- Không có mã xưởng thì mọi truy vấn trả về rỗng.
- EF Core có thêm global query filter theo `FactoryContext.FactoryId`. Mã này chỉ đặt được một lần cho mỗi yêu cầu.
- `FactoryTransactionInterceptor` tự gọi `set_config` khi transaction bắt đầu, nên code chức năng không phải tự gọi.
- **Đọc dữ liệu cũng phải nằm trong transaction.** Đọc ngoài transaction thì trả về rỗng. `SaveChanges` luôn tự mở transaction (`AutoTransactionBehavior.Always`).
- Khóa ngoại dùng `(factory_id, line_id)`, vì PostgreSQL không áp dụng RLS khi kiểm tra khóa ngoại.

**Trước khi đăng nhập** chưa biết xưởng, nên RLS sẽ chặn hết. Chỉ hai hàm `security definer` do `shifttally_owner` sở hữu được phép tra cứu: `resolve_line_by_qr` và `resolve_user_by_login`. Mỗi hàm chỉ trả về các mã định danh, đặt cố định `search_path`, thu quyền của `public` và chỉ cấp cho `shifttally_app`.

Đoạn SQL chính sách, hàm tra cứu theo QR và khóa ngoại kép ở trên đã chạy thử trên PostgreSQL 16; các kiểm thử ở mục 6 kiểm tra lại trên bản PostgreSQL đang cài. `resolve_line_by_qr` và `resolve_user_by_login` có trong migration `AddUsers`.

## 3. Thời gian

- Máy chủ là nguồn giờ chính. Thời điểm lưu UTC, hiển thị theo `factories.time_zone`.
- Giờ thật của một khung = ngày sản xuất + `day_offset` ngày + giờ của khung, tính theo múi giờ của xưởng.
- API nhận và trả thời điểm dạng ISO 8601, ngày dạng `yyyy-MM-dd`.

## 4. Lỗi trả về

Dạng Problem Details, có thêm `code`:

```json
{
  "status": 422,
  "title": "Cần chọn lý do chậm",
  "code": "SLOW_REASON_REQUIRED",
  "traceId": "00-abc..."
}
```

| HTTP | Khi nào |
|---|---|
| 400 | Dữ liệu sai định dạng (`INVALID_REQUEST`) |
| 401 | Chưa đăng nhập hoặc hết phiên (`NOT_AUTHENTICATED`) |
| 403 | Vai trò hoặc line không được phép (`NOT_ALLOWED`) |
| 404 | Không có, **hoặc thuộc xưởng khác** (`NOT_FOUND`) |
| 409 | Xung đột với dữ liệu hiện có |
| 422 | Đúng định dạng nhưng vi phạm quy tắc |
| 500 | Lỗi bất ngờ (`UNEXPECTED_ERROR`); chỉ trả `traceId`, chi tiết nằm trong log |

Các DD chỉ liệt kê mã lỗi riêng. Màn hình xử lý theo `code`, không theo câu chữ.

## 5. Phiên đăng nhập

- Cookie `HttpOnly`, `Secure`, `SameSite=Lax`. Yêu cầu làm thay đổi dữ liệu phải qua kiểm tra chống CSRF (`CrossSiteRequestGuard`, dựa vào `Sec-Fetch-Site` và `Origin`).
- API mới mặc định bắt buộc đăng nhập. Khai báo quyền bằng `RequirePermission(...)`; API của tổ trưởng phải kiểm tra thêm `RolePermissions.CanUseLine`.
- Phiên chứa: người dùng, xưởng, vai trò, line đang mở (nếu đăng nhập bằng QR).
- Ngừng dùng một người thì phiên của người đó hết hiệu lực ở yêu cầu tiếp theo.

## 6. Kiểm thử chung

| Mã | Tình huống | Kết quả |
|---|---|---|
| CM-TC01 | Xưởng A đọc bản ghi của xưởng B theo `id` | 404 |
| CM-TC02 | Bỏ query filter, truy vấn khi đang là xưởng A | Chỉ thấy dữ liệu A, nhờ RLS |
| CM-TC03 | Không đặt mã xưởng | 0 dòng |
| CM-TC04 | Hai yêu cầu của A rồi B dùng lại cùng kết nối | B không thấy dữ liệu A |
| CM-TC05 | Ghi dòng của A trỏ tới line của B | Database từ chối |
| CM-TC06 | Mọi bảng có `factory_id` đều bật RLS và có chính sách | Đạt; kiểm thử đọc danh mục bảng của PostgreSQL |
| CM-TC07 | Ứng dụng khởi động bằng superuser hoặc tài khoản có `BYPASSRLS` | Từ chối khởi động |
