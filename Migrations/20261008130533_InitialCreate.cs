using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tutorial.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", nullable: false),
                    Price = table.Column<decimal>(type: "TEXT", nullable: false),
                    Image = table.Column<string>(type: "TEXT", nullable: false),
                    CategoryId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "Name" },
                values: new object[,]
                {
                    { 1, "Fresh Meat" },
                    { 2, "Vegetables" },
                    { 3, "Fruit & Nut Gifts" },
                    { 4, "Fresh Berries" },
                    { 5, "Ocean Foods" },
                    { 6, "Butter & Eggs" },
                    { 7, "Fastfood" },
                    { 8, "Fresh Onion" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "CategoryId", "Image", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, "img/featured/feature-1.jpg", "Crab Pool Security", 30.00m },
                    { 2, 2, "img/featured/feature-2.jpg", "Crab Pool Security", 30.00m },
                    { 3, 3, "img/featured/feature-3.jpg", "Crab Pool Security", 30.00m },
                    { 4, 4, "img/featured/feature-4.jpg", "Crab Pool Security", 30.00m },
                    { 5, 1, "img/featured/feature-5.jpg", "Crab Pool Security", 30.00m },
                    { 6, 2, "img/featured/feature-6.jpg", "Crab Pool Security", 30.00m },
                    { 7, 3, "img/featured/feature-7.jpg", "Crab Pool Security", 30.00m },
                    { 8, 4, "img/featured/feature-8.jpg", "Crab Pool Security", 30.00m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
