# DD-09: Báo cáo ngày và xuất Excel

| Trạng thái | Phiên bản | Cập nhật | Quy tắc liên quan |
|---|---|---|---|
| Nháp | 0.3 | 29/12/2026 | R03, R06, R07, R11-R15 |

## 1. Mục đích và phạm vi
Thay việc tổng hợp cuối ngày: mở là có số, xuất Excel gửi được ngay.

Không gồm: báo cáo tháng, so sánh giữa các xưởng, tự gửi email.

## 2. Người dùng và điều kiện
Quản đốc, quản lý xưởng.

## 3. Luồng chính
1. Mở "Báo cáo", chọn ngày sản xuất (mặc định hôm nay) và ca (mặc định tất cả).
2. Xem bảng theo line, lý do chậm, loại lỗi.
3. Bấm "Xuất Excel" để tải file.

## 4. Cách tính

Mỗi dòng là một line + mã hàng:

| Cột | Cách tính |
|---|---|
| Hàng đạt | Tổng `quantity` của mọi khung đã nhập |
| Mục tiêu cả ca | Tổng mục tiêu các khung, dùng `target_quantity` đã lưu nếu khung đã nhập |
| Tỷ lệ đạt | Tổng số / tổng mục tiêu, **chỉ tính khung đã nhập và có mục tiêu lớn hơn 0** |
| Khung thiếu | Số khung có mục tiêu, đã kết thúc, chưa có số |
| Khung chậm | Số khung dưới ngưỡng |
| Hàng lỗi | Tổng lỗi chưa hủy |
| Tỷ lệ lỗi | Theo R13; tử số chỉ lấy lỗi của các khung đã nhập hàng đạt |
| Đã sửa đạt | Tổng số đã sửa chưa hủy, của các lượt lỗi trong ngày này, dù sửa xong vào ngày khác |
| Tổng hàng đạt sau sửa | Hàng đạt + đã sửa đạt |

Tỷ lệ của cả xưởng tính từ **tổng**, không lấy trung bình các tỷ lệ của line.

Ví dụ Line 1, mục tiêu 150 × 4 = 600, đã nhập 152, 118, 150, thiếu Q4:

| Hàng đạt | Mục tiêu cả ca | Tỷ lệ đạt | Khung thiếu | Khung chậm |
|---:|---:|---:|---:|---:|
| 420 | 600 | 420 / 450 = **93,3%** | 1 | 1 |

Lấy 420/600 = 70,0% sẽ coi Q4 là 0, trái với R11. Vì vậy số "Khung thiếu" luôn hiện cạnh tỷ lệ.

| Tình huống | Cách xử lý |
|---|---|
| Ca chưa kết thúc | Ghi "Chưa hết ca" |
| Còn khung thiếu | Ghi "Chưa đủ số liệu", liệt kê line và khung |
| Có số đã sửa | Dùng số mới; đánh dấu và có trang lịch sử sửa trong Excel |
| Hàng được sửa xong sau khi đã xuất báo cáo | Báo cáo của ngày cũ tăng "Đã sửa đạt"; màn hình và file ghi rõ "Số liệu lúc {giờ, ngày}" |
| Line đã ngừng dùng nhưng có số | Vẫn hiện |
| Ngày không có dữ liệu | "Chưa có số liệu cho ngày này" |

## 5. Màn hình và file Excel

Màn hình: hàng tổng, bảng theo line, bảng lý do chậm (số khung), bảng loại lỗi (số lượng).

File `ShiftTally_2026-12-29.xlsx`, theo mẫu [daily-report-sample.xlsx](samples/daily-report-sample.xlsx). Đây là mẫu tự chọn cho bản đầu; sẽ sửa khi có mẫu của khách.

| Trang | Nội dung |
|---|---|
| Tổng hợp | Bảng theo line và dòng cả xưởng, lý do chậm, loại lỗi, chỗ ký xác nhận |
| Chi tiết khung | Line, mã hàng, khung, giờ, mục tiêu, hàng đạt, đạt mục tiêu (%), trạng thái, lý do chậm, hàng lỗi, người nhập |
| Hàng lỗi | Line, mã hàng, khung, loại lỗi, số lượng, đã sửa đạt, còn lại |
| Lịch sử sửa | Line, mã hàng, khung, số cũ, số mới, lý do, người sửa, giờ |

- Trong Excel, tỷ lệ đạt ghi là "Đạt mục tiêu (%)" để không lẫn với "Hàng đạt".
- File mẫu dùng công thức để dễ kiểm tra. Phần mềm ghi sẵn **giá trị đã tính**, để số trong Excel luôn giống màn hình.
- Tách riêng phần tính số và phần trình bày Excel, để đổi mẫu mà không đụng tới cách tính.
- Số ghi dạng số, ngày dạng ngày, để lọc và cộng được.
- Khung chưa nhập ghi "Chưa nhập", không ghi 0.
- Chữ người dùng nhập ghi dạng văn bản, không bao giờ thành công thức (ví dụ lý do bắt đầu bằng `=`).

## 6. Dữ liệu
Không có bảng mới; luôn tính từ dữ liệu gốc nên không bị lệch.

## 7. API

| API | Việc |
|---|---|
| `GET /api/daily-reports/{date}?shiftId=` | Dữ liệu màn hình |
| `GET /api/daily-reports/{date}/excel?shiftId=` | File Excel |

## 8. Xử lý ở máy chủ
- Màn hình và Excel dùng **chung một hàm tính** trong Core.
- Đọc mọi phần trong một transaction `REPEATABLE READ`, để các bảng trong báo cáo khớp nhau khi đang có người nhập.
- **[Đề xuất]** Tạo Excel bằng thư viện ClosedXML (giấy phép MIT). Cần chủ dự án đồng ý trước khi thêm.

## 9. Mã lỗi
Không có mã riêng. Ngày sai định dạng trả `INVALID_REQUEST`.

## 10. Kiểm thử

| Mã | Tình huống | Kết quả |
|---|---|---|
| DD-09-TC01 | Ví dụ ở mục 4 | 420; 600; 93,3%; thiếu 1; chậm 1 |
| DD-09-TC02 | Khung đã nhập 0 | Tính là 0, không phải khung thiếu |
| DD-09-TC03 | Khung không có mục tiêu, nhập 50 | Cộng vào sản lượng, không vào tỷ lệ |
| DD-09-TC04 | Line A 100/100, line B 0/300 | Cả xưởng 25%, không phải 50% |
| DD-09-TC05 | Số trên màn hình và trong Excel | Giống nhau từng ô |
| DD-09-TC06 | Lý do sửa là `=1+1` | Excel hiện chữ `=1+1` |
| DD-09-TC07 | Lượt lỗi đã hủy | Không tính |
| DD-09-TC08 | Khung 01:00 của ca đêm | Nằm trong báo cáo của ngày bắt đầu ca |
| DD-09-TC09 | Một ngày thật của khách, tính tay | Khớp từng số |
| DD-09-TC10 | Dữ liệu của file mẫu | Cả xưởng: 1.267 đạt; 95,3%; thiếu 1; chậm 2; lỗi 17; tỷ lệ lỗi 1,3%; đã sửa đạt 8; đạt sau sửa 1.275 |

## 11. Chưa chốt

| Câu hỏi | Tạm dùng | Chặn code |
|---|---|:-:|
| Mẫu Excel của khách? | File mẫu ở mục 5 | Không |
| Khách tính tỷ lệ ngày thế nào khi thiếu số? | Cách ở mục 4 | Không |
