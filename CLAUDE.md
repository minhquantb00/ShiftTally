# ShiftTally

Tài liệu này cho Claude và lập trình viên biết ShiftTally là gì, làm theo quy tắc nào và đang ở đâu. Đọc trước khi sửa code. Khi một quyết định thay đổi, sửa file này trong cùng commit.

Ký hiệu: **[Đề xuất]** là phương án chưa được chốt. Mục 13 liệt kê những điều chưa biết. Gặp hai loại này thì hỏi, đừng tự coi là đã chốt.

File này là **bản tóm tắt**. Chi tiết nằm trong `document/`; khi khác nhau thì theo `document/` và sửa lại file này:

| Khi cần | Đọc |
|---|---|
| Hiểu nghiệp vụ, quy tắc R01-R15, thuật ngữ | `document/01-business-overview/` |
| Code hoặc kiểm thử một chức năng | `document/02-detail-design/00-common-design.md` và bản `DD-xx` của chức năng đó |
| Viết code, đặt tên | `document/03-coding-standards/` |

Chỉ code Detail Design có trạng thái "Đã duyệt", hoặc khi chủ dự án đồng ý rõ ràng.

## 1. Tổng quan

ShiftTally (shift = ca, tally = kiểm đếm) là phần mềm web ghi **sản lượng và hàng lỗi ngay tại line sản xuất**, thay cho giấy và Excel.

**Vấn đề:** tổ trưởng ghi sản lượng ra giấy, cuối ngày mới gửi để người khác nhập lại. Quản lý biết line chậm quá muộn, số liệu dễ sai và mất công nhập hai lần. Nhà máy đã có ERP vẫn có thể gặp việc này: một nhà máy 8 line được khảo sát đã dùng ERP 6 năm mà vẫn ghi sản lượng ra giấy.

**Cách giải quyết:** mỗi khung ghi (một Q hoặc một giờ), tổ trưởng nhập một con số trên máy tính bảng. Hệ thống so với mục tiêu, hỏi lý do nếu chậm, báo quản đốc và tự làm báo cáo cuối ngày.

**Tiêu chí thành công:**
- Người mới nhập xong một khung trong 15 giây.
- Mất mạng vẫn nhập được, có mạng lại thì không mất và không trùng dữ liệu.
- Lệch dưới 2% so với số trên giấy trong 3 ngày liền khi chạy song song.

**Phạm vi bản đầu:** ghi sản lượng, lý do chậm, hàng lỗi, theo dõi trong ngày, báo cáo và xuất Excel.

**Không làm ở bản đầu:** kho, mua hàng, kế toán, tính lương, bảo trì máy, lập lịch sản xuất, kết nối tự động với ERP hay máy móc. ShiftTally không thay ERP; trao đổi dữ liệu bằng file Excel.

## 2. Thuật ngữ

| Tiếng Việt | Trong code | Nghĩa |
|---|---|---|
| Xưởng | `Factory` | Đơn vị khách hàng; ranh giới tách dữ liệu |
| Line | `Line` | Chuyền sản xuất |
| Ca | `Shift` | Ca làm việc, gồm nhiều khung ghi |
| Khung ghi | `TimeSlot` | Khoảng thời gian cần nhập một số |
| Q | `TimeSlot` | Tên một số nhà máy dùng cho khung ghi, thường 4 Q mỗi ngày |
| Mã hàng | `Product` | Sản phẩm đang chạy trên line |
| Kế hoạch ngày | `ProductionPlan` | Line, ngày, ca, mã hàng |
| Mục tiêu khung | `SlotTarget` | Mục tiêu của một khung trong kế hoạch |
| Sản lượng | `OutputEntry` | Số hàng đạt nhập cho một line trong một khung |
| Lý do chậm | `SlowReason` | Lý do chọn từ danh sách khi chưa đạt ngưỡng |
| Hàng lỗi | `DefectEntry` | Số lỗi theo loại lỗi |
| Đã sửa đạt | `DefectRepair` | Số hàng lỗi đã sửa và kiểm tra đạt |
| Loại lỗi | `DefectType` | Danh mục lỗi của xưởng |
| Ngày sản xuất | `ProductionDate` | Ngày mà ca thuộc về |

Luôn dùng đúng tên tiếng Anh trong bảng này.

## 3. Người dùng và quyền

| Việc | Tổ trưởng | QC | Quản đốc | Quản lý xưởng |
|---|:-:|:-:|:-:|:-:|
| Nhập sản lượng, lý do chậm | Line của mình | | Mọi line | Mọi line |
| Sửa số đã nhập | Line của mình **[Đề xuất: đến 2 giờ sau khi ca kết thúc]** | | Mọi line | Mọi line |
| Ghi hàng lỗi, hàng đã sửa đạt | | Có | Có | Có |
| Theo dõi các line | Line của mình | Có | Có | Có |
| Báo cáo, xuất Excel | | | Có | Có |
| Line, mã hàng, mục tiêu, người dùng | | | | Có |

- Tổ trưởng và QC: quét QR của line, chọn tên, nhập PIN.
- Quản đốc và quản lý xưởng: tên đăng nhập và mật khẩu.
- Quyền phải kiểm tra ở máy chủ. Ẩn nút trên màn hình không phải là phân quyền.

## 4. Luồng sử dụng

1. **Đầu ngày:** quản lý đặt mã hàng và mục tiêu cho từng line.
2. **Mỗi khung:** tổ trưởng mở máy tính bảng; màn hình đã hiện sẵn line, mã hàng, khung hiện tại và mục tiêu. Nhập số rồi lưu.
3. **Nếu dưới ngưỡng:** chọn lý do chậm rồi mới lưu được.
4. **Trong ngày:** QC ghi lỗi và hàng đã sửa đạt; quản đốc xem line nào chậm hoặc chưa nhập.
5. **Cuối ngày:** quản lý xem báo cáo và xuất Excel.

## 5. Quy tắc nghiệp vụ

Các quy tắc này nằm trong `ShiftTally.Core` và phải có kiểm thử.

| Mã | Quy tắc |
|---|---|
| R01 | Mỗi xưởng tự cài khung ghi: theo Q, theo giờ hoặc giờ bất kỳ. Không viết cứng 4 Q hay 8 giờ. |
| R02 | Các khung trong cùng một ca không chồng giờ nhau. |
| R03 | Ca qua đêm thuộc **ngày bắt đầu ca**. Khung 01:00 của ca đêm 29/12 có ngày sản xuất là 29/12. |
| R04 | Con số nhập là **hàng đạt** của riêng khung đó: không gồm hàng lỗi, không cộng dồn. |
| R05 | Sản lượng và số lỗi là số nguyên, từ 0 trở lên. |
| R06 | Tỷ lệ đạt = sản lượng / mục tiêu của khung. Không có mục tiêu hoặc mục tiêu bằng 0 thì không tính tỷ lệ và không đòi lý do. |
| R07 | Tỷ lệ **dưới 85%** thì bắt buộc có lý do. Đúng 85% thì không cần. So sánh trên số chưa làm tròn. |
| R08 | Mỗi line, ngày sản xuất, khung và mã hàng chỉ có **một** số có hiệu lực. |
| R09 | Sửa số phải có lý do sửa, và giữ lại số cũ, người sửa, thời điểm sửa. Không ghi đè mất lịch sử. |
| R10 | Mỗi lần nhập có mã riêng do thiết bị tạo. Gửi lại cùng mã thì không tạo dòng mới. |
| R11 | Khung "chưa nhập" khác với "nhập số 0". Màn hình và báo cáo phải phân biệt hai trường hợp. |
| R12 | Line, mã hàng, người dùng đã có dữ liệu thì chỉ ngừng dùng, không xóa. |
| R13 | Tỷ lệ lỗi = hàng lỗi / (hàng đạt + hàng lỗi), chỉ tính khung đã nhập hàng đạt. Tổng bằng 0 thì không tính. |
| R14 | Mỗi sản phẩm đếm một lần theo kết quả kiểm tra lần đầu. Hàng sửa xong không cộng vào hàng đạt của khung; sản phẩm nhiều lỗi chỉ ghi lỗi chính. |
| R15 | Tổng "Đã sửa đạt" không vượt quá số lỗi của lượt đó. Tổng hàng đạt sau sửa = hàng đạt + đã sửa đạt; không làm đổi tỷ lệ đạt và tỷ lệ lỗi. |

**Ví dụ:** mục tiêu Q2 là 150. Nhập 118 → 78,7% → phải chọn lý do. Nhập 128 → 85,3% → lưu luôn.

**[Đề xuất]** Ngưỡng mặc định 85%, mỗi xưởng đổi được. Mục tiêu ca chia cho các khung theo số phút làm việc; phần dư cộng vào các khung đầu để tổng đúng bằng mục tiêu ca.

## 6. Công nghệ

| Phần | Chọn | Lý do |
|---|---|---|
| Ngôn ngữ, nền tảng | C#, .NET 10, ASP.NET Core | Chủ dự án thạo C# |
| Database | PostgreSQL 18 | Miễn phí, có Row-Level Security |
| Truy cập dữ liệu | EF Core 10 + Npgsql | Đã chốt; dùng phiên bản `10.*` |
| Màn hình nhập | PWA bằng JavaScript thuần, IndexedDB | Phải chạy được khi mất mạng |
| Kiểm thử | xUnit | |
| Triển khai | Docker Compose, Caddy, một VPS | Đơn giản, chi phí thấp |

Không thêm thư viện hay công nghệ mới khi chưa hỏi. Không dùng microservices, MediatR, CQRS hay message queue.

## 7. Kiến trúc

Một khối chia lớp (layered monolith): một chương trình, một database.

```
ShiftTally.sln
src/ShiftTally.Core      Entity và quy tắc. Không phụ thuộc EF Core, database, web
src/ShiftTally.Data      ShiftTallyDbContext, cấu hình bảng, migration. Phụ thuộc Core
src/ShiftTally.Web       API, đăng nhập, phân quyền, màn hình. Phụ thuộc Core và Data
test/ShiftTally.Tests    Kiểm thử tự động
deployment               Docker Compose, Caddy, sao lưu
document                 Nghiệp vụ, Detail Design, quy tắc code
```

- Thư mục là `test` và `deployment`, không phải `tests` hay `deploy`.
- Không gắn attribute EF Core vào class trong Core; cấu hình bằng `IEntityTypeConfiguration<T>` trong Data.
- Không tạo repository chung bọc ngoài `DbContext`.
- Web không chứa quy tắc nghiệp vụ; gọi sang Core.
- Trong Web: `Features/<chức năng>` chứa API, `Security` chứa phiên và quyền, `Html` chứa trang (nhúng vào chương trình), `wwwroot` chứa CSS và JavaScript.
- API mới mặc định bắt buộc đăng nhập; khai báo quyền bằng `RequirePermission(...)`.
- Trang có Content-Security-Policy: không viết script hay style ngay trong HTML, không tải từ trang khác.
- `ProjectStructureTests` kiểm tra Core không phụ thuộc Data và Web.

## 8. Dữ liệu [Đề xuất, chốt ở bước 3]

| Bảng | Cột chính |
|---|---|
| `factories` | tên, múi giờ, ngưỡng chậm |
| `lines` | tên, mã QR, đang dùng |
| `users` | tên, vai trò, PIN hoặc mật khẩu đã băm, đang dùng |
| `user_lines` | người dùng được phụ trách line nào |
| `shifts` | tên, thứ tự, đang dùng |
| `time_slots` | ca, tên, giờ bắt đầu, giờ kết thúc, bắt đầu hôm sau hay không, phút nghỉ |
| `products` | mã, tên, đang dùng |
| `slow_reasons`, `defect_types` | tên, thứ tự, đang dùng |
| `production_plans` | line, ngày sản xuất, ca, mã hàng |
| `slot_targets` | kế hoạch, khung, mục tiêu của khung |
| `output_entries` | mã từ thiết bị, line, ngày, khung, mã hàng, mục tiêu và ngưỡng lúc nhập, số lượng, lý do chậm, người nhập, giờ nhập, giờ máy chủ nhận |
| `output_corrections` | dòng gốc, số cũ, số mới, lý do sửa, người sửa, thời điểm |
| `defect_entries` | mã từ thiết bị, line, ngày, khung, mã hàng, loại lỗi, số lượng, người ghi |
| `defect_repairs` | lượt lỗi, số đã sửa đạt, người ghi, thời điểm |

- Tên bảng và cột: tiếng Anh, `snake_case`.
- Khóa ngoại giữa các bảng của xưởng gồm cả `factory_id`, vì PostgreSQL không áp dụng RLS khi kiểm tra khóa ngoại.
- Mọi bảng thuộc về xưởng đều có `factory_id`; index và khóa duy nhất bắt đầu bằng `factory_id`.
- Thời điểm lưu UTC (`timestamptz`), hiển thị theo múi giờ của xưởng. Ngày sản xuất là `date`.
- Lưu mục tiêu lúc nhập vào `output_entries`, để đổi kế hoạch sau này không làm đổi số liệu cũ.

### Tách dữ liệu từng xưởng

Bắt buộc có đủ hai lớp:
1. **Global query filter** của EF Core theo `factory_id`.
2. **Row-Level Security** của PostgreSQL, vì `IgnoreQueryFilters()` và SQL viết tay bỏ qua được lớp 1.

- Mã xưởng lấy từ phiên đăng nhập, **không bao giờ** lấy từ dữ liệu trình duyệt gửi lên. Trước khi đăng nhập, tra bằng hai hàm nêu trong `00-common-design.md`.
- Ứng dụng kết nối bằng tài khoản thường, không phải superuser, không có `BYPASSRLS`, không phải chủ bảng. Migration dùng tài khoản khác.
- Đặt mã xưởng cho PostgreSQL theo từng transaction, để kết nối dùng lại từ pool không mang mã của xưởng trước.
- Không có mã xưởng thì truy vấn trả về rỗng, không trả về tất cả.
- Đọc dữ liệu cũng phải mở transaction (`Database.BeginTransactionAsync`); đọc ngoài transaction trả về rỗng.
- Bảng mới thuộc về xưởng phải có trong migration: bật RLS, chính sách `rls_<bảng>_factory` và cấp quyền cho `shifttally_app`.

## 9. Nhập khi mất mạng

1. Thiết bị tạo mã riêng (UUID) cho lần nhập và lưu vào IndexedDB **trước khi** gửi.
2. Màn hình báo rõ "Đã lưu trên máy, chờ gửi" hoặc "Đã gửi".
3. Có mạng thì gửi lần lượt; lỗi mạng thì thử lại với **cùng mã**.
4. Máy chủ dựa vào ràng buộc duy nhất của database để chống trùng. Chỉ kiểm tra bằng code trước khi ghi là không đủ khi hai yêu cầu đến cùng lúc.
5. Thiết bị chỉ xóa khỏi hàng chờ khi máy chủ xác nhận đã lưu.
6. Bị máy chủ từ chối (không phải lỗi mạng) thì giữ lại và báo người dùng, không âm thầm bỏ.

## 10. Màn hình

| Màn hình | Người dùng | Thiết bị |
|---|---|---|
| Đăng nhập line | Tổ trưởng, QC | Máy tính bảng |
| Nhập sản lượng | Tổ trưởng | Máy tính bảng, điện thoại |
| Ghi hàng lỗi | QC | Máy tính bảng, điện thoại |
| Theo dõi các line | Quản đốc | Máy tính, TV |
| Báo cáo ngày, xuất Excel | Quản đốc, quản lý | Máy tính |
| Quản lý danh mục và kế hoạch | Quản lý xưởng | Máy tính |

- Chữ hiển thị bằng tiếng Việt, ngắn, dùng từ của xưởng.
- Nút và ô số to, bấm được khi đeo găng; dùng bàn phím số.
- Không chỉ dùng màu để báo trạng thái; luôn kèm chữ.
- Bấm Lưu hai lần liên tiếp không tạo hai dòng.

## 11. Quy ước làm việc

- Tên class, hàm, bảng, commit: tiếng Anh. Chú thích, tài liệu, giao diện: tiếng Việt.
- Bật `Nullable`; không để thêm cảnh báo build.
- Dùng `async` và truyền `CancellationToken` cho thao tác database.
- Truy vấn chỉ đọc dùng `AsNoTracking()` và chỉ lấy cột cần.
- Lấy giờ qua `TimeProvider`, không gọi `DateTime.Now`, để kiểm thử được ca đêm.
- SQL viết tay phải dùng tham số, không nối chuỗi.
- Chỉ sửa database bằng migration. Không sửa migration đã chạy ở máy chủ thật.
- Mật khẩu, chuỗi kết nối: `dotnet user-secrets` khi phát triển, biến môi trường khi chạy thật. Không ghi vào `appsettings.json`, không đưa lên Git, không in ra log.
- PIN và mật khẩu phải băm; giới hạn số lần thử sai.

### Kiểm thử

- Mỗi quy tắc R01-R15 có ít nhất một kiểm thử, gồm cả giá trị ở ranh giới.
- Kiểm thử liên quan đến database chạy trên **PostgreSQL thật**; không dùng EF Core InMemory hay SQLite, vì chúng không có RLS.
- Bắt buộc có: xưởng A không đọc và không ghi được dữ liệu xưởng B; gửi trùng và gửi đồng thời chỉ tạo một dòng.
- Kiểm thử hỏng thì sửa code; không bỏ qua hoặc sửa kiểm thử cho khớp code sai.
- Chưa chạy được kiểm thử nào thì nói rõ, không báo là đã đạt.

### Lệnh thường dùng

```
dotnet build
dotnet test
dotnet run --project src/ShiftTally.Web        # http://localhost:5080
dotnet run --project src/ShiftTally.Web -- setup-dev   # máy mới: tạo tài khoản, bảng, xưởng mẫu
dotnet run --project src/ShiftTally.Web -- migrate     # cập nhật các bảng
dotnet ef migrations add <Name> --project src/ShiftTally.Data --startup-project src/ShiftTally.Web
```

`setup-dev` hỏi mật khẩu `postgres`, tự đặt mật khẩu cho `shifttally_owner` và `shifttally_app`, rồi lưu kết nối vào user-secrets. Database phát triển là `shifttally`; kiểm thử dùng `shifttally_test` và **dựng lại toàn bộ bảng ở đó mỗi lần chạy**.

## 12. Lộ trình và tình trạng

Cập nhật lần cuối: 29/12/2026.

| Bước | Nội dung | Xong khi | Tình trạng |
|---|---|---|---|
| 1 | Tạo dự án | Trang chạy, kiểm thử đạt, có Git | Xong |
| 2 | Quy tắc trong Core | Kiểm thử R01-R15 thuộc phần Core đạt | Xong phần không cần database. R08 và phần chống trùng của R10 làm cùng bảng sản lượng ở bước 5; R12 đã có ở bước 3 |
| 3 | Database, migration, tách xưởng | Xưởng A không đọc được dữ liệu xưởng B | Xong: danh mục, kế hoạch, tách xưởng. Bảng sản lượng và hàng lỗi tạo ở bước 5 và 9 |
| 4 | Đăng nhập và quyền | Tổ trưởng không mở được trang quản lý | Đã viết: đăng nhập QR + PIN, đăng nhập mật khẩu, kiểm quyền, hai màn hình. Chờ chủ dự án chạy thử |
| 5 | Màn hình nhập, lý do chậm | Người mới nhập xong trong 15 giây | Chưa làm |
| 6 | Nhập khi mất mạng | Tắt mạng nhập 10 lượt, bật lại đủ 10 | Chưa làm |
| 7 | Trang quản lý | Khách tự thêm được line | Chưa làm |
| 8 | Báo cáo, Excel | Khớp với một ngày tính tay | Chưa làm |
| 9 | Màn hình quản đốc, QC | Số vừa nhập hiện trong vài giây | Chưa làm |
| 10 | Máy chủ, sao lưu, chạy thử | Lệch dưới 2% trong 3 ngày | Chưa làm |

Làm từng bước, xong và kiểm thử bước này rồi mới sang bước sau. Bước 10 phải thử **khôi phục** từ bản sao lưu, không chỉ tạo bản sao lưu.

## 13. Chưa biết, cần hỏi khách hàng

- Hàng sửa xong có quay lại line và được đếm chung không? (R14 giả định để riêng; cần trả lời trước khi chạy thử)
- Ghi theo Q hay theo giờ? Giờ bắt đầu và kết thúc từng khung, giờ nghỉ?
- Có bao nhiêu line, mấy ca, có ca đêm không?
- Mục tiêu đặt theo ngày hay theo khung? Một khung có chạy nhiều mã hàng không?
- Mẫu phiếu giấy và mẫu báo cáo Excel đang dùng? (tạm dùng `document/02-detail-design/samples/daily-report-sample.xlsx`)
- Danh sách lý do chậm và loại lỗi?
- Wi-Fi tại line, loại máy tính bảng?
- Được đặt dữ liệu trên máy chủ thuê ngoài hay phải đặt trong nhà máy?
- Hạn bàn giao, tiêu chí nghiệm thu, ai sở hữu mã nguồn?

## 14. Hướng dẫn cho Claude

- Trả lời chủ dự án bằng tiếng Việt, ngắn gọn, dễ hiểu.
- Dự án làm từ đầu. Không lấy code, dữ liệu hay thiết kế từ dự án khác.
- Trước khi code, đọc Detail Design và quy tắc code. Cần làm khác thì sửa tài liệu trước, sau khi chủ dự án đồng ý.
- Chỉ làm bước được yêu cầu; không tự làm trước bước sau.
- Nói rõ phần nào đã chạy thử, phần nào chưa.
- Không hỏi mật khẩu và không ghi mật khẩu vào file.
- Không ghi tên hoặc số liệu thật của khách hàng vào mã nguồn, kiểm thử hay file này.
- Xong một bước thì cập nhật mục 12.
