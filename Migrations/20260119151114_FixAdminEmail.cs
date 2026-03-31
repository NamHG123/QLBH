using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASM_FOOD.Migrations
{
    /// <inheritdoc />
    public partial class FixAdminEmail : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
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

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 1,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 18, 50, 27, 496, DateTimeKind.Local).AddTicks(6897), new DateTime(2026, 4, 19, 18, 50, 27, 500, DateTimeKind.Local).AddTicks(3974) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 2,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 18, 50, 27, 500, DateTimeKind.Local).AddTicks(5001), new DateTime(2026, 3, 20, 18, 50, 27, 500, DateTimeKind.Local).AddTicks(5005) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 3,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 18, 50, 27, 500, DateTimeKind.Local).AddTicks(5011), new DateTime(2026, 5, 19, 18, 50, 27, 500, DateTimeKind.Local).AddTicks(5012) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 4,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 18, 50, 27, 500, DateTimeKind.Local).AddTicks(5014), new DateTime(2026, 2, 18, 18, 50, 27, 500, DateTimeKind.Local).AddTicks(5015) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 5,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 18, 50, 27, 500, DateTimeKind.Local).AddTicks(5017), new DateTime(2026, 4, 19, 18, 50, 27, 500, DateTimeKind.Local).AddTicks(5017) });
        }
    }
}
