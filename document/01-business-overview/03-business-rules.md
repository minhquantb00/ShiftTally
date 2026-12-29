# Quy tắc nghiệp vụ

**Trạng thái:** chủ dự án duyệt ngày 29/12/2026, trừ các đoạn ghi [Đề xuất].

Đây là **bản gốc** của các quy tắc. Detail Design, code và kiểm thử dùng mã R01-R15 để nhắc tới. Không đánh số lại; quy tắc bỏ đi thì ghi "Đã bỏ".

| Mã | Quy tắc | Ví dụ |
|---|---|---|
| R01 | Mỗi xưởng tự cài khung ghi: theo Q, theo giờ hoặc giờ bất kỳ | Xưởng A có 4 Q, xưởng B có 8 khung một giờ |
| R02 | Các khung trong cùng một ca không chồng giờ | 08:00-10:00 và 10:00-12:00 hợp lệ; 08:00-10:00 và 09:30-11:00 không hợp lệ |
| R03 | Ca qua đêm thuộc ngày bắt đầu ca | Ca đêm bắt đầu 22:00 ngày 29/12; khung 01:00 vẫn là ngày sản xuất 29/12 |
| R04 | Số nhập là **hàng đạt** của riêng khung đó: không gồm hàng lỗi, không cộng dồn | Q1 làm 152, Q2 làm 118 thì Q2 nhập 118, không nhập 270 |
| R05 | Sản lượng và số lỗi là số nguyên từ 0 trở lên | Không nhận -1 hoặc 10,5 |
| R06 | Tỷ lệ đạt = sản lượng / mục tiêu của khung. Không có mục tiêu hoặc mục tiêu bằng 0 thì không tính và không đòi lý do | |
| R07 | Tỷ lệ dưới ngưỡng thì bắt buộc có lý do; bằng ngưỡng thì không. So sánh trên số chưa làm tròn | Ngưỡng 85%, mục tiêu 200: 170 không cần lý do, 169 cần |
| R08 | Mỗi line, ngày sản xuất, khung, mã hàng chỉ có một số có hiệu lực | Nhập lần hai phải đi theo chức năng sửa số |
| R09 | Sửa số phải có lý do và giữ số cũ, người sửa, thời điểm sửa | 118 → 128, "Đếm thiếu một khay" |
| R10 | Mỗi lần nhập có mã riêng do thiết bị tạo; gửi lại cùng mã không tạo dòng mới | |
| R11 | "Chưa nhập" khác "nhập số 0" | Ô trống ghi "Chưa nhập", không ghi 0 |
| R12 | Danh mục đã có dữ liệu thì chỉ ngừng dùng, không xóa | Line 3 đã nghỉ vẫn xem được báo cáo cũ |
| R13 | Tỷ lệ lỗi = hàng lỗi / (hàng đạt + hàng lỗi). Chỉ tính khung đã nhập hàng đạt; tổng bằng 0 thì không tính | Đạt 118, lỗi 6: 6 / 124 = 4,8% |
| R14 | Mỗi sản phẩm chỉ đếm **một lần**, theo kết quả kiểm tra lần đầu. Hàng sửa xong không cộng vào hàng đạt của khung. Sản phẩm có nhiều lỗi thì chỉ ghi lỗi chính | Làm 124, lần đầu đạt 118, lỗi 6. Sửa xong 4 thì hàng đạt vẫn là 118 |
| R15 | Tổng "Đã sửa đạt" của một lượt lỗi không vượt quá số lỗi của lượt đó. Tổng hàng đạt sau sửa = hàng đạt + đã sửa đạt. Hàng sửa không làm đổi tỷ lệ đạt và tỷ lệ lỗi | 118 + 4 = 122; còn lại 6 - 4 = 2; tỷ lệ lỗi vẫn 4,8% |

Chủ dự án chốt ngày 29/12/2026: số nhập là hàng đạt (R04, R13); hàng sửa xong ghi riêng (R14, R15).

Hai tỷ lệ khác nhau, đừng nhầm: **tỷ lệ đạt** (R06) so hàng đạt với mục tiêu; **tỷ lệ lỗi** (R13) so hàng lỗi với tổng làm ra.

**[Đề xuất]** Ngưỡng ở R07 mặc định 85%, mỗi xưởng đổi được từ 1% đến 100%.

## Chia mục tiêu của ca cho các khung [Đề xuất]

1. Số phút làm việc của khung = độ dài khung - phút nghỉ.
2. Mục tiêu khung = mục tiêu ca × phút của khung / tổng phút, làm tròn **xuống**.
3. Phần còn thiếu cộng 1 cho từng khung, từ khung đầu.

Ví dụ mục tiêu 1.000, bốn khung 120, 120, 120 và 100 phút (tổng 460):

| Khung | Phút | Tính | Làm tròn xuống | Kết quả |
|---|---:|---:|---:|---:|
| Q1 | 120 | 260,87 | 260 | 261 |
| Q2 | 120 | 260,87 | 260 | 261 |
| Q3 | 120 | 260,87 | 260 | 261 |
| Q4 | 100 | 217,39 | 217 | 217 |
| Tổng | 460 | 1.000 | 997 | **1.000** |

Quản lý sửa được mục tiêu từng khung sau khi chia.
