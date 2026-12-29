# Thuật ngữ

Dùng đúng một tên cho một khái niệm, trong cả tài liệu, code và database.

| Tiếng Việt | Tên trong code | Bảng | Nghĩa |
|---|---|---|---|
| Xưởng | `Factory` | `factories` | Đơn vị khách hàng; ranh giới tách dữ liệu |
| Line | `Line` | `lines` | Chuyền sản xuất |
| Ca | `Shift` | `shifts` | Ca làm việc, gồm nhiều khung ghi |
| Khung ghi, Q | `TimeSlot` | `time_slots` | Khoảng thời gian cần nhập một số |
| Giờ của khung | `SlotTime` | cột của `time_slots` | Giờ bắt đầu, kết thúc, nghỉ của một khung |
| Lịch khung của ca | `ShiftSchedule` | | Các khung của một ca, đã kiểm tra không chồng giờ |
| Trạng thái khung | `SlotStatus` | | Đạt, chậm, chờ nhập, chưa nhập... |
| Mã hàng | `Product` | `products` | Sản phẩm chạy trên line |
| Kế hoạch | `ProductionPlan` | `production_plans` | Mục tiêu của line, ngày, ca, mã hàng |
| Mục tiêu khung | `SlotTarget` | `slot_targets` | Phần mục tiêu của một khung |
| Sản lượng | `OutputEntry` | `output_entries` | Số **hàng đạt** nhập cho một khung, không gồm hàng lỗi |
| Lần sửa số | `OutputCorrection` | `output_corrections` | Số cũ, số mới, lý do |
| Lý do chậm | `SlowReason` | `slow_reasons` | Danh mục lý do |
| Loại lỗi | `DefectType` | `defect_types` | Danh mục lỗi |
| Hàng lỗi | `DefectEntry` | `defect_entries` | Một lần ghi lỗi |
| Đã sửa đạt | `DefectRepair` | `defect_repairs` | Số hàng lỗi của một lượt đã sửa và kiểm tra đạt |
| Ngày sản xuất | `ProductionDate` | cột `production_date` | Ngày mà ca thuộc về |
| Người dùng | `User` | `users` | Người đăng nhập |
| Tổ trưởng | `TeamLeader` | | Vai trò |
| QC | `QualityController` | | Vai trò |
| Quản đốc | `Supervisor` | | Vai trò |
| Quản lý xưởng | `FactoryManager` | | Vai trò |

"Q" là tên một số nhà máy đặt cho khung ghi. Code không có khái niệm riêng cho Q.
