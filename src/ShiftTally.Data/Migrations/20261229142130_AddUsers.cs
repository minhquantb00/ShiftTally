using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ShiftTally.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddUsers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    role = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    login_name = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    secret_hash = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    failed_attempts = table.Column<int>(type: "integer", nullable: false),
                    locked_until = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    session_version = table.Column<int>(type: "integer", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_users", x => x.id);
                    table.UniqueConstraint("ux_users_factory", x => new { x.factory_id, x.id });
                    table.CheckConstraint("ck_users_login_name", "(role in ('Supervisor', 'FactoryManager')) = (login_name is not null)");
                    table.CheckConstraint("ck_users_role", "role in ('TeamLeader', 'QualityController', 'Supervisor', 'FactoryManager')");
                    table.ForeignKey(
                        name: "fk_users_factory",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "user_lines",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    user_id = table.Column<Guid>(type: "uuid", nullable: false),
                    line_id = table.Column<Guid>(type: "uuid", nullable: false),
                    factory_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_user_lines", x => x.id);
                    table.ForeignKey(
                        name: "fk_user_lines_factory",
                        column: x => x.factory_id,
                        principalTable: "factories",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_lines_line",
                        columns: x => new { x.factory_id, x.line_id },
                        principalTable: "lines",
                        principalColumns: new[] { "factory_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "fk_user_lines_user",
                        columns: x => new { x.factory_id, x.user_id },
                        principalTable: "users",
                        principalColumns: new[] { "factory_id", "id" },
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "ix_user_lines_line",
                table: "user_lines",
                columns: new[] { "factory_id", "line_id" });

            migrationBuilder.CreateIndex(
                name: "ux_user_lines_line",
                table: "user_lines",
                columns: new[] { "factory_id", "user_id", "line_id" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ux_users_login_name",
                table: "users",
                column: "login_name",
                unique: true);

            foreach (var (table, permissions) in new[]
                     {
                         ("users", "select, insert, update"),
                         ("user_lines", "select, insert, delete")
                     })
            {
                migrationBuilder.Sql(
                    $"""
                    alter table {table} enable row level security;
                    create policy rls_{table}_factory on {table}
                        using (factory_id = nullif(current_setting('app.factory_id', true), '')::uuid)
                        with check (factory_id = nullif(current_setting('app.factory_id', true), '')::uuid);
                    grant {permissions} on {table} to shifttally_app;
                    """);
            }

            // Trước khi đăng nhập chưa biết xưởng nên RLS chặn hết. Hai hàm này chạy bằng quyền chủ bảng,
            // chỉ trả về mã định danh, và cố định search_path để không bị trỏ sang bảng giả.
            migrationBuilder.Sql(
                """
                create function resolve_line_by_qr(token text)
                    returns table (factory_id uuid, line_id uuid)
                    language sql stable security definer
                    set search_path = public, pg_temp
                    as $$ select l.factory_id, l.id from lines as l where l.qr_token = token and l.is_active $$;

                create function resolve_user_by_login(login text)
                    returns table (factory_id uuid, user_id uuid)
                    language sql stable security definer
                    set search_path = public, pg_temp
                    as $$ select u.factory_id, u.id from users as u where u.login_name = login and u.is_active $$;

                revoke all on function resolve_line_by_qr(text), resolve_user_by_login(text) from public;
                grant execute on function resolve_line_by_qr(text), resolve_user_by_login(text) to shifttally_app;
                """);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("drop function resolve_line_by_qr(text), resolve_user_by_login(text);");

            migrationBuilder.DropTable(
                name: "user_lines");

            migrationBuilder.DropTable(
                name: "users");
        }
    }
}
