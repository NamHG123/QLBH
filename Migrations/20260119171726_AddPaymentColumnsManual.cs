using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASM_FOOD.Migrations
{
    /// <inheritdoc />
    public partial class AddPaymentColumnsManual : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<DateTime>(
                name: "PaymentDate",
                table: "Orders",
                type: "datetime2",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "PaymentQRCode",
                table: "Orders",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "TransactionId",
                table: "Orders",
                type: "nvarchar(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 1,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 20, 0, 17, 25, 626, DateTimeKind.Local).AddTicks(8948), new DateTime(2026, 4, 20, 0, 17, 25, 629, DateTimeKind.Local).AddTicks(7086) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 2,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 20, 0, 17, 25, 629, DateTimeKind.Local).AddTicks(7902), new DateTime(2026, 3, 21, 0, 17, 25, 629, DateTimeKind.Local).AddTicks(7904) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 3,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 20, 0, 17, 25, 629, DateTimeKind.Local).AddTicks(7910), new DateTime(2026, 5, 20, 0, 17, 25, 629, DateTimeKind.Local).AddTicks(7910) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 4,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 20, 0, 17, 25, 629, DateTimeKind.Local).AddTicks(7913), new DateTime(2026, 2, 19, 0, 17, 25, 629, DateTimeKind.Local).AddTicks(7913) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 5,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 20, 0, 17, 25, 629, DateTimeKind.Local).AddTicks(7915), new DateTime(2026, 4, 20, 0, 17, 25, 629, DateTimeKind.Local).AddTicks(7916) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "PaymentDate",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "PaymentQRCode",
                table: "Orders");

            migrationBuilder.DropColumn(
                name: "TransactionId",
                table: "Orders");

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 1,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 22, 11, 13, 519, DateTimeKind.Local).AddTicks(449), new DateTime(2026, 4, 19, 22, 11, 13, 526, DateTimeKind.Local).AddTicks(1892) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 2,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 22, 11, 13, 526, DateTimeKind.Local).AddTicks(3198), new DateTime(2026, 3, 20, 22, 11, 13, 526, DateTimeKind.Local).AddTicks(3201) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 3,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 22, 11, 13, 526, DateTimeKind.Local).AddTicks(3209), new DateTime(2026, 5, 19, 22, 11, 13, 526, DateTimeKind.Local).AddTicks(3210) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 4,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 22, 11, 13, 526, DateTimeKind.Local).AddTicks(3213), new DateTime(2026, 2, 18, 22, 11, 13, 526, DateTimeKind.Local).AddTicks(3213) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 5,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 22, 11, 13, 526, DateTimeKind.Local).AddTicks(3216), new DateTime(2026, 4, 19, 22, 11, 13, 526, DateTimeKind.Local).AddTicks(3217) });
        }
    }
}
