# DD-03: Kế hoạch và mục tiêu

| Trạng thái | Phiên bản | Cập nhật | Quy tắc liên quan |
|---|---|---|---|
| Đã duyệt mục 6 (dữ liệu); phần còn lại Nháp | 0.2 | 29/12/2026 | R03, R06, R12 |

## 1. Mục đích và phạm vi
Cho biết line nào chạy mã hàng nào, ca nào, mục tiêu bao nhiêu, và mỗi khung phải đạt bao nhiêu.

Không gồm: tự động lập lịch, tính năng lực line, lấy kế hoạch từ ERP.

## 2. Người dùng và điều kiện
Quản lý xưởng đặt; các vai trò khác chỉ xem. Phải có line, ca, khung ghi, mã hàng.

## 3. Luồng chính
1. Mở "Kế hoạch", chọn ngày và ca.
2. Với mỗi line, chọn mã hàng và nhập mục tiêu của ca.
3. Hệ thống chia mục tiêu cho các khung theo [cách chia](../01-business-overview/03-business-rules.md).
4. Quản lý sửa số từng khung nếu cần, rồi lưu. Tổng các khung trở thành mục tiêu của ca.

## 4. Trường hợp khác

| Tình huống | Cách xử lý |
|---|---|
| Kế hoạch giống hôm trước | "Chép từ ngày trước"; chỉ điền vào line chưa có kế hoạch |
| Đổi mã hàng giữa ca | Thêm mã hàng thứ hai cho line, bỏ trống các khung không chạy |
| Đổi mục tiêu khi đã nhập một số khung | Chỉ đổi khung chưa nhập; khung đã nhập bị khóa trên màn hình |
| Xóa kế hoạch | Chỉ khi chưa khung nào có sản lượng |
| Kế hoạch cho ngày đã qua | **[Đề xuất]** Chỉ được thêm khi khung đó chưa có số |

## 5. Màn hình
Bảng, mỗi dòng là line + mã hàng; các cột là mục tiêu ca và từng khung. Ô khung để trống nghĩa là **không chạy**; ô ghi 0 nghĩa là có khung nhưng không tính tỷ lệ. Trên điện thoại, mỗi line là một thẻ.

## 6. Dữ liệu

| Bảng | Cột |
|---|---|
| `production_plans` | `line_id`, `production_date`, `shift_id`, `product_id`, `version` |
| `slot_targets` | `plan_id`, `time_slot_id`, `target_quantity` (từ 0 trở lên) |

- Duy nhất: `ux_production_plans_line_shift` trên (`factory_id`, `line_id`, `production_date`, `shift_id`, `product_id`).
- Duy nhất: `ux_slot_targets_slot` trên (`factory_id`, `plan_id`, `time_slot_id`).
- Mục tiêu ca **không lưu riêng**, luôn bằng tổng các khung, để hai số không lệch nhau.

Cách này dùng được cho cả hai trường hợp: khách đặt mục tiêu theo ca hoặc theo từng khung.

## 7. API

| API | Quyền | Việc |
|---|---|---|
| `GET /api/production-plans?date=&shiftId=` | Mọi vai trò; tổ trưởng chỉ thấy line của mình | Danh sách |
| `POST /api/production-plans` | Quản lý xưởng | Thêm |
| `PUT /api/production-plans/{planId}` | Quản lý xưởng | Sửa mục tiêu, kèm `expectedVersion` |
| `DELETE /api/production-plans/{planId}` | Quản lý xưởng | Xóa kế hoạch chưa có số |
| `POST /api/production-plans/copies` | Quản lý xưởng | `{fromDate, toDate, shiftId}` |

```json
{
  "lineId": "…", "productionDate": "2026-12-29", "shiftId": "…", "productId": "…",
  "slotTargets": [ { "timeSlotId": "…", "targetQuantity": 150 } ]
}
```

## 8. Xử lý ở máy chủ
1. Kiểm quyền; line, ca, mã hàng còn dùng; khung thuộc đúng ca.
2. Khóa dòng kế hoạch bằng `for update`, so `version`.
3. Khung đã có sản lượng thì mục tiêu gửi lên phải bằng mục tiêu hiện tại, nếu khác thì từ chối.
4. Lưu, tăng `version`.

DD-04 đọc kế hoạch bằng `for share` trong transaction lưu số, để mục tiêu không đổi giữa lúc kiểm tra và lúc ghi.

Hàm chia mục tiêu nằm trong Core: `SlotTargetCalculator.Calculate(shiftTarget, workingMinutes)`.

## 9. Mã lỗi

| Mã | HTTP | Hiển thị |
|---|:-:|---|
| `PLAN_ALREADY_EXISTS` | 409 | Line đã có mã hàng này trong ca |
| `PLAN_CHANGED` | 409 | Kế hoạch vừa được người khác sửa. Tải lại để xem. |
| `SLOT_ALREADY_HAS_OUTPUT` | 409 | {khung} đã có sản lượng, không đổi mục tiêu được |
| `SLOT_NOT_IN_SHIFT` | 422 | Khung ghi không thuộc ca này |

## 10. Kiểm thử

| Mã | Tình huống | Kết quả |
|---|---|---|
| DD-03-TC01 | Chia 600 cho 4 khung 120 phút | 150, 150, 150, 150 |
| DD-03-TC02 | Chia 1.000 cho 120, 120, 120, 100 phút | 261, 261, 261, 217 |
| DD-03-TC03 | Chia 3 cho 4 khung bằng nhau | 1, 1, 1, 0 |
| DD-03-TC04 | Chia số bất kỳ | Tổng luôn bằng mục tiêu ca |
| DD-03-TC05 | Đổi mục tiêu khung đã nhập | `SLOT_ALREADY_HAS_OUTPUT` |
| DD-03-TC06 | Hai người sửa cùng `version` | Một người thành công, một người `PLAN_CHANGED` |
| DD-03-TC07 | Chép sang ngày đã có kế hoạch Line 1 | Line 1 giữ nguyên, các line khác được thêm |

## 11. Chưa chốt

| Câu hỏi | Tạm dùng | Chặn code |
|---|---|:-:|
| Khách đặt mục tiêu theo ngày, ca hay khung? | Nhập theo ca, sửa được từng khung | Không |
| Có hay đổi mã hàng giữa ca không? | Có hỗ trợ | Không |
