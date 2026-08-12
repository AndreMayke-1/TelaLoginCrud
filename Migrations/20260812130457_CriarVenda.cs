using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TelaLoginCrud.Migrations
{
    /// <inheritdoc />
    public partial class CriarVenda : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Vendas",
                table: "Vendas");

            migrationBuilder.DropColumn(
                name: "NomeProd",
                table: "Vendas");

            migrationBuilder.RenameTable(
                name: "Vendas",
                newName: "vendas");

            migrationBuilder.RenameColumn(
                name: "Id",
                table: "vendas",
                newName: "IdVenda");

            migrationBuilder.AlterColumn<decimal>(
                name: "Preco",
                table: "vendas",
                type: "decimal(18,2)",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(10,2)",
                oldPrecision: 10,
                oldScale: 2);

            migrationBuilder.AddColumn<string>(
                name: "Produto",
                table: "vendas",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_vendas",
                table: "vendas",
                column: "IdVenda");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_vendas",
                table: "vendas");

            migrationBuilder.DropColumn(
                name: "Produto",
                table: "vendas");

            migrationBuilder.RenameTable(
                name: "vendas",
                newName: "Vendas");

            migrationBuilder.RenameColumn(
                name: "IdVenda",
                table: "Vendas",
                newName: "Id");

            migrationBuilder.AlterColumn<decimal>(
                name: "Preco",
                table: "Vendas",
                type: "decimal(10,2)",
                precision: 10,
                scale: 2,
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)");

            migrationBuilder.AddColumn<string>(
                name: "NomeProd",
                table: "Vendas",
                type: "nvarchar(150)",
                maxLength: 150,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Vendas",
                table: "Vendas",
                column: "Id");
        }
    }
}
