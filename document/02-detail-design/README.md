# Detail Design

Mỗi file là thiết kế của một nghiệp vụ. Phần dùng chung (tách xưởng, lỗi, đăng nhập) nằm ở [00-common-design.md](00-common-design.md) và không lặp lại trong từng file.

| Mã | Nghiệp vụ | Bước | Trạng thái |
|---|---|:-:|---|
| [DD-01](DD-01-factory-setup.md) | Cài đặt xưởng: line, ca, khung ghi, danh mục | 3, 7 | Phần dữ liệu: đã code |
| [DD-02](DD-02-login-and-permissions.md) | Đăng nhập và phân quyền | 4 | Đã code, trừ phần quản lý người dùng (bước 7) |
| [DD-03](DD-03-production-plan.md) | Kế hoạch và mục tiêu | 3, 7 | Phần dữ liệu: đã code |
| [DD-04](DD-04-output-entry.md) | Nhập sản lượng, lý do chậm | 5 | Nháp |
| [DD-05](DD-05-output-correction.md) | Sửa số đã nhập | 5 | Nháp |
| [DD-06](DD-06-offline-sync.md) | Nhập khi mất mạng | 6 | Nháp |
| [DD-07](DD-07-defect-entry.md) | Ghi hàng lỗi | 9 | Nháp |
| [DD-08](DD-08-line-monitoring.md) | Theo dõi các line | 9 | Nháp |
| [DD-09](DD-09-daily-report.md) | Báo cáo ngày và Excel | 8 | Nháp |

"Bước" là bước trong lộ trình ở `CLAUDE.md` mục 12. Bảng của DD-01 và DD-03 tạo ở bước 3; màn hình làm ở bước 7. Bước 5 cần line và mục tiêu trước khi có màn hình quản lý, nên lệnh `setup-dev` tạo sẵn một xưởng mẫu, chỉ dùng khi phát triển.

**Trạng thái:** Nháp → Đã duyệt → Đã code. Chỉ code bản **Đã duyệt**, hoặc khi chủ dự án đồng ý rõ ràng. Mục "Chưa chốt" ghi **Chặn code: Có** thì phải có câu trả lời trước khi làm phần đó.

Viết bản mới: chép [00-template.md](00-template.md), lấy số tiếp theo, thêm một dòng vào bảng trên.
