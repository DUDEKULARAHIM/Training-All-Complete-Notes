using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EFPurchaseOrderLibrary.Migrations
{
    /// <inheritdoc />
    public partial class Initial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Item",
                columns: table => new
                {
                    ItemCode = table.Column<string>(type: "CHAR(3)", nullable: false),
                    ItemDescription = table.Column<string>(type: "VARCHAR(30)", nullable: false),
                    ItemRate = table.Column<decimal>(type: "MONEY", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Item", x => x.ItemCode);
                });

            migrationBuilder.CreateTable(
                name: "Supplier",
                columns: table => new
                {
                    SuplNo = table.Column<string>(type: "CHAR(3)", nullable: false),
                    SuplName = table.Column<string>(type: "VARCHAR(30)", nullable: false),
                    SuplAddress = table.Column<string>(type: "VARCHAR(50)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Supplier", x => x.SuplNo);
                });

            migrationBuilder.CreateTable(
                name: "POMaster",
                columns: table => new
                {
                    PONo = table.Column<string>(type: "CHAR(4)", nullable: false),
                    PODate = table.Column<DateTime>(type: "DATETIME", nullable: false),
                    SuplNo = table.Column<string>(type: "CHAR(3)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_POMaster", x => x.PONo);
                    table.ForeignKey(
                        name: "FK_POMaster_Supplier_SuplNo",
                        column: x => x.SuplNo,
                        principalTable: "Supplier",
                        principalColumn: "SuplNo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PODetail",
                columns: table => new
                {
                    PONo = table.Column<string>(type: "CHAR(4)", nullable: false),
                    ItemCode = table.Column<string>(type: "CHAR(3)", nullable: false),
                    Quantity = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PODetail", x => new { x.PONo, x.ItemCode });
                    table.ForeignKey(
                        name: "FK_PODetail_Item_ItemCode",
                        column: x => x.ItemCode,
                        principalTable: "Item",
                        principalColumn: "ItemCode",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PODetail_POMaster_PONo",
                        column: x => x.PONo,
                        principalTable: "POMaster",
                        principalColumn: "PONo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PODetail_ItemCode",
                table: "PODetail",
                column: "ItemCode");

            migrationBuilder.CreateIndex(
                name: "IX_POMaster_SuplNo",
                table: "POMaster",
                column: "SuplNo");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PODetail");

            migrationBuilder.DropTable(
                name: "Item");

            migrationBuilder.DropTable(
                name: "POMaster");

            migrationBuilder.DropTable(
                name: "Supplier");
        }
    }
}
