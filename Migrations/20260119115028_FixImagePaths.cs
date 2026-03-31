using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASM_FOOD.Migrations
{
    /// <inheritdoc />
    public partial class FixImagePaths : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "ImageUrl",
                value: "~/images/Artboard_1_copy_19_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "ImageUrl",
                value: "~/images/Artboard_1_copy_20_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "ImageUrl",
                value: "~/images/Artboard_1_copy_21_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "ImageUrl",
                value: "~/images/Artboard_1_copy_22_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "ImageUrl",
                value: "~/images/Artboard_1_copy_23_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "ImageUrl",
                value: "~/images/Artboard_1_copy_24_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "ImageUrl",
                value: "~/images/Artboard_1_copy_19_180x.jpg");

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

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                column: "ImageUrl",
                value: "~/images/product-meat-1.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                column: "ImageUrl",
                value: "~/images/product-meat-2.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "ImageUrl",
                value: "~/images/product-meat-3.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "ImageUrl",
                value: "~/images/product-meat-4.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                column: "ImageUrl",
                value: "~/images/product-spice-1.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                column: "ImageUrl",
                value: "~/images/product-spice-2.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                column: "ImageUrl",
                value: "~/images/product-spice-3.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                column: "ImageUrl",
                value: "~/images/product-spice-4.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "ImageUrl",
                value: "~/images/product-fish-1.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                column: "ImageUrl",
                value: "~/images/product-fish-2.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                column: "ImageUrl",
                value: "~/images/product-fish-3.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_19_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_20_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_21_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_22_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_23_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_24_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_25_180x.jpg");

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 1,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 18, 36, 34, 458, DateTimeKind.Local).AddTicks(1744), new DateTime(2026, 4, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5121) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 2,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5907), new DateTime(2026, 3, 20, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5909) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 3,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5915), new DateTime(2026, 5, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5916) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 4,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5918), new DateTime(2026, 2, 18, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5918) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 5,
                columns: new[] { "ValidFrom", "ValidTo" },
                values: new object[] { new DateTime(2026, 1, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5920), new DateTime(2026, 4, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5921) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                column: "ImageUrl",
                value: "~/product-meat-1.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                column: "ImageUrl",
                value: "~/product-meat-2.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "ImageUrl",
                value: "~/product-meat-3.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "ImageUrl",
                value: "~/product-meat-4.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                column: "ImageUrl",
                value: "~/images/product-spices-1.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                column: "ImageUrl",
                value: "~/images/product-spices-2.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                column: "ImageUrl",
                value: "~/images/product-spices-3.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                column: "ImageUrl",
                value: "~/images/product-spices-4.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "ImageUrl",
                value: "~/images/product-seafood-1.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                column: "ImageUrl",
                value: "~/images/product-seafood-2.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                column: "ImageUrl",
                value: "~/images/product-seafood-3.jpg");
        }
    }
}
