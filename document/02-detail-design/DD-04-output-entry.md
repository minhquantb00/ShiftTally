# DD-04: Nhập sản lượng và lý do chậm

| Trạng thái | Phiên bản | Cập nhật | Quy tắc liên quan |
|---|---|---|---|
| Nháp | 0.2 | 29/12/2026 | R03-R08, R10, R11 |

## 1. Mục đích và phạm vi
Tổ trưởng ghi một con số, là số **hàng đạt**, cho mỗi khung trong 15 giây. Đây là chức năng quan trọng nhất.

Không gồm: sửa số đã lưu (DD-05), hàng chờ khi mất mạng (DD-06), hàng lỗi (DD-07).

## 2. Người dùng và điều kiện
Tổ trưởng của line, quản đốc, quản lý xưởng. Đã đăng nhập.

## 3. Luồng chính
1. Màn hình tự chọn khung cần nhập: khung **đã kết thúc sớm nhất mà chưa có số**; nếu không có thì khung đang chạy.
2. Hiện line, mã hàng, tên khung, giờ, mục tiêu.
3. Nhập số bằng bàn phím to. Tỷ lệ hiện ngay bên dưới.
4. Dưới ngưỡng thì hiện danh sách lý do; phải chọn một.
5. Bấm "Lưu". Số được lưu trên máy trước, rồi gửi lên máy chủ (DD-06).
6. Báo "Đã lưu Q2: 118" và chuyển sang khung tiếp theo.

## 4. Trường hợp khác

| Tình huống | Cách xử lý |
|---|---|
| Line chạy nhiều mã hàng trong khung | Chọn mã hàng bằng nút trước khi nhập |
| Chưa có kế hoạch | Chọn mã hàng từ danh sách; ghi "Chưa có mục tiêu"; không đòi lý do |
| Khung chưa bắt đầu | Không nhập được |
| Khung đang chạy | Nhập được, có dòng nhắc "Khung này đến 10:00 mới hết" |
| Nhập 0 | Hỏi lại "Khung này không làm được sản phẩm nào?" rồi mới lưu |
| Số lớn bất thường (trên 200% mục tiêu) | Hỏi lại, vẫn cho lưu **[Đề xuất]** |
| Khung đã có số của người khác | Hiện số đã có, dẫn sang chức năng sửa số |
| Bấm Lưu hai lần | Nút bị khóa sau lần đầu; cùng một mã nên không tạo hai dòng |

## 5. Màn hình

```
┌────────────────────────────────┐
│ Line 1 · Mã hàng A12    Nam ▾ │
│ Q2   10:00-12:00               │
│ Mục tiêu 150                   │
│ Số hàng đạt                    │
│         ┌─────────┐            │
│         │   118   │            │
│         └─────────┘            │
│     78,7% · Dưới mục tiêu      │
│ Lý do: [Chờ vật tư] [Hỏng máy] │
│        [Thiếu người] [Khác]    │
│ [          LƯU          ]      │
│ Q1 152 ✓  Q2 …  Q3 –  Q4 –     │
│ Đã gửi hết                     │
└────────────────────────────────┘
```

- Nhãn ô nhập là "Số hàng đạt", kèm dòng nhỏ "Không tính hàng lỗi".
- Nút Lưu luôn nằm trong màn hình, không phải cuộn, trên máy tính bảng và điện thoại.
- Tỷ lệ hiển thị làm tròn một chữ số, nhưng so ngưỡng bằng số chưa làm tròn. Trường hợp hiện "85,0%" mà vẫn dưới ngưỡng thì chữ "Dưới mục tiêu" quyết định.

## 6. Dữ liệu
Bảng `output_entries`:

| Cột | Kiểu | Ghi chú |
|---|---|---|
| `id` | uuid | Do thiết bị tạo (R10) |
| `line_id`, `product_id`, `time_slot_id` | uuid | |
| `production_date` | date | R03 |
| `quantity` | int | Hàng đạt, từ 0 trở lên; số đang có hiệu lực |
| `target_quantity` | int, null | Mục tiêu **lúc lưu** |
| `threshold_percent` | int | Ngưỡng lúc lưu |
| `slow_reason_id` | uuid, null | |
| `request_hash` | text | Băm nội dung gửi lần đầu, để nhận ra gửi lại |
| `entered_by` | uuid | Lấy từ phiên |
| `entered_at` | timestamptz | Giờ trên thiết bị |
| `received_at` | timestamptz | Giờ máy chủ |
| `version` | int | Tăng mỗi lần sửa (DD-05) |

- Khóa chính: `pk_output_entries` trên `id`, chống gửi trùng.
- Duy nhất: `ux_output_entries_slot` trên (`factory_id`, `line_id`, `production_date`, `time_slot_id`, `product_id`), cho R08.
- Index: `ix_output_entries_date` trên (`factory_id`, `production_date`).

## 7. API

**`GET /api/lines/{lineId}/entry-screen`**: mọi thứ màn hình cần trong một lần gọi: khung ghi, mục tiêu, số đã nhập, danh sách lý do, ngưỡng, giờ máy chủ.

**`POST /api/output-entries`**

```json
{
  "id": "…", "lineId": "…", "productionDate": "2026-12-29", "timeSlotId": "…",
  "productId": "…", "quantity": 118, "slowReasonId": "…",
  "enteredAt": "2026-12-29T12:01:30+07:00"
}
```

| Kết quả | HTTP |
|---|:-:|
| Lưu mới | 201 |
| Đã lưu trước đó với cùng `id` và cùng nội dung | 200 |

Cả hai trả về bản ghi **hiện tại**. Thiết bị coi cả hai là thành công.

Không nhận `factoryId`, `enteredBy`, `targetQuantity` hay tỷ lệ từ thiết bị; máy chủ tự xác định.

## 8. Xử lý ở máy chủ

Trong một transaction:
1. Kiểm quyền với line.
2. Tìm theo `id`. Đã có: `request_hash` giống thì trả 200, khác thì `ENTRY_ID_REUSED`. Bước này đứng trước mọi kiểm tra nghiệp vụ, để lần gửi lại luôn nhận đúng kết quả cũ.
3. Line, mã hàng, khung hợp lệ; khung đã bắt đầu theo giờ máy chủ.
4. Đọc mục tiêu bằng `for share`, đọc ngưỡng.
5. R07: cần lý do mà không có thì `SLOW_REASON_REQUIRED`. Không cần lý do mà vẫn gửi thì bỏ qua lý do, không báo lỗi.
6. `enteredAt` muộn hơn giờ máy chủ quá 5 phút thì dùng giờ máy chủ.
7. Ghi.

**Hai yêu cầu cùng lúc:** cả hai có thể cùng qua bước 2, rồi một bên bị database từ chối với lỗi `23505`. Khi đó hủy transaction, mở transaction mới và xem tên ràng buộc:

| Ràng buộc | Xử lý |
|---|---|
| `pk_output_entries` | Làm lại bước 2 |
| `ux_output_entries_slot` | Đọc lại theo `id`: có thì làm bước 2, không có thì `SLOT_ALREADY_ENTERED` |

Nếu `id` bị trùng nhưng đọc lại không thấy (mã đó thuộc xưởng khác) thì trả `ENTRY_ID_REUSED`, không nói gì về xưởng kia.

`request_hash` tính trên line, ngày, khung, mã hàng, số lượng, lý do; không gồm `enteredAt`. So với giá trị gửi lần đầu chứ không so với `quantity`, vì số có thể đã được sửa sau đó.

## 9. Mã lỗi

| Mã | HTTP | Hiển thị |
|---|:-:|---|
| `SLOW_REASON_REQUIRED` | 422 | Cần chọn lý do chậm |
| `SLOT_NOT_STARTED` | 422 | Khung này chưa bắt đầu |
| `INVALID_QUANTITY` | 422 | Số lượng phải là số nguyên từ 0 trở lên |
| `ITEM_INACTIVE` | 422 | {tên} đã ngừng dùng |
| `SLOT_ALREADY_ENTERED` | 409 | {khung} đã có số {n}, do {tên} nhập lúc {giờ} |
| `ENTRY_ID_REUSED` | 409 | Lượt nhập bị trùng mã. Hãy nhập lại. |

## 10. Kiểm thử

| Mã | Tình huống | Kết quả |
|---|---|---|
| DD-04-TC01 | Mục tiêu 150, nhập 152 | 201, không cần lý do |
| DD-04-TC02 | Mục tiêu 150, nhập 118, không lý do | `SLOW_REASON_REQUIRED` |
| DD-04-TC03 | Mục tiêu 200, nhập 170 | Không cần lý do (đúng 85%) |
| DD-04-TC04 | Mục tiêu 200, nhập 169 | Cần lý do |
| DD-04-TC05 | Không có mục tiêu, hoặc mục tiêu 0 | Lưu được, không cần lý do |
| DD-04-TC06 | Gửi cùng nội dung hai lần | 201 rồi 200; một dòng |
| DD-04-TC07 | 20 yêu cầu giống nhau cùng lúc | Một dòng; mọi yêu cầu thành công |
| DD-04-TC08 | Hai người nhập cùng khung, khác `id`, cùng lúc | Một thành công, một `SLOT_ALREADY_ENTERED` |
| DD-04-TC09 | Lưu 118, sửa thành 128, rồi gửi lại lượt 118 | 200, số vẫn là 128 |
| DD-04-TC10 | Đổi mục tiêu ở kế hoạch sau khi đã nhập khung khác | `target_quantity` của dòng cũ không đổi |
| DD-04-TC11 | Nhập khung 01:00 của ca đêm 29/12 | `production_date` là 29/12 |
| DD-04-TC12 | Nhập -1 | `INVALID_QUANTITY` |
| DD-04-TC13 | Màn hình rộng 375px | Nút Lưu nhìn thấy mà không phải cuộn |

## 11. Chưa chốt

| Câu hỏi | Tạm dùng | Chặn code |
|---|---|:-:|
| Lý do "Khác" có cần ghi thêm chữ không? | Không | Không |
