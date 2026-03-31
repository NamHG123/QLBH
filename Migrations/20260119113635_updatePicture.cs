using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ASM_FOOD.Migrations
{
    /// <inheritdoc />
    public partial class updatePicture : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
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
                columns: new[] { "ImageUrl", "ValidFrom", "ValidTo" },
                values: new object[] { "~/images/product-combo-1.jpg", new DateTime(2026, 1, 19, 18, 36, 34, 458, DateTimeKind.Local).AddTicks(1744), new DateTime(2026, 4, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5121) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 2,
                columns: new[] { "ImageUrl", "ValidFrom", "ValidTo" },
                values: new object[] { "~/images/product-combo-2.jpg", new DateTime(2026, 1, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5907), new DateTime(2026, 3, 20, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5909) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 3,
                columns: new[] { "ImageUrl", "ValidFrom", "ValidTo" },
                values: new object[] { "~/images/product-combo-3.jpg", new DateTime(2026, 1, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5915), new DateTime(2026, 5, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5916) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 4,
                columns: new[] { "ImageUrl", "ValidFrom", "ValidTo" },
                values: new object[] { "~/images/product-combo-4.jpg", new DateTime(2026, 1, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5918), new DateTime(2026, 2, 18, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5918) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 5,
                columns: new[] { "ImageUrl", "ValidFrom", "ValidTo" },
                values: new object[] { "~/images/product-combo-5.jpg", new DateTime(2026, 1, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5920), new DateTime(2026, 4, 19, 18, 36, 34, 459, DateTimeKind.Local).AddTicks(5921) });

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

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                column: "ImageUrl",
                value: "~/images/product-drink-1.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                column: "ImageUrl",
                value: "~/images/product-drink-2.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                column: "ImageUrl",
                value: "~/images/product-drink-3.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                column: "ImageUrl",
                value: "~/images/product-drink-4.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                column: "ImageUrl",
                value: "~/images/product-snack-1.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                column: "ImageUrl",
                value: "~/images/product-snack-2.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                column: "ImageUrl",
                value: "~/images/product-snack-3.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                column: "ImageUrl",
                value: "~/images/product-dryfood-1.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                column: "ImageUrl",
                value: "~/images/product-dryfood-2.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                column: "ImageUrl",
                value: "~/images/product-dryfood-3.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                column: "ImageUrl",
                value: "~/images/product-vegetable-1.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                column: "ImageUrl",
                value: "~/images/product-vegetable-2.jpg");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                column: "ImageUrl",
                value: "~/images/product-vegetable-3.jpg");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 1,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_19_180x.png");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 2,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_20_180x.png");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 3,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_21_180x.avif");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 4,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_22_180x.avif");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 5,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_23_180x.avif");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 6,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_24_180x.avif");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "CategoryId",
                keyValue: 7,
                column: "ImageUrl",
                value: "./images/Artboard_1_copy_25_180x.avif");

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 1,
                columns: new[] { "ImageUrl", "ValidFrom", "ValidTo" },
                values: new object[] { "~/images/product-combo-1", new DateTime(2026, 1, 19, 18, 24, 29, 496, DateTimeKind.Local).AddTicks(9054), new DateTime(2026, 4, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(5906) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 2,
                columns: new[] { "ImageUrl", "ValidFrom", "ValidTo" },
                values: new object[] { "~/images/product-combo-2", new DateTime(2026, 1, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7374), new DateTime(2026, 3, 20, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7380) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 3,
                columns: new[] { "ImageUrl", "ValidFrom", "ValidTo" },
                values: new object[] { "~/images/product-combo-3", new DateTime(2026, 1, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7394), new DateTime(2026, 5, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7395) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 4,
                columns: new[] { "ImageUrl", "ValidFrom", "ValidTo" },
                values: new object[] { "~/images/product-combo-4", new DateTime(2026, 1, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7398), new DateTime(2026, 2, 18, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7399) });

            migrationBuilder.UpdateData(
                table: "Combos",
                keyColumn: "ComboId",
                keyValue: 5,
                columns: new[] { "ImageUrl", "ValidFrom", "ValidTo" },
                values: new object[] { "~/images/product-combo-5", new DateTime(2026, 1, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7402), new DateTime(2026, 4, 19, 18, 24, 29, 499, DateTimeKind.Local).AddTicks(7403) });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 1,
                column: "ImageUrl",
                value: "~/product-meat-1");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 2,
                column: "ImageUrl",
                value: "~/images/product-meat-2");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 3,
                column: "ImageUrl",
                value: "~/images/product-meat-3");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 4,
                column: "ImageUrl",
                value: "~/images/product-meat-4");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 5,
                column: "ImageUrl",
                value: "~/images/product-spices-1");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 6,
                column: "ImageUrl",
                value: "~/images/product-spices-2");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 7,
                column: "ImageUrl",
                value: "~/images/product-spices-3");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 8,
                column: "ImageUrl",
                value: "~/images/product-spices-4");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 9,
                column: "ImageUrl",
                value: "~/images/product-seafood-1");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 10,
                column: "ImageUrl",
                value: "~/images/product-seafood-2");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 11,
                column: "ImageUrl",
                value: "~/images/product-seafood-3");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 12,
                column: "ImageUrl",
                value: "~/images/product-drink-1");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 13,
                column: "ImageUrl",
                value: "~/images/product-drink-2");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 14,
                column: "ImageUrl",
                value: "~/images/product-drink-3");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 15,
                column: "ImageUrl",
                value: "~/images/product-drink-4");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 16,
                column: "ImageUrl",
                value: "~/images/product-snack-1");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 17,
                column: "ImageUrl",
                value: "~/images/product-snack-2");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 18,
                column: "ImageUrl",
                value: "~/images/product-snack-3");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 19,
                column: "ImageUrl",
                value: "~/images/product-dryfood-1");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 20,
                column: "ImageUrl",
                value: "~/images/product-dryfood-2");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 21,
                column: "ImageUrl",
                value: "~/images/product-dryfood-3");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 22,
                column: "ImageUrl",
                value: "~/images/product-vegetable-1");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 23,
                column: "ImageUrl",
                value: "~/images/product-vegetable-2");

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "ProductId",
                keyValue: 24,
                column: "ImageUrl",
                value: "~/images/product-vegetable-3");
        }
    }
}
