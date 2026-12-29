# DD-08: Theo dõi các line

| Trạng thái | Phiên bản | Cập nhật | Quy tắc liên quan |
|---|---|---|---|
| Nháp | 0.1 | 29/12/2026 | R03, R06, R07, R11 |

## 1. Mục đích và phạm vi
Quản đốc nhìn một màn hình là biết line nào chậm, vì sao, line nào chưa nhập.

Không gồm: gửi tin nhắn Zalo, SMS; dự báo cuối ngày.

## 2. Người dùng và điều kiện
Quản đốc, quản lý xưởng, QC xem mọi line. Tổ trưởng chỉ xem line của mình.

## 3. Luồng chính
1. Mở "Theo dõi": hiện ngày sản xuất và ca đang chạy.
2. Mỗi line một dòng; line cần chú ý nằm trên cùng.
3. Bấm vào line để xem từng khung, lý do chậm, hàng lỗi.
4. Số tự cập nhật mỗi 5 giây.

## 4. Trạng thái của một khung

Mỗi khung có mục tiêu hoặc có số. Xét từ trên xuống, dừng ở dòng đúng đầu tiên:

| Thứ tự | Điều kiện | Trạng thái |
|:-:|---|---|
| 1 | Có số, không có mục tiêu hoặc mục tiêu 0 | Đã nhập |
| 2 | Có số, dưới ngưỡng | **Chậm** |
| 3 | Có số, còn lại | Đạt |
| 4 | Chưa có số, chưa đến giờ bắt đầu | Chưa tới |
| 5 | Chưa có số, chưa quá giờ kết thúc + 15 phút **[Đề xuất]** | Chờ nhập |
| 6 | Chưa có số, còn lại | **Chưa nhập** |

Ngưỡng dùng giá trị đã lưu trong lượt nhập, để đổi cài đặt không làm đổi kết quả cũ.

**Thứ tự line:** line có khung "Chưa nhập" → line có khung có số gần nhất là "Chậm" → các line khác theo `sort_order`.

| Tình huống | Cách xử lý |
|---|---|
| Tablet của line mất mạng | Hiện "Chưa nhập"; máy chủ không phân biệt được với quên nhập. Chú thích: "Có thể do line mất mạng" |
| Màn hình theo dõi mất mạng | Giữ số cũ, hiện rõ "Mất kết nối, số liệu lúc 10:42" |
| Hai ca chồng giờ | Cho chọn ca |
| Không ca nào đang chạy | Hiện ca gần nhất vừa kết thúc |

## 5. Màn hình

| Line | Mã hàng | Q1 | Q2 | Q3 | Q4 | Tổng | Lỗi | Ghi chú |
|---|---|---|---|---|---|---:|---:|---|
| Line 3 | B07 | 140 Đạt | **Chưa nhập** | Chờ nhập | Chưa tới | 140 | 0 | Q2 quá giờ 40 phút |
| Line 1 | A12 | 152 Đạt | **118 Chậm** | Chờ nhập | Chưa tới | 270 | 6 | Q2: Chờ vật tư |

- Trạng thái có chữ, không chỉ có màu.
- Chế độ TV: chữ to, không có nút, đọc được từ xa.

## 6. Dữ liệu
Không có bảng mới. Đọc từ `slot_targets`, `output_entries`, `defect_entries`.

## 7. API
`GET /api/line-monitoring?date=&shiftId=`: bỏ trống thì lấy ca hiện tại. Trả về giờ máy chủ và danh sách line với các khung đã tính sẵn trạng thái.

**[Đề xuất]** Trình duyệt hỏi lại mỗi 5 giây thay cho SignalR: đơn giản hơn và đủ đạt yêu cầu "vài giây". Tạm dừng khi tab bị ẩn.

## 8. Xử lý ở máy chủ
- Tính trạng thái trong Core, hàm nhận giờ hiện tại làm tham số.
- Lấy dữ liệu bằng số câu truy vấn cố định, không truy vấn theo từng line.
- Mục tiêu tốc độ **[Đề xuất]**: dưới 300 ms với 50 line.

## 9. Mã lỗi
Không có mã riêng.

## 10. Kiểm thử

| Mã | Tình huống | Kết quả |
|---|---|---|
| DD-08-TC01 | Khung kết thúc 10:00, chưa nhập, lúc 10:14 | Chờ nhập |
| DD-08-TC02 | Như trên, lúc 10:16 | Chưa nhập |
| DD-08-TC03 | Nhập 0, mục tiêu 150 | Chậm, không phải "Chưa nhập" |
| DD-08-TC04 | Không có kế hoạch, đã nhập 100 | Đã nhập, không có tỷ lệ |
| DD-08-TC05 | Đổi ngưỡng của xưởng sau khi nhập | Trạng thái cũ không đổi |
| DD-08-TC06 | Lúc 01:30 ngày 30/12, ca đêm 29/12 | Hiện ngày sản xuất 29/12 |
| DD-08-TC07 | Tổ trưởng Line 1 mở màn hình | Chỉ thấy Line 1 |
| DD-08-TC08 | Nhập số ở tablet | Hiện trên màn hình theo dõi trong 10 giây |

## 11. Chưa chốt

| Câu hỏi | Tạm dùng | Chặn code |
|---|---|:-:|
| Bao lâu thì coi là "Chưa nhập"? | 15 phút sau khi hết khung | Không |
| Có cần báo qua Zalo không? | Không | Không |
