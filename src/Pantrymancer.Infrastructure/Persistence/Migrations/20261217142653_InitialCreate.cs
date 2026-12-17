using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Pantrymancer.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cuisines",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    ParentCuisineId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cuisines", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Cuisines_Cuisines_ParentCuisineId",
                        column: x => x.ParentCuisineId,
                        principalTable: "Cuisines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Ingredients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Category = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    DefaultShelfLifeDays = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Ingredients", x => x.Id);
                    table.CheckConstraint("CK_Ingredients_DefaultShelfLifeDays_Positive", "DefaultShelfLifeDays IS NULL OR DefaultShelfLifeDays > 0");
                });

            migrationBuilder.CreateTable(
                name: "Dishes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Name = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "TEXT", maxLength: 1000, nullable: true),
                    CuisineId = table.Column<int>(type: "INTEGER", nullable: true),
                    ParentDishId = table.Column<int>(type: "INTEGER", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Dishes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Dishes_Cuisines_CuisineId",
                        column: x => x.CuisineId,
                        principalTable: "Cuisines",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Dishes_Dishes_ParentDishId",
                        column: x => x.ParentDishId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "PantryItems",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    OwnerId = table.Column<string>(type: "TEXT", maxLength: 450, nullable: true),
                    IngredientId = table.Column<int>(type: "INTEGER", nullable: false),
                    AddedOn = table.Column<DateOnly>(type: "TEXT", nullable: false),
                    ExpiresOn = table.Column<DateOnly>(type: "TEXT", nullable: true),
                    Notes = table.Column<string>(type: "TEXT", maxLength: 500, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PantryItems", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PantryItems_Ingredients_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "Ingredients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DishComponents",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    DishId = table.Column<int>(type: "INTEGER", nullable: false),
                    IngredientId = table.Column<int>(type: "INTEGER", nullable: true),
                    ComponentDishId = table.Column<int>(type: "INTEGER", nullable: true),
                    IsOptional = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DishComponents", x => x.Id);
                    table.CheckConstraint("CK_DishComponents_ExactlyOneTarget", "(IngredientId IS NULL) <> (ComponentDishId IS NULL)");
                    table.CheckConstraint("CK_DishComponents_NotSelf", "ComponentDishId IS NULL OR ComponentDishId <> DishId");
                    table.ForeignKey(
                        name: "FK_DishComponents_Dishes_ComponentDishId",
                        column: x => x.ComponentDishId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DishComponents_Dishes_DishId",
                        column: x => x.DishId,
                        principalTable: "Dishes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DishComponents_Ingredients_IngredientId",
                        column: x => x.IngredientId,
                        principalTable: "Ingredients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Cuisines",
                columns: new[] { "Id", "Name", "ParentCuisineId" },
                values: new object[,]
                {
                    { 1, "American", null },
                    { 5, "Mexican", null },
                    { 6, "East Asian", null }
                });

            migrationBuilder.InsertData(
                table: "Ingredients",
                columns: new[] { "Id", "Category", "DefaultShelfLifeDays", "Name" },
                values: new object[,]
                {
                    { 1, "Produce", 4, "Avocado" },
                    { 2, "Produce", 21, "Lime" },
                    { 3, "Produce", 30, "Onion" },
                    { 4, "Produce", 7, "Tomato" },
                    { 5, "Produce", 7, "Cilantro" },
                    { 6, "Grain", 14, "Corn Tortillas" },
                    { 7, "Meat", 2, "Ground Beef" },
                    { 8, "Grain", 7, "Hamburger Buns" },
                    { 9, "Produce", 7, "Lettuce" },
                    { 10, "Grain", null, "Rice" },
                    { 11, "Meat", 14, "Andouille Sausage" },
                    { 12, "Seafood", 2, "Shrimp" },
                    { 13, "Produce", 5, "Okra" },
                    { 14, "Produce", 7, "Bell Pepper" },
                    { 15, "Produce", 14, "Celery" },
                    { 16, "Baking", null, "All-Purpose Flour" },
                    { 17, "Canned", null, "Canned Tomatoes" },
                    { 18, "Condiment", 60, "Kimchi" },
                    { 19, "Condiment", null, "Gochujang" },
                    { 20, "Dairy", 28, "Egg" },
                    { 21, "Spice", null, "Salt" }
                });

            migrationBuilder.InsertData(
                table: "Cuisines",
                columns: new[] { "Id", "Name", "ParentCuisineId" },
                values: new object[,]
                {
                    { 2, "Southern", 1 },
                    { 7, "Korean", 6 },
                    { 8, "Japanese", 6 }
                });

            migrationBuilder.InsertData(
                table: "Dishes",
                columns: new[] { "Id", "CuisineId", "Description", "Name", "ParentDishId" },
                values: new object[,]
                {
                    { 1, 5, "Mashed avocado dip. Also used as a component of tacos.", "Guacamole", null },
                    { 2, 5, "Shows a dish that uses another dish (guacamole) as an ingredient.", "Beef Tacos", null },
                    { 3, 1, "Shows optional ingredients (lettuce, tomato).", "Hamburger", null }
                });

            migrationBuilder.InsertData(
                table: "Cuisines",
                columns: new[] { "Id", "Name", "ParentCuisineId" },
                values: new object[,]
                {
                    { 3, "Creole", 2 },
                    { 4, "Cajun", 2 }
                });

            migrationBuilder.InsertData(
                table: "DishComponents",
                columns: new[] { "Id", "ComponentDishId", "DishId", "IngredientId", "IsOptional" },
                values: new object[,]
                {
                    { 1, null, 1, 1, false },
                    { 2, null, 1, 2, false },
                    { 3, null, 1, 3, false },
                    { 4, null, 1, 21, false },
                    { 5, null, 1, 5, true },
                    { 6, null, 1, 4, true },
                    { 7, null, 2, 6, false },
                    { 8, null, 2, 7, false },
                    { 9, null, 2, 3, false },
                    { 10, 1, 2, null, false },
                    { 11, null, 2, 9, true },
                    { 12, null, 3, 8, false },
                    { 13, null, 3, 7, false },
                    { 14, null, 3, 9, true },
                    { 15, null, 3, 4, true }
                });

            migrationBuilder.InsertData(
                table: "Dishes",
                columns: new[] { "Id", "CuisineId", "Description", "Name", "ParentDishId" },
                values: new object[,]
                {
                    { 4, 2, "Parent dish for regional variants.", "Gumbo", null },
                    { 7, 7, null, "Kimchi Fried Rice", null }
                });

            migrationBuilder.InsertData(
                table: "DishComponents",
                columns: new[] { "Id", "ComponentDishId", "DishId", "IngredientId", "IsOptional" },
                values: new object[,]
                {
                    { 32, null, 7, 10, false },
                    { 33, null, 7, 18, false },
                    { 34, null, 7, 20, false },
                    { 35, null, 7, 19, true }
                });

            migrationBuilder.InsertData(
                table: "Dishes",
                columns: new[] { "Id", "CuisineId", "Description", "Name", "ParentDishId" },
                values: new object[,]
                {
                    { 5, 3, "New Orleans style, with tomatoes and seafood.", "Creole Gumbo", 4 },
                    { 6, 4, "Country style, dark roux, no tomatoes.", "Cajun Gumbo", 4 }
                });

            migrationBuilder.InsertData(
                table: "DishComponents",
                columns: new[] { "Id", "ComponentDishId", "DishId", "IngredientId", "IsOptional" },
                values: new object[,]
                {
                    { 16, null, 5, 16, false },
                    { 17, null, 5, 13, false },
                    { 18, null, 5, 3, false },
                    { 19, null, 5, 14, false },
                    { 20, null, 5, 15, false },
                    { 21, null, 5, 11, false },
                    { 22, null, 5, 12, false },
                    { 23, null, 5, 17, false },
                    { 24, null, 5, 10, false },
                    { 25, null, 6, 16, false },
                    { 26, null, 6, 3, false },
                    { 27, null, 6, 14, false },
                    { 28, null, 6, 15, false },
                    { 29, null, 6, 11, false },
                    { 30, null, 6, 10, false },
                    { 31, null, 6, 13, true }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cuisines_Name",
                table: "Cuisines",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cuisines_ParentCuisineId",
                table: "Cuisines",
                column: "ParentCuisineId");

            migrationBuilder.CreateIndex(
                name: "IX_DishComponents_ComponentDishId",
                table: "DishComponents",
                column: "ComponentDishId");

            migrationBuilder.CreateIndex(
                name: "IX_DishComponents_DishId_ComponentDishId",
                table: "DishComponents",
                columns: new[] { "DishId", "ComponentDishId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DishComponents_DishId_IngredientId",
                table: "DishComponents",
                columns: new[] { "DishId", "IngredientId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DishComponents_IngredientId",
                table: "DishComponents",
                column: "IngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_CuisineId",
                table: "Dishes",
                column: "CuisineId");

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_Name",
                table: "Dishes",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Dishes_ParentDishId",
                table: "Dishes",
                column: "ParentDishId");

            migrationBuilder.CreateIndex(
                name: "IX_Ingredients_Name",
                table: "Ingredients",
                column: "Name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PantryItems_ExpiresOn",
                table: "PantryItems",
                column: "ExpiresOn");

            migrationBuilder.CreateIndex(
                name: "IX_PantryItems_IngredientId",
                table: "PantryItems",
                column: "IngredientId");

            migrationBuilder.CreateIndex(
                name: "IX_PantryItems_OwnerId",
                table: "PantryItems",
                column: "OwnerId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DishComponents");

            migrationBuilder.DropTable(
                name: "PantryItems");

            migrationBuilder.DropTable(
                name: "Dishes");

            migrationBuilder.DropTable(
                name: "Ingredients");

            migrationBuilder.DropTable(
                name: "Cuisines");
        }
    }
}
