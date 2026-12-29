# Tổng quan nghiệp vụ

## 1. Vấn đề

Tổ trưởng ghi sản lượng ra giấy. Cuối ngày, giấy được gửi cho trợ lý sản xuất để nhập lại vào Excel hoặc phần mềm khác.

| Hiện nay | Hậu quả |
|---|---|
| Số chỉ nằm trên giấy trong ngày | Quản lý ở xa line không biết line nào đang chậm |
| Một số được ghi hai lần | Tốn công, dễ sai khi chép |
| Lý do chậm nói miệng | Cuối tháng không biết nguyên nhân nào hay lặp lại |
| Lỗi ghi rời rạc | Khó xem lỗi nào nhiều, ở line nào |

## 2. Giải pháp

Tổ trưởng nhập **một con số cho mỗi khung ghi** ngay tại line. ShiftTally so với mục tiêu, hỏi lý do nếu chậm, cho quản đốc thấy tình hình và tự lập báo cáo ngày.

## 3. Phạm vi

| Có trong bản đầu | Không có trong bản đầu |
|---|---|
| Danh mục line, ca, khung ghi, mã hàng | Kho, mua hàng, kế toán |
| Mục tiêu sản xuất theo line | Lập lịch sản xuất tự động |
| Nhập sản lượng và lý do chậm, kể cả khi mất mạng | Tính lương, chấm công |
| Sửa số có lưu lịch sử | Bảo trì máy |
| Ghi hàng lỗi | Lấy số tự động từ máy móc |
| Theo dõi trong ngày, báo cáo, xuất Excel | Kết nối trực tiếp với ERP |

ShiftTally không thay ERP. Dữ liệu cần đưa sang ERP thì xuất Excel.

## 4. Người dùng

| Vai trò | Cần gì | Dùng gì |
|---|---|---|
| Tổ trưởng | Nhập nhanh, không phải viết báo cáo | Máy tính bảng tại line |
| QC | Ghi loại lỗi, số lượng và hàng đã sửa đạt | Máy tính bảng, điện thoại |
| Quản đốc | Biết ngay line nào chậm, vì sao | Máy tính, TV |
| Quản lý xưởng | Đặt mục tiêu, xem báo cáo, quản lý danh mục | Máy tính |

### Quyền

| Việc | Tổ trưởng | QC | Quản đốc | Quản lý xưởng |
|---|:-:|:-:|:-:|:-:|
| Nhập sản lượng, lý do chậm | Line của mình | | Mọi line | Mọi line |
| Sửa số đã nhập | Line của mình **[Đề xuất: đến hết hạn sửa]** | | Mọi line | Mọi line |
| Ghi hàng lỗi, hàng đã sửa đạt | | Có | Có | Có |
| Theo dõi các line | Line của mình | Có | Có | Có |
| Báo cáo, xuất Excel | | | Có | Có |
| Danh mục, mục tiêu, người dùng | | | | Có |

"Mọi line" là mọi line **trong cùng xưởng**. Không vai trò nào thấy dữ liệu của xưởng khác.

## 5. Tiêu chí thành công

- Người mới nhập xong một khung trong 15 giây.
- Tắt mạng nhập 10 lượt, bật lại đủ 10 lượt, không trùng.
- Chạy song song với giấy 3 ngày liền, lệch dưới 2%.
