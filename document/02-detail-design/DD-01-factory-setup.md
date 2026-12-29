# DD-01: Cài đặt xưởng

| Trạng thái | Phiên bản | Cập nhật | Quy tắc liên quan |
|---|---|---|---|
| Đã duyệt mục 6 (dữ liệu); phần còn lại Nháp | 0.2 | 29/12/2026 | R01, R02, R03, R12 |

## 1. Mục đích và phạm vi
Khai báo những thứ phải có trước khi nhập số: line, ca, khung ghi, mã hàng, lý do chậm, loại lỗi.

Không gồm: người dùng (DD-02), mục tiêu (DD-03), tạo xưởng mới. Xưởng và tài khoản quản lý đầu tiên do người cài đặt tạo bằng lệnh trên máy chủ.

## 2. Người dùng và điều kiện
Chỉ quản lý xưởng.

## 3. Luồng chính
1. Mở "Danh mục", chọn tab: Line, Ca và khung ghi, Mã hàng, Lý do chậm, Loại lỗi.
2. Bấm "Thêm", điền thông tin, lưu.
3. Với line: bấm "In mã QR" để dán tại line.

## 4. Trường hợp khác

| Tình huống | Cách xử lý |
|---|---|
| Khung chồng giờ trong cùng ca | Không lưu, chỉ ra hai khung bị chồng |
| Khung đã có kế hoạch hoặc sản lượng, cần đổi giờ | Chỉ được đổi tên. Muốn đổi giờ thì ngừng khung cũ, tạo khung mới |
| Xóa danh mục đã có dữ liệu | Không có nút xóa, chỉ có "Ngừng dùng" |
| Lộ mã QR của line | "Tạo mã QR mới"; mã cũ mất hiệu lực ngay |
| Nhập nhiều mã hàng | **[Đề xuất]** Bản đầu nhập tay; nhập từ Excel làm sau |

## 5. Màn hình
- Mỗi tab là một bảng: tên, trạng thái, nút Sửa. Mặc định ẩn mục đã ngừng dùng.
- Ca và khung ghi: hiện khung theo thứ tự giờ, có ghi "hôm sau" cho khung sau nửa đêm, và tổng số phút làm việc.
- Danh sách trống: "Chưa có line nào. Thêm line đầu tiên."

## 6. Dữ liệu

| Bảng | Cột |
|---|---|
| `factories` (không có `factory_id`) | `name`, `time_zone` (ví dụ `Asia/Ho_Chi_Minh`), `slow_threshold_percent` (1-100, mặc định 85) |
| `lines` | `name`, `qr_token`, `sort_order`, `is_active` |
| `shifts` | `name`, `sort_order`, `is_active` |
| `time_slots` | `shift_id`, `name`, `start_time`, `end_time`, `day_offset` (0 hoặc 1), `break_minutes`, `is_active` |
| `products` | `code`, `name`, `is_active` |
| `slow_reasons`, `defect_types` | `name`, `sort_order`, `is_active` |

- `day_offset`: 0 nếu khung **bắt đầu** cùng ngày sản xuất, 1 nếu bắt đầu vào ngày hôm sau.
- `end_time` nhỏ hơn hoặc bằng `start_time` nghĩa là khung kết thúc vào ngày kế tiếp ngày nó bắt đầu.
- Duy nhất: tên line trong xưởng, mã hàng trong xưởng, `qr_token` trên toàn hệ thống.
- Tên khung chỉ duy nhất trong các khung **đang dùng** của ca, để đổi giờ Q1 bằng cách ngừng Q1 cũ và tạo Q1 mới.
- `shifttally_app` không có quyền `DELETE` trên các bảng danh mục, nên R12 được database bảo đảm.
- `qr_token` là chuỗi ngẫu nhiên ít nhất 128 bit, không phải `id`.
- `factories` cũng bật RLS, so sánh theo `id`.

Ví dụ ca đêm:

| Khung | `start_time` | `end_time` | `day_offset` | Thời gian thật cho ngày 29/12 |
|---|---|---|:-:|---|
| Đ1 | 22:00 | 00:00 | 0 | 29/12 22:00 → 30/12 00:00 |
| Đ2 | 00:00 | 02:00 | 1 | 30/12 00:00 → 30/12 02:00 |

## 7. API
Mỗi danh mục có cùng dạng: `lines`, `shifts`, `products`, `slow-reasons`, `defect-types`.

| API | Việc |
|---|---|
| `GET /api/lines?includeInactive=false` | Danh sách. Mọi vai trò đọc được |
| `POST /api/lines` | Thêm |
| `PUT /api/lines/{lineId}` | Sửa, ngừng dùng hoặc dùng lại |
| `POST /api/lines/{lineId}/qr-token` | Tạo mã QR mới |
| `PUT /api/shifts/{shiftId}/time-slots` | Lưu cả danh sách khung của ca trong một lần |

Danh sách line chỉ trả `qrToken` cho quản lý xưởng.

## 8. Xử lý ở máy chủ
1. Kiểm quyền, định dạng.
2. Khung ghi: đổi từng khung thành số phút tính từ 00:00 của ngày sản xuất, sắp theo giờ bắt đầu, rồi so khung sau với khung trước. Hai khung nối nhau (10:00 và 10:00) là hợp lệ.
3. `break_minutes` phải nhỏ hơn độ dài khung.
4. Khi lưu khung của một ca, khóa dòng `shifts` bằng `for update`, để hai người sửa cùng lúc không tạo ra khung chồng nhau.

## 9. Mã lỗi

| Mã | HTTP | Hiển thị |
|---|:-:|---|
| `NAME_ALREADY_USED` | 409 | Tên này đã có |
| `TIME_SLOTS_OVERLAP` | 422 | {khung 1} và {khung 2} bị chồng giờ |
| `INVALID_BREAK_MINUTES` | 422 | Thời gian nghỉ phải ngắn hơn khung |
| `TIME_SLOT_IN_USE` | 409 | Khung đã có dữ liệu, không đổi giờ được |

## 10. Kiểm thử

| Mã | Tình huống | Kết quả |
|---|---|---|
| DD-01-TC01 | Lưu 4 khung nối nhau | Lưu được |
| DD-01-TC02 | Lưu 08:00-10:00 và 09:30-11:00 | `TIME_SLOTS_OVERLAP` |
| DD-01-TC03 | Ca đêm: khung 00:00-02:00 của ngày 29/12 | Bắt đầu 30/12 00:00, ngày sản xuất 29/12 |
| DD-01-TC04 | Đổi giờ khung đã có sản lượng | `TIME_SLOT_IN_USE` |
| DD-01-TC05 | Nghỉ 120 phút trong khung 120 phút | `INVALID_BREAK_MINUTES` |
| DD-01-TC06 | Tổ trưởng gọi API thêm line | 403 |
| DD-01-TC07 | Tạo mã QR mới rồi quét mã cũ | Mã cũ không dùng được |
| DD-01-TC08 | Hai xưởng cùng có "Line 1" | Lưu được |

## 11. Chưa chốt

| Câu hỏi | Tạm dùng | Chặn code |
|---|---|:-:|
| Khách ghi theo Q hay giờ, giờ cụ thể từng khung? | Cài được cả hai | Không |
| Các line có dùng khung ghi khác nhau không? | Cả xưởng dùng chung theo ca | Không |
