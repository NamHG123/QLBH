using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASM_FOOD.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentMethodToOrder : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "PaymentMethod",
                table: "Orders",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 1,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 18, 17, 35, 18, 411, DateTimeKind.Local).AddTicks(9650), new DateTime(2026, 4, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(4651) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 2,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5712), new DateTime(2026, 3, 19, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5716) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 3,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5723), new DateTime(2026, 5, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5723) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 4,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5725), new DateTime(2026, 2, 17, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5726) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 5,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5728), new DateTime(2026, 4, 18, 17, 35, 18, 413, DateTimeKind.Local).AddTicks(5728) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentMethod",
                table: "Orders");

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 1,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 17, 22, 47, 30, 853, DateTimeKind.Local).AddTicks(4762), new DateTime(2026, 4, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(4856) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 2,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6309), new DateTime(2026, 3, 18, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6314) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 3,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6324), new DateTime(2026, 5, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6325) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 4,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6328), new DateTime(2026, 2, 16, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6329) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 5,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6332), new DateTime(2026, 4, 17, 22, 47, 30, 856, DateTimeKind.Local).AddTicks(6333) });
        }
    }
}
