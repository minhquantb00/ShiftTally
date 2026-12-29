# Quy tắc đặt tên

## 1. Nguyên tắc chung

- Tên trong code, database, API, commit: **tiếng Anh**. Chữ trên màn hình, tài liệu, chú thích: **tiếng Việt có dấu**.
- Khái niệm nghiệp vụ dùng đúng tên trong [04-glossary.md](../01-business-overview/04-glossary.md). Không tự đặt từ khác như `Workshop` hay `ProductionLine`.
- Không viết tắt, trừ `Id`, `Qr`, `Pin`, `Url`, `Api`.
- Không dùng tiếng Việt không dấu: `OutputEntry`, không phải `SanLuong`.
- Tên nói rõ nghĩa và đơn vị: `breakMinutes`, `thresholdPercent`.

## 2. C#

| Loại | Kiểu | Đúng | Sai |
|---|---|---|---|
| Class, record, enum | PascalCase, danh từ số ít | `OutputEntry` | `OutputEntries` |
| Interface | `I` + PascalCase | `IReportExporter` | `ReportExporterInterface` |
| Hàm | PascalCase, bắt đầu bằng động từ | `CalculateSlotTargets` | `SlotTargets` |
| Hàm bất đồng bộ | Thêm `Async` | `SaveEntryAsync` | `SaveEntry` |
| Property, hằng số | PascalCase | `ProductionDate`, `MaxPinAttempts` | `MAX_PIN_ATTEMPTS` |
| Biến, tham số | camelCase | `slotTarget` | `st` |
| Field private | `_camelCase` | `_dbContext` | `m_dbContext` |
| Giá trị đúng/sai | Bắt đầu `Is`, `Has`, `Can`, `Requires` | `IsActive` | `Active` |
| Tập hợp | Số nhiều | `lines` | `lineList` |
| Giá trị enum | PascalCase, số ít | `UserRole.TeamLeader` | `TEAM_LEADER` |

Hậu tố dùng thống nhất:

| Hậu tố | Dùng cho | Ví dụ |
|---|---|---|
| `Request`, `Response` | Dữ liệu vào và ra của API | `SaveOutputEntryRequest` |
| `Configuration` | Cấu hình bảng EF Core | `OutputEntryConfiguration` |
| `Endpoints` | Nhóm API của một chức năng | `OutputEntryEndpoints` |
| `Tests` | Class kiểm thử | `SlowRuleTests` |

Không dùng tên chung chung như `Helper`, `Utils`, `Manager`, `Common`. Riêng vai trò `FactoryManager` là thuật ngữ nghiệp vụ.

## 3. File và thư mục

- Mỗi file C# chứa một kiểu public, tên file trùng tên kiểu.
- Chia thư mục theo **chức năng**, không theo loại class. **[Đề xuất]**

```
src/ShiftTally.Core/Output/OutputEntry.cs
src/ShiftTally.Data/Configurations/OutputEntryConfiguration.cs
src/ShiftTally.Web/Features/Output/OutputEntryEndpoints.cs
src/ShiftTally.Web/wwwroot/js/output-entry.js
test/ShiftTally.Tests/Output/SlowRuleTests.cs
```

- Namespace theo thư mục: `ShiftTally.Core.Output`.
- File JavaScript, CSS, tài liệu: kebab-case, ví dụ `offline-queue.js`. Ngoại lệ: `README.md`, `CLAUDE.md` và mã `DD-04-...`.

## 4. PostgreSQL

| Loại | Quy tắc | Ví dụ |
|---|---|---|
| Bảng | snake_case, số nhiều | `output_entries` |
| Cột | snake_case, số ít | `production_date` |
| Khóa chính | `id` | `id` |
| Cột khóa ngoại | tên số ít + `_id` | `line_id` |
| Đúng/sai | `is_`, `has_` | `is_active` |
| Thời điểm | đuôi `_at`, kiểu `timestamptz` | `received_at` |
| Ngày | đuôi `_date`, kiểu `date` | `production_date` |
| Người thực hiện | đuôi `_by` | `entered_by` |
| Tên khóa chính | `pk_<bảng>` | `pk_lines` |
| Tên khóa ngoại | `fk_<bảng>_<bảng đích số ít>` | `fk_output_entries_line` |
| Tên khóa duy nhất | `ux_<bảng>_<ý nghĩa>` | `ux_output_entries_slot` |
| Index thường | `ix_<bảng>_<cột>` | `ix_output_entries_date` |
| Ràng buộc kiểm tra | `ck_<bảng>_<ý nghĩa>` | `ck_output_entries_quantity` |
| Chính sách RLS | `rls_<bảng>_factory` | `rls_lines_factory` |

Tên ràng buộc phải đặt rõ ràng, vì code dựa vào tên này để biết lỗi trùng nào đã xảy ra.

`ShiftTallyDbContext` tự đổi tên cột sang snake_case. Tên bảng, khóa, index và ràng buộc thì khai báo rõ trong từng file `Configuration`.

## 5. API

| Loại | Quy tắc | Ví dụ |
|---|---|---|
| Đường dẫn | `/api/` + danh từ số nhiều, kebab-case | `/api/output-entries` |
| Tham số đường dẫn | camelCase | `/api/lines/{lineId}` |
| Thuộc tính JSON, query | camelCase | `productionDate` |
| Việc không phải thêm, đọc, sửa, xóa | Danh từ con với `POST` | `/api/output-entries/{id}/corrections` |
| Mã lỗi | UPPER_SNAKE_CASE | `SLOW_REASON_REQUIRED` |

Mã lỗi đã dùng thì không đổi tên và không dùng lại cho nghĩa khác.

## 6. JavaScript và CSS

| Loại | Kiểu | Ví dụ |
|---|---|---|
| Biến, hàm | camelCase | `sendPendingEntries` |
| Class | PascalCase | `OfflineQueue` |
| Hằng số toàn file | UPPER_SNAKE_CASE | `RETRY_DELAY_MS` |
| Class CSS, `id` HTML | kebab-case | `save-button` |

## 7. Kiểm thử

`<Đối tượng>_<điều kiện>_<kết quả>`; kiểm thử quy tắc thì bắt đầu bằng mã quy tắc.

```csharp
R07_quantity_equal_to_threshold_does_not_require_reason
Save_entry_sent_twice_creates_one_row
```

Kiểm thử ứng với một dòng trong Detail Design thì gắn mã: `[Trait("TC", "DD-04-TC03")]`.

## 8. Migration

PascalCase, nói rõ thay đổi: `CreateFactorySetupTables`, `AddVersionToOutputEntries`. Không dùng `Update1` hay `Fix`.

## 9. Git

- Nhánh: `feature/dd-04-output-entry`, `fix/duplicate-entry`.
- Commit: tiếng Anh, bắt đầu bằng động từ nguyên thể, dòng đầu không quá 72 ký tự. Có mã DD nếu liên quan: `DD-04: Reject entry without slow reason`.
- Một commit là một thay đổi có thể giải thích bằng một câu.
