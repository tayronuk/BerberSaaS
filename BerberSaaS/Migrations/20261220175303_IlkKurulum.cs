using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BerberSaaS.Migrations
{
    /// <inheritdoc />
    public partial class IlkKurulum : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Berberler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    BerberAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Adres = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IletisimTelefon = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    IletisimEposta = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HaritaKodu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ArkaplanGorselUrl = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    WhatsappNumarasi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BedavaKesimPuanBaraji = table.Column<int>(type: "int", nullable: false),
                    PuanKazanimi = table.Column<int>(type: "int", nullable: false),
                    AdminKullaniciAdi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AdminSifre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TemaRengi = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    TemaFontu = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    AcilisSaati = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KapanisSaati = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    KapaliGun = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HomePageHeroTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HomePageHeroTitleHighlight = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HomePageHeroDescription = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HomePageAboutTitle = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HomePageAboutText = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    InstagramUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FacebookUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TikTokUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YoutubeUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GaleriGorsel1Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GaleriGorsel2Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GaleriGorsel3Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GaleriGorsel4Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GaleriGorsel5Url = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GaleriGorsel6Url = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Berberler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Hizmetler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HizmetAdi = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Fiyat = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    BerberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hizmetler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Hizmetler_Berberler_BerberId",
                        column: x => x.BerberId,
                        principalTable: "Berberler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Sifre = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    ToplamPuan = table.Column<int>(type: "int", nullable: false),
                    Eposta = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    BerberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Musteriler_Berberler_BerberId",
                        column: x => x.BerberId,
                        principalTable: "Berberler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Personeller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Uzmanlik = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    FotografUrl = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Puan = table.Column<double>(type: "float", nullable: false),
                    DegerlendirmeSayisi = table.Column<int>(type: "int", nullable: false),
                    BerberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Personeller", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Personeller_Berberler_BerberId",
                        column: x => x.BerberId,
                        principalTable: "Berberler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Randevular",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    PersonelId = table.Column<int>(type: "int", nullable: false),
                    HizmetId = table.Column<int>(type: "int", nullable: false),
                    RandevuTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    RandevuSaati = table.Column<string>(type: "nvarchar(5)", maxLength: 5, nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    VerilenPuan = table.Column<int>(type: "int", nullable: true),
                    BerberId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Randevular", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Randevular_Berberler_BerberId",
                        column: x => x.BerberId,
                        principalTable: "Berberler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Randevular_Hizmetler_HizmetId",
                        column: x => x.HizmetId,
                        principalTable: "Hizmetler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Randevular_Personeller_PersonelId",
                        column: x => x.PersonelId,
                        principalTable: "Personeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Hizmetler_BerberId",
                table: "Hizmetler",
                column: "BerberId");

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_BerberId",
                table: "Musteriler",
                column: "BerberId");

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_Telefon",
                table: "Musteriler",
                column: "Telefon",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Personeller_BerberId",
                table: "Personeller",
                column: "BerberId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_BerberId",
                table: "Randevular",
                column: "BerberId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_HizmetId",
                table: "Randevular",
                column: "HizmetId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_MusteriId",
                table: "Randevular",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Randevular_PersonelId_RandevuTarihi_RandevuSaati",
                table: "Randevular",
                columns: new[] { "PersonelId", "RandevuTarihi", "RandevuSaati" },
                unique: true,
                filter: "[Durum] <> N'İptal Edildi'");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Randevular");

            migrationBuilder.DropTable(
                name: "Hizmetler");

            migrationBuilder.DropTable(
                name: "Musteriler");

            migrationBuilder.DropTable(
                name: "Personeller");

            migrationBuilder.DropTable(
                name: "Berberler");
        }
    }
}
