using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShiftTally.Data.Migrations
{
    /// <inheritdoc />
    public partial class CreateSetupAndPlanTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "factories",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    time_zone = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    slow_threshold_percent = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_factories", x => x.id);
                    table.CheckConstraint("ck_factories_slow_threshold_percent", "slow_threshold_percent between 1 and 100");
                });

            migrationBuilder.CreateTable(
                name: "defect_types",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_defect_types", x => x.id);
                    table.ForeignKey(
                        name: "fk_defect_types_factory",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    qr_token = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_lines", x => x.id);
                    table.UniqueConstraint("ux_lines_factory", x => new { x.factory_id, x.id });
                    table.ForeignKey(
                        name: "fk_lines_factory",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "products",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    name = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_products", x => x.id);
                    table.UniqueConstraint("ux_products_factory", x => new { x.factory_id, x.id });
                    table.ForeignKey(
                        name: "fk_products_factory",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "shifts",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_shifts", x => x.id);
                    table.UniqueConstraint("ux_shifts_factory", x => new { x.factory_id, x.id });
                    table.ForeignKey(
                        name: "fk_shifts_factory",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "slow_reasons",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    sort_order = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_slow_reasons", x => x.id);
                    table.ForeignKey(
                        name: "fk_slow_reasons_factory",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "production_plans",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    line_id = table.Column<Guid>(type: "uuid", nullable: false),
                    production_date = table.Column<DateOnly>(type: "date", nullable: false),
                    shift_id = table.Column<Guid>(type: "uuid", nullable: false),
                    product_id = table.Column<Guid>(type: "uuid", nullable: false),
                    version = table.Column<int>(type: "integer", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_production_plans", x => x.id);
                    table.UniqueConstraint("ux_production_plans_factory", x => new { x.factory_id, x.id });
                    table.ForeignKey(
                        name: "fk_production_plans_factory",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_production_plans_line",
                        columns: x => new { x.factory_id, x.line_id },
                        principalTable: "lines",
                        principalColumns: new[] { "factory_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_production_plans_product",
                        columns: x => new { x.factory_id, x.product_id },
                        principalTable: "products",
                        principalColumns: new[] { "factory_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_production_plans_shift",
                        columns: x => new { x.factory_id, x.shift_id },
                        principalTable: "shifts",
                        principalColumns: new[] { "factory_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "time_slots",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    shift_id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    break_minutes = table.Column<int>(type: "integer", nullable: false),
                    day_offset = table.Column<int>(type: "integer", nullable: false),
                    end_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    start_time = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_time_slots", x => x.id);
                    table.UniqueConstraint("ux_time_slots_factory", x => new { x.factory_id, x.id });
                    table.CheckConstraint("ck_time_slots_break_minutes", "break_minutes >= 0");
                    table.CheckConstraint("ck_time_slots_day_offset", "day_offset in (0, 1)");
                    table.ForeignKey(
                        name: "fk_time_slots_factory",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_time_slots_shift",
                        columns: x => new { x.factory_id, x.shift_id },
                        principalTable: "shifts",
                        principalColumns: new[] { "factory_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "slot_targets",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    plan_id = table.Column<Guid>(type: "uuid", nullable: false),
                    time_slot_id = table.Column<Guid>(type: "uuid", nullable: false),
                    target_quantity = table.Column<int>(type: "integer", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_slot_targets", x => x.id);
                    table.CheckConstraint("ck_slot_targets_target_quantity", "target_quantity >= 0");
                    table.ForeignKey(
                        name: "fk_slot_targets_factory",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_slot_targets_plan",
                        columns: x => new { x.factory_id, x.plan_id },
                        principalTable: "production_plans",
                        principalColumns: new[] { "factory_id", "id" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "fk_slot_targets_time_slot",
                        columns: x => new { x.factory_id, x.time_slot_id },
                        principalTable: "time_slots",
                        principalColumns: new[] { "factory_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ux_defect_types_name",
                table: "defect_types",
                columns: new[] { "factory_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_lines_name",
                table: "lines",
                columns: new[] { "factory_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_lines_qr_token",
                table: "lines",
                column: "qr_token",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_production_plans_date",
                table: "production_plans",
                columns: new[] { "factory_id", "production_date" });

            migrationBuilder.CreateIndex(
                name: "ix_production_plans_product",
                table: "production_plans",
                columns: new[] { "factory_id", "product_id" });

            migrationBuilder.CreateIndex(
                name: "ix_production_plans_shift",
                table: "production_plans",
                columns: new[] { "factory_id", "shift_id" });

            migrationBuilder.CreateIndex(
                name: "ux_production_plans_line_shift",
                table: "production_plans",
                columns: new[] { "factory_id", "line_id", "production_date", "shift_id", "product_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_products_code",
                table: "products",
                columns: new[] { "factory_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_shifts_name",
                table: "shifts",
                columns: new[] { "factory_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_slot_targets_time_slot",
                table: "slot_targets",
                columns: new[] { "factory_id", "time_slot_id" });

            migrationBuilder.CreateIndex(
                name: "ux_slot_targets_slot",
                table: "slot_targets",
                columns: new[] { "factory_id", "plan_id", "time_slot_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_slow_reasons_name",
                table: "slow_reasons",
                columns: new[] { "factory_id", "name" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_time_slots_name",
                table: "time_slots",
                columns: new[] { "factory_id", "shift_id", "name" },
                unique: true,
                filter: "is_active");

            // Lớp tách dữ liệu thứ hai: PostgreSQL tự lọc theo xưởng, kể cả khi code quên lọc.
            migrationBuilder.Sql("grant usage on schema public to shifttally_app;");

            EnableFactoryIsolation(migrationBuilder, "factories", "id", "select");

            // R12: không cấp quyền delete, nên danh mục chỉ có thể ngừng dùng.
            foreach (var table in new[] { "lines", "shifts", "time_slots", "products", "slow_reasons", "defect_types" })
            {
                EnableFactoryIsolation(migrationBuilder, table, "factory_id", "select, insert, update");
            }

            foreach (var table in new[] { "production_plans", "slot_targets" })
            {
                EnableFactoryIsolation(migrationBuilder, table, "factory_id", "select, insert, update, delete");
            }
        }

        private static void EnableFactoryIsolation(
            MigrationBuilder migrationBuilder, string table, string factoryColumn, string permissions)
        {
            // Chưa đặt app.factory_id thì vế phải là null và không dòng nào khớp.
            const string CurrentFactory = "nullif(current_setting('app.factory_id', true), '')::uuid";

            migrationBuilder.Sql(
                $"""
                alter table {table} enable row level security;
                create policy rls_{table}_factory on {table}
                    using ({factoryColumn} = {CurrentFactory})
                    with check ({factoryColumn} = {CurrentFactory});
                grant {permissions} on {table} to shifttally_app;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "defect_types");

            migrationBuilder.DropTable(
                name: "slot_targets");

            migrationBuilder.DropTable(
                name: "slow_reasons");

            migrationBuilder.DropTable(
                name: "production_plans");

            migrationBuilder.DropTable(
                name: "time_slots");

            migrationBuilder.DropTable(
                name: "lines");

            migrationBuilder.DropTable(
                name: "products");

            migrationBuilder.DropTable(
                name: "shifts");

            migrationBuilder.DropTable(
                name: "factories");
        }
    }
}
