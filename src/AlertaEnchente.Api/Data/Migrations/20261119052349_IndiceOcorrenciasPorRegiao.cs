using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlertaEnchente.Api.Data.Migrations
{
    /// <inheritdoc />
    public partial class IndiceOcorrenciasPorRegiao : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ocorrencias_RegiaoId",
                table: "Ocorrencias");

            migrationBuilder.CreateIndex(
                name: "IX_Ocorrencias_RegiaoId_CriadoEm",
                table: "Ocorrencias",
                columns: new[] { "RegiaoId", "CriadoEm" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Ocorrencias_RegiaoId_CriadoEm",
                table: "Ocorrencias");

            migrationBuilder.CreateIndex(
                name: "IX_Ocorrencias_RegiaoId",
                table: "Ocorrencias",
                column: "RegiaoId");
        }
    }
}
