# DD-06: Nhập khi mất mạng

| Trạng thái | Phiên bản | Cập nhật | Quy tắc liên quan |
|---|---|---|---|
| Nháp | 0.1 | 29/12/2026 | R08, R10, R11 |

## 1. Mục đích và phạm vi
Wi-Fi trong xưởng chập chờn vẫn nhập được; có mạng lại thì số lên máy chủ đủ và không trùng.

Áp dụng cho: nhập sản lượng (DD-04), ghi hàng lỗi (DD-07). Không áp dụng cho: sửa số, ghi "Đã sửa đạt", trang quản lý, báo cáo, **đăng nhập lần đầu**.

## 2. Người dùng và điều kiện
Người dùng đã đăng nhập và mở màn hình nhập ít nhất một lần khi có mạng.

## 3. Luồng chính
1. Bấm Lưu: tạo mã UUID, ghi vào IndexedDB.
2. Ghi xong thì báo "Đã lưu trên máy" và cho nhập tiếp.
3. Gửi lượt cũ nhất trước, từng lượt một.
4. Máy chủ trả 200 hoặc 201: xóa khỏi hàng chờ.
5. Hết hàng chờ thì hiện "Đã gửi hết".

Gửi lại khi: vừa lưu, có mạng trở lại, mở lại trang, và cứ 15 giây nếu còn hàng chờ **[Đề xuất]**.

## 4. Trường hợp khác

| Máy chủ hoặc mạng | Trạng thái lượt | Việc tiếp theo |
|---|---|---|
| Mất mạng, quá 10 giây, lỗi 5xx, 429 | Chờ gửi | Gửi lại với **cùng mã**; dừng hàng đến lần thử sau |
| 401 | Chờ gửi | Báo "Đăng nhập lại để gửi {n} lượt" |
| 400, 403, 404, 409, 422 | Cần xử lý | Giữ lại, báo người dùng, **gửi tiếp các lượt sau** |

| Tình huống | Cách xử lý |
|---|---|
| Mất phản hồi sau khi máy chủ đã lưu | Gửi lại cùng mã, máy chủ trả 200 |
| Mục tiêu đã đổi nên cần thêm lý do | Hiện ở "Cần xử lý", chọn lý do, gửi lại cùng mã |
| Khung đã có số do người khác nhập | Hiện cả hai số; bỏ lượt của mình, hoặc báo quản đốc sửa |
| Đổi người khi còn lượt chờ | Chỉ gửi khi đúng người đã nhập đăng nhập. Hiện "Còn 3 lượt của Nam chưa gửi" |
| Mở hai tab | Chỉ một tab gửi, dùng Web Locks. Nếu cả hai cùng gửi thì máy chủ vẫn chống trùng |
| IndexedDB lỗi hoặc đầy | Báo "Không lưu được trên máy này", giữ nguyên số trên màn hình, **không** báo đã lưu |

Lượt "Cần xử lý" chỉ bị xóa khi người dùng bấm bỏ và xác nhận.

## 5. Màn hình

| Trạng thái | Chữ |
|---|---|
| Không còn hàng chờ | Đã gửi hết |
| Có hàng chờ | Đã lưu trên máy, chờ gửi {n} lượt |
| Có lượt bị từ chối | {n} lượt cần xử lý · Xem |
| Dữ liệu cũ | Mất mạng · Mục tiêu lúc {giờ} |

Không dùng `navigator.onLine` để kết luận đã có mạng: giá trị này có thể là `true` khi Wi-Fi không ra được Internet. Chỉ kết quả gửi mới đáng tin.

## 6. Dữ liệu
IndexedDB `shifttally`:

| Kho | Khóa | Nội dung |
|---|---|---|
| `pendingEntries` | `id` | `type` (output, defect), `userId`, `payload`, `createdAt`, `state` (pending, needsAction), `errorCode`, `attempts` |
| `screenCache` | `lineId` | Dữ liệu màn hình nhập, thời điểm tải |

- Không lưu PIN hay mật khẩu trên máy.
- Gọi `navigator.storage.persist()` để giảm khả năng trình duyệt tự xóa dữ liệu. Xóa dữ liệu trình duyệt hoặc hỏng máy trước khi gửi thì **vẫn mất** các lượt đang chờ.
- Service worker lưu sẵn trang nhập và các file tĩnh. API không đi qua bộ nhớ đệm của service worker.
- Service worker cần HTTPS, trừ `localhost`.

## 7. API
Không có API riêng; dùng `POST /api/output-entries` và `POST /api/defect-entries`. Gửi từng lượt để lỗi của một lượt không ảnh hưởng lượt khác.

## 8. Xử lý ở máy chủ
Theo DD-04 mục 8. Lượt đến muộn vẫn được nhận, kể cả sau khi ca kết thúc.

## 9. Mã lỗi
Không có mã riêng.

## 10. Kiểm thử

| Mã | Tình huống | Kết quả |
|---|---|---|
| DD-06-TC01 | Tắt mạng nhập 10 lượt, bật lại | Đủ 10 dòng, không trùng |
| DD-06-TC02 | Tắt mạng, nhập, tải lại trang, bật mạng | Lượt vẫn còn và được gửi |
| DD-06-TC03 | Máy chủ lưu xong nhưng mất phản hồi | Gửi lại, vẫn một dòng |
| DD-06-TC04 | Lượt thứ 2 trong 5 lượt bị 422 | 4 lượt đã gửi, 1 lượt "Cần xử lý" |
| DD-06-TC05 | Hết phiên khi còn hàng chờ | Không mất; đăng nhập lại thì gửi tiếp |
| DD-06-TC06 | Nam còn 3 lượt, Hoa đăng nhập | Không gửi lượt của Nam dưới tên Hoa |
| DD-06-TC07 | IndexedDB báo lỗi khi ghi | Không báo "Đã lưu" |
| DD-06-TC08 | Hai tab cùng mở, có mạng lại | Không trùng |
| DD-06-TC09 | Thử trên máy tính bảng thật của khách | TC01 đến TC03 đều đạt |

## 11. Chưa chốt

| Câu hỏi | Tạm dùng | Chặn code |
|---|---|:-:|
| Khách dùng máy tính bảng Android hay iPad, đời nào? | Làm theo chuẩn web, thử Chrome trước | Không; chặn bước chạy thử |
| Wi-Fi tại line mất thường trong bao lâu? | Thiết kế cho cả ca | Không |
