using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClothingStore.Migrations
{
    /// <inheritdoc />
    public partial class UpdateKorzinaKeys : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Korzina",
                table: "Korzina");

            migrationBuilder.DropIndex(
                name: "IX_Korzina_PolzovatelId",
                table: "Korzina");

            migrationBuilder.AlterColumn<int>(
                name: "PolzovatelId",
                table: "Korzina",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 0);

            migrationBuilder.AlterColumn<int>(
                name: "TovarId",
                table: "Korzina",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .Annotation("Relational:ColumnOrder", 1);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Korzina",
                table: "Korzina",
                columns: new[] { "PolzovatelId", "TovarId" });

            migrationBuilder.CreateIndex(
                name: "IX_Korzina_TovarId",
                table: "Korzina",
                column: "TovarId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Korzina",
                table: "Korzina");

            migrationBuilder.DropIndex(
                name: "IX_Korzina_TovarId",
                table: "Korzina");

            migrationBuilder.AlterColumn<int>(
                name: "TovarId",
                table: "Korzina",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 1);

            migrationBuilder.AlterColumn<int>(
                name: "PolzovatelId",
                table: "Korzina",
                type: "int",
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int")
                .OldAnnotation("Relational:ColumnOrder", 0);

            migrationBuilder.AddPrimaryKey(
                name: "PK_Korzina",
                table: "Korzina",
                columns: new[] { "TovarId", "PolzovatelId" });

            migrationBuilder.CreateIndex(
                name: "IX_Korzina_PolzovatelId",
                table: "Korzina",
                column: "PolzovatelId");
        }
    }
}
