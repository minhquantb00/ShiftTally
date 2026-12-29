# Quy trình nghiệp vụ

## 1. Toàn cảnh

```mermaid
flowchart LR
  A[Cài đặt xưởng] --> B[Đặt mục tiêu]
  B --> C[Nhập sản lượng mỗi khung]
  C --> D{Dưới ngưỡng?}
  D -- Có --> E[Chọn lý do chậm]
  D -- Không --> F[Lưu]
  E --> F
  F --> G[Quản đốc theo dõi]
  H[QC ghi lỗi] --> G
  G --> I[Báo cáo ngày, Excel]
```

## 2. Các giai đoạn

| Giai đoạn | Ai | Việc | Thiết kế |
|---|---|---|---|
| Một lần khi bắt đầu | Quản lý xưởng | Khai báo line, ca, khung ghi, mã hàng, lý do chậm, loại lỗi, người dùng | [DD-01](../02-detail-design/DD-01-factory-setup.md), [DD-02](../02-detail-design/DD-02-login-and-permissions.md) |
| Trước mỗi ca | Quản lý xưởng | Đặt mã hàng và mục tiêu cho từng line | [DD-03](../02-detail-design/DD-03-production-plan.md) |
| Mỗi khung ghi | Tổ trưởng | Nhập sản lượng, chọn lý do nếu chậm | [DD-04](../02-detail-design/DD-04-output-entry.md), [DD-06](../02-detail-design/DD-06-offline-sync.md) |
| Khi phát hiện sai | Tổ trưởng, quản đốc | Sửa số, ghi lý do sửa | [DD-05](../02-detail-design/DD-05-output-correction.md) |
| Khi có lỗi | QC | Ghi loại lỗi và số lượng | [DD-07](../02-detail-design/DD-07-defect-entry.md) |
| Khi sửa xong hàng lỗi | QC | Ghi "Đã sửa đạt" vào lượt lỗi đó; để hàng riêng, không đưa lại chỗ tổ trưởng đếm | [DD-07](../02-detail-design/DD-07-defect-entry.md) |
| Trong ca | Quản đốc | Xem line chậm hoặc chưa nhập, xuống xử lý | [DD-08](../02-detail-design/DD-08-line-monitoring.md) |
| Cuối ngày | Quản lý xưởng, quản đốc | Xem báo cáo, xuất Excel | [DD-09](../02-detail-design/DD-09-daily-report.md) |

## 3. Ví dụ một ngày của Line 1

Mục tiêu 600, chia đều 4 Q, mỗi Q là 150.

| Khung | Hàng đạt | Tỷ lệ | Việc xảy ra |
|---|---:|---:|---|
| Q1 | 152 | 101,3% | Lưu ngay |
| Q2 | 118 | 78,7% | Phải chọn lý do: "Chờ vật tư". Quản đốc thấy Line 1 chậm |
| Q3 | 150 | 100,0% | Lưu ngay |
| Q4 | Chưa nhập | | Quản đốc thấy "Chưa nhập", nhắc tổ trưởng |

Báo cáo lúc này ghi tổng 420, tỷ lệ đạt **93,3%** tính trên 3 khung đã nhập (420/450), kèm chữ **"Thiếu 1 khung"**. Báo cáo không coi Q4 là 0.

## 4. Tình huống đặc biệt

| Tình huống | Cách xử lý |
|---|---|
| Mất mạng | Vẫn nhập; thiết bị tự gửi khi có mạng |
| Chưa đặt mục tiêu | Vẫn nhập được; không tính tỷ lệ, không đòi lý do |
| Đổi mã hàng giữa ca | Mỗi mã hàng có một số riêng trong khung đó |
| Line dừng cả khung | Nhập 0 và chọn lý do; không bỏ trống |
| Ca đêm | Các khung sau nửa đêm vẫn thuộc ngày bắt đầu ca |
| Đổi mục tiêu giữa ngày | Chỉ áp dụng cho khung chưa nhập; khung đã nhập giữ mục tiêu cũ |
