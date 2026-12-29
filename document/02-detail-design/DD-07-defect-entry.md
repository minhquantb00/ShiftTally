# DD-07: Ghi hàng lỗi

| Trạng thái | Phiên bản | Cập nhật | Quy tắc liên quan |
|---|---|---|---|
| Nháp | 0.3 | 29/12/2026 | R03, R05, R09, R10, R12-R15 |

## 1. Mục đích và phạm vi
Ghi loại lỗi và số lượng theo line và khung, để biết lỗi nào nhiều nhất; ghi số hàng đã sửa đạt.

Không gồm: quy trình và thời gian sửa hàng, hủy hàng, chặn xuất hàng, chụp ảnh lỗi, quy trách nhiệm.

## 2. Người dùng và điều kiện
QC, quản đốc, quản lý xưởng. Tổ trưởng không ghi lỗi.

## 3. Luồng chính
1. Màn hình hiện line, khung hiện tại, mã hàng.
2. Chọn loại lỗi, nhập số lượng, bấm Lưu.
3. Lượt vừa ghi hiện trong danh sách bên dưới, kèm tổng lỗi và tỷ lệ lỗi của khung.
4. Khi hàng đã sửa và kiểm tra đạt: tìm lượt lỗi đó, bấm "Đã sửa đạt", nhập số lượng, lưu.

## 4. Trường hợp khác

| Tình huống | Cách xử lý |
|---|---|
| Cùng loại lỗi ghi nhiều lần trong khung | **Cộng dồn**: mỗi lượt là một lần phát hiện |
| Ghi nhầm | "Hủy lượt này" + lý do, rồi ghi lại. Lượt hủy vẫn hiện, gạch ngang |
| Sửa hàng làm nhiều đợt | Ghi nhiều lần vào cùng lượt lỗi; tổng không vượt số lỗi (R15) |
| Sửa xong ở khung hoặc ngày khác | Vẫn ghi vào lượt lỗi gốc; số thuộc về ngày của lượt lỗi, không phải ngày sửa |
| Ghi nhầm "Đã sửa đạt" | Hủy lần ghi đó, kèm lý do |
| Hủy lượt lỗi đã có hàng sửa | Phải hủy các lần "Đã sửa đạt" trước |
| Hàng không sửa được | Để nguyên ở "Còn lại"; bản đầu không tách hàng hủy |
| Mất mạng | Ghi lỗi: theo DD-06. "Đã sửa đạt" cần có mạng, vì phải biết chắc còn lại bao nhiêu **[Đề xuất]** |
| Chưa có sản lượng của khung | Vẫn ghi được; chưa tính tỷ lệ lỗi của khung đó |
| Số lỗi lớn hơn hàng đạt | Hỏi lại, vẫn cho lưu |

Ví dụ: tổ trưởng nhập 118, QC ghi lỗi 6, sau đó sửa đạt 4.

| Tổng làm ra | Tỷ lệ lỗi | Tổng hàng đạt sau sửa | Còn lại |
|---:|---:|---:|---:|
| 118 + 6 = 124 | 6 / 124 = 4,8% | 118 + 4 = 122 | 6 - 4 = 2 |

Khác với sản lượng: sản lượng mỗi khung có một số, hàng lỗi mỗi khung có nhiều lượt.

## 5. Màn hình
Loại lỗi là các nút to, xếp theo `sort_order`. Số lượng mặc định trống, không phải 1. Dòng nhắc: "Một sản phẩm nhiều lỗi thì chỉ ghi lỗi chính".

Mỗi lượt lỗi hiện "Lỗi 6 · Đã sửa đạt 4 · Còn 2". Có bộ lọc "Còn hàng chưa sửa", gồm cả các ngày trước.

## 6. Dữ liệu
Bảng `defect_entries`:

| Cột | Ghi chú |
|---|---|
| `id` | Do thiết bị tạo |
| `line_id`, `production_date`, `time_slot_id`, `product_id`, `defect_type_id` | |
| `quantity` | Số nguyên từ 1 trở lên; không có lỗi thì không cần ghi |
| `request_hash`, `entered_by`, `entered_at`, `received_at` | Như DD-04 |
| `voided_at`, `voided_by`, `void_reason` | Null khi còn hiệu lực |

Bảng `defect_repairs`, mỗi lần sửa xong là một dòng:

| Cột | Ghi chú |
|---|---|
| `id` | Do thiết bị tạo |
| `defect_entry_id` | |
| `quantity` | Số nguyên từ 1 trở lên |
| `repaired_by`, `repaired_at` | Từ phiên và giờ máy chủ |
| `voided_at`, `voided_by`, `void_reason` | Null khi còn hiệu lực |

Index: `ix_defect_repairs_entry` trên (`factory_id`, `defect_entry_id`).

Index: `ix_defect_entries_date` trên (`factory_id`, `production_date`). Mọi tổng chỉ tính dòng có `voided_at` null.

## 7. API

| API | Việc |
|---|---|
| `GET /api/defect-entries?lineId=&date=` | Danh sách |
| `POST /api/defect-entries` | Ghi lỗi; 201 lần đầu, 200 khi gửi lại |
| `POST /api/defect-entries/{entryId}/voids` | `{voidReason}` |
| `POST /api/defect-entries/{entryId}/repairs` | `{id, quantity}`; 201 lần đầu, 200 khi gửi lại |
| `POST /api/defect-repairs/{repairId}/voids` | `{voidReason}` |

QC hủy được lượt của mình đến 2 giờ sau khi ca kết thúc; quản đốc và quản lý hủy được mọi lượt. **[Đề xuất]**

## 8. Xử lý ở máy chủ
**Ghi và hủy lượt lỗi.** Ghi: như DD-04 mục 8, bỏ phần mục tiêu, lý do chậm và khóa theo khung. Hủy: chỉ cập nhật khi `voided_at` đang null; đã hủy rồi thì trả thành công, không đổi người hủy đầu tiên.

**Ghi "Đã sửa đạt".** Trong một transaction:
1. Khóa dòng `defect_entries` bằng `for update`, kiểm quyền.
2. `id` đã có: cùng lượt lỗi và cùng số lượng thì trả kết quả hiện tại; khác thì `ENTRY_ID_REUSED`. Bước này đứng trước kiểm tra tổng, vì lần gửi trước đã được cộng vào.
3. Lượt lỗi đã hủy thì `DEFECT_VOIDED`.
4. Tổng các lần chưa hủy cộng số mới lớn hơn số lỗi thì `REPAIR_EXCEEDS_DEFECTS`.
5. Ghi.

Hủy lượt lỗi cũng khóa cùng dòng này, để không có lần sửa nào chen vào giữa. Không thao tác nào ở đây cập nhật `output_entries`.

## 9. Mã lỗi

| Mã | HTTP | Hiển thị |
|---|:-:|---|
| `INVALID_DEFECT_QUANTITY` | 422 | Số lỗi phải từ 1 trở lên |
| `VOID_REASON_REQUIRED` | 422 | Cần ghi lý do hủy |
| `VOID_PERIOD_ENDED` | 403 | Đã hết hạn hủy. Báo quản đốc. |
| `REPAIR_EXCEEDS_DEFECTS` | 422 | Chỉ còn {n} hàng lỗi chưa sửa |
| `DEFECT_VOIDED` | 409 | Lượt lỗi này đã bị hủy |
| `DEFECT_HAS_REPAIRS` | 409 | Hủy các lần "Đã sửa đạt" trước |

Dùng lại `ENTRY_ID_REUSED`, `SLOT_NOT_STARTED`, `ITEM_INACTIVE` của DD-04.

## 10. Kiểm thử

| Mã | Tình huống | Kết quả |
|---|---|---|
| DD-07-TC01 | Ghi "Xước" 3 rồi "Xước" 2 cùng khung | Hai lượt, tổng 5 |
| DD-07-TC02 | Hủy lượt 3 | Tổng còn 2, lượt cũ vẫn xem được |
| DD-07-TC03 | Gửi cùng mã hai lần | Một lượt |
| DD-07-TC04 | Hủy hai lần | Người hủy và thời điểm giữ theo lần đầu |
| DD-07-TC05 | Tổ trưởng ghi lỗi | 403 |
| DD-07-TC06 | Số lượng 0 | `INVALID_DEFECT_QUANTITY` |
| DD-07-TC07 | Đạt 118, lỗi 6 | Tỷ lệ lỗi 4,8% |
| DD-07-TC08 | Đạt 0, lỗi 0 | Không hiện tỷ lệ, không báo lỗi chia cho 0 |
| DD-07-TC09 | Lỗi 3, chưa nhập hàng đạt | Hiện số lỗi 3, không hiện tỷ lệ |
| DD-07-TC10 | Lỗi 6, sửa đạt 4 | Còn 2; hàng đạt của khung vẫn 118; tỷ lệ lỗi vẫn 4,8% |
| DD-07-TC11 | Lỗi 6, đã sửa 4, ghi thêm 3 | `REPAIR_EXCEEDS_DEFECTS` |
| DD-07-TC12 | Lỗi 6, hai người cùng lúc ghi 4 | Một thành công, một `REPAIR_EXCEEDS_DEFECTS` |
| DD-07-TC13 | Lỗi 6, ghi 6, gửi lại cùng mã | 200, tổng vẫn 6 |
| DD-07-TC14 | Hủy lượt lỗi đã có hàng sửa | `DEFECT_HAS_REPAIRS` |
| DD-07-TC15 | Lỗi ngày 29/12, sửa xong ngày 30/12 | Tính vào báo cáo ngày 29/12 |

## 11. Chưa chốt

| Câu hỏi | Tạm dùng | Chặn code |
|---|---|:-:|
| Hàng sửa xong có quay lại line và được tổ trưởng đếm chung không? | Để riêng, không đếm lại (R14). Nếu khách không tách được thì phải đổi cách tính | Không; phải có câu trả lời trước khi chạy thử |
| Lỗi có cần gắn bộ phận liên quan không? | Không | Không |
