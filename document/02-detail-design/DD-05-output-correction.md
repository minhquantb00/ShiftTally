# DD-05: Sửa số đã nhập

| Trạng thái | Phiên bản | Cập nhật | Quy tắc liên quan |
|---|---|---|---|
| Nháp | 0.1 | 29/12/2026 | R05-R09 |

## 1. Mục đích và phạm vi
Sửa số nhập sai mà vẫn biết trước đó là bao nhiêu, ai sửa, vì sao.

Không gồm: đổi line, khung hoặc mã hàng của một lượt nhập; xóa lượt nhập.

## 2. Người dùng và điều kiện

| Vai trò | Được sửa |
|---|---|
| Tổ trưởng | Line của mình, đến 2 giờ sau khi ca kết thúc **[Đề xuất]** |
| Quản đốc, quản lý xưởng | Mọi line, không giới hạn thời gian **[Đề xuất]** |

Sửa số cần có mạng, vì phải biết chắc số mới nhất trên máy chủ. **[Đề xuất]**

## 3. Luồng chính
1. Bấm vào khung đã nhập, chọn "Sửa số".
2. Hiện số hiện tại; nhập số mới và lý do sửa.
3. Số mới dưới ngưỡng thì chọn lý do chậm.
4. Lưu. Khung hiện số mới, kèm chữ "Đã sửa". Bấm vào chữ này để xem lịch sử.

## 4. Trường hợp khác

| Tình huống | Cách xử lý |
|---|---|
| Lượt nhập còn trong hàng chờ | Chưa sửa được; "Chờ gửi xong rồi sửa" |
| Người khác vừa sửa | Báo số mới nhất, yêu cầu xem lại |
| Số mới giống số cũ, lý do chậm cũng giống | Không lưu |
| Chỉ đổi lý do chậm | Được, vẫn ghi vào lịch sử |
| Số mới đã đạt ngưỡng | Bỏ lý do chậm; lý do cũ còn trong lịch sử |
| Nhập nhầm khung | Sửa khung nhầm về số đúng (kể cả 0), nhập số vào khung đúng |

## 5. Màn hình
Hộp thoại gồm: số cũ, số mới, lý do sửa (3-200 ký tự), nút Lưu và Hủy. Lịch sử hiển thị mới nhất trước: "12:15 · Nam · 118 → 128 · Đếm thiếu một khay".

## 6. Dữ liệu
Bảng `output_corrections`, chỉ thêm, không sửa, không xóa:

| Cột | Ghi chú |
|---|---|
| `id` | Do thiết bị tạo, chống gửi trùng |
| `output_entry_id` | |
| `old_quantity`, `new_quantity` | |
| `old_slow_reason_id`, `new_slow_reason_id` | Có thể null |
| `correction_reason` | |
| `corrected_by`, `corrected_at` | Từ phiên và giờ máy chủ |

`shifttally_app` chỉ có quyền `SELECT` và `INSERT` trên bảng này. Index: `ix_output_corrections_entry` trên (`factory_id`, `output_entry_id`).

## 7. API

| API | Việc |
|---|---|
| `POST /api/output-entries/{entryId}/corrections` | Sửa số |
| `GET /api/output-entries/{entryId}/corrections` | Lịch sử |

```json
{ "id": "…", "expectedVersion": 1, "newQuantity": 128, "slowReasonId": null,
  "correctionReason": "Đếm thiếu một khay" }
```

## 8. Xử lý ở máy chủ
Trong một transaction:
1. Khóa dòng `output_entries` bằng `for update`, kiểm quyền và thời hạn.
2. `id` lần sửa đã có cho lượt nhập này: trả kết quả hiện tại, dừng. Bước này đứng trước kiểm tra `version`, vì lần gửi trước đã làm tăng `version`.
3. So `expectedVersion`.
4. Kiểm tra R05, R07 bằng `target_quantity` và `threshold_percent` **đã lưu trong dòng**, không dùng mục tiêu hiện tại của kế hoạch.
5. Thêm vào `output_corrections`, cập nhật `quantity`, `slow_reason_id`, tăng `version`.

## 9. Mã lỗi

| Mã | HTTP | Hiển thị |
|---|:-:|---|
| `ENTRY_CHANGED` | 409 | Số vừa được {tên} sửa thành {n}. Xem lại trước khi sửa. |
| `CORRECTION_PERIOD_ENDED` | 403 | Đã hết hạn sửa. Báo quản đốc. |
| `NOTHING_CHANGED` | 422 | Số mới giống số cũ |
| `CORRECTION_REASON_REQUIRED` | 422 | Cần ghi lý do sửa |

Dùng lại `SLOW_REASON_REQUIRED` và `INVALID_QUANTITY` của DD-04.

## 10. Kiểm thử

| Mã | Tình huống | Kết quả |
|---|---|---|
| DD-05-TC01 | Sửa 118 → 128 (mục tiêu 150) | Số là 128, lý do chậm bị bỏ, có một dòng lịch sử giữ lý do cũ |
| DD-05-TC02 | Sửa 152 → 100, không có lý do chậm | `SLOW_REASON_REQUIRED` |
| DD-05-TC03 | Hai người sửa cùng `version` | Một thành công, một `ENTRY_CHANGED` |
| DD-05-TC04 | Gửi cùng lần sửa hai lần | Cả hai thành công; một dòng lịch sử |
| DD-05-TC05 | Tổ trưởng sửa sau hạn | `CORRECTION_PERIOD_ENDED` |
| DD-05-TC06 | Ứng dụng thử `UPDATE` bảng lịch sử | Database từ chối |
| DD-05-TC07 | Sửa ba lần | Lịch sử có ba dòng, nối tiếp đúng số cũ và mới |

## 11. Chưa chốt

| Câu hỏi | Tạm dùng | Chặn code |
|---|---|:-:|
| Tổ trưởng được sửa đến khi nào? | 2 giờ sau khi ca kết thúc | Không |
| Có cần quản đốc duyệt khi sửa không? | Không | Không |
