using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KampusApi.Migrations
{
    /// <inheritdoc />
    public partial class EsyaKapandiEklendi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "AdSoyad",
                table: "Ogrenciler",
                newName: "TelefonNo");

            migrationBuilder.AddColumn<string>(
                name: "Ad",
                table: "Ogrenciler",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Soyad",
                table: "Ogrenciler",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AlterColumn<string>(
                name: "OgrenciNo",
                table: "Esyalar",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "EsyaAdi",
                table: "Esyalar",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Esyalar",
                type: "TEXT",
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "TEXT",
                oldNullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GizliAciklama",
                table: "Esyalar",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "GizliFotoUrl",
                table: "Esyalar",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "Kapandi",
                table: "Esyalar",
                type: "INTEGER",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AddColumn<string>(
                name: "Konum",
                table: "Esyalar",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateTable(
                name: "Talepler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    EsyaId = table.Column<int>(type: "INTEGER", nullable: false),
                    TalepEdenOgrenciNo = table.Column<string>(type: "TEXT", nullable: false),
                    TalepAciklama = table.Column<string>(type: "TEXT", nullable: false),
                    TalepFotoUrl = table.Column<string>(type: "TEXT", nullable: true),
                    Durum = table.Column<int>(type: "INTEGER", nullable: false),
                    Tarih = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Talepler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Talepler_Esyalar_EsyaId",
                        column: x => x.EsyaId,
                        principalTable: "Esyalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Talepler_EsyaId",
                table: "Talepler",
                column: "EsyaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Talepler");

            migrationBuilder.DropColumn(
                name: "Ad",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "Soyad",
                table: "Ogrenciler");

            migrationBuilder.DropColumn(
                name: "GizliAciklama",
                table: "Esyalar");

            migrationBuilder.DropColumn(
                name: "GizliFotoUrl",
                table: "Esyalar");

            migrationBuilder.DropColumn(
                name: "Kapandi",
                table: "Esyalar");

            migrationBuilder.DropColumn(
                name: "Konum",
                table: "Esyalar");

            migrationBuilder.RenameColumn(
                name: "TelefonNo",
                table: "Ogrenciler",
                newName: "AdSoyad");

            migrationBuilder.AlterColumn<string>(
                name: "OgrenciNo",
                table: "Esyalar",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "EsyaAdi",
                table: "Esyalar",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");

            migrationBuilder.AlterColumn<string>(
                name: "Aciklama",
                table: "Esyalar",
                type: "TEXT",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "TEXT");
        }
    }
}
