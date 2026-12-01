using System;
using Microsoft.EntityFrameworkCore.Migrations;
using MySql.EntityFrameworkCore.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CarWash.Infrastructure.MySql.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterDatabase()
                .Annotation("MySQL:Charset", "utf8mb4");

            migrationBuilder.CreateTable(
                name: "Clients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    FullName = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(25)", maxLength: 25, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Clients", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_bin");

            migrationBuilder.CreateTable(
                name: "Services",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    Name = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                    DurationMinutes = table.Column<int>(type: "int", nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Services", x => x.Id);
                })
                .Annotation("MySQL:Charset", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_bin");

            migrationBuilder.CreateTable(
                name: "Vehicles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    GovNumber = table.Column<string>(type: "varchar(20)", maxLength: 20, nullable: false),
                    Brand = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false),
                    Category = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vehicles", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Vehicles_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_bin");

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySQL:ValueGenerationStrategy", MySQLValueGenerationStrategy.IdentityColumn),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    VehicleId = table.Column<int>(type: "int", nullable: false),
                    ServiceId = table.Column<int>(type: "int", nullable: false),
                    ServiceStartTime = table.Column<DateTime>(type: "datetime(6)", nullable: false),
                    BoxNumber = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Orders_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "Clients",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Services_ServiceId",
                        column: x => x.ServiceId,
                        principalTable: "Services",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Vehicles_VehicleId",
                        column: x => x.VehicleId,
                        principalTable: "Vehicles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                })
                .Annotation("MySQL:Charset", "utf8mb4")
                .Annotation("Relational:Collation", "utf8mb4_bin");

            migrationBuilder.InsertData(
                table: "Clients",
                columns: new[] { "Id", "FullName", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "Иванов Алексей Сергеевич", "+79000000001" },
                    { 2, "Петрова Мария Андреевна", "+79000000002" },
                    { 3, "Сидоров Дмитрий Олегович", "+79000000003" },
                    { 4, "Смирнова Анна Игоревна", "+79000000004" },
                    { 5, "Кузнецов Павел Викторович", "+79000000005" },
                    { 6, "Попова Елена Михайловна", "+79000000006" },
                    { 7, "Васильев Артём Николаевич", "+79000000007" },
                    { 8, "Фёдорова Ольга Романовна", "+79000000008" },
                    { 9, "Михайлов Илья Денисович", "+79000000009" },
                    { 10, "Новикова Дарья Алексеевна", "+79000000010" }
                });

            migrationBuilder.InsertData(
                table: "Services",
                columns: new[] { "Id", "Category", "DurationMinutes", "Name", "Price" },
                values: new object[,]
                {
                    { 1, 1, 30, "Мойка кузова легкового автомобиля", 600m },
                    { 2, 1, 20, "Уборка салона легкового автомобиля", 800m },
                    { 3, 1, 60, "Комплексная мойка легкового автомобиля", 1500m },
                    { 4, 2, 45, "Мойка кузова грузового автомобиля", 1200m },
                    { 5, 2, 90, "Комплексная мойка грузового автомобиля", 2500m },
                    { 6, 3, 20, "Мойка мотоцикла", 400m },
                    { 7, 3, 30, "Мойка мотоцикла с защитным покрытием", 700m },
                    { 8, 1, 15, "Нанесение воска на легковой автомобиль", 500m },
                    { 9, 1, 15, "Мойка колёс легкового автомобиля", 300m },
                    { 10, 2, 30, "Уборка кабины грузового автомобиля", 900m }
                });

            migrationBuilder.InsertData(
                table: "Vehicles",
                columns: new[] { "Id", "Brand", "Category", "ClientId", "GovNumber" },
                values: new object[,]
                {
                    { 1, "Lada", 1, 1, "А101АА163" },
                    { 2, "Toyota", 1, 1, "В202ВВ163" },
                    { 3, "GAZ", 2, 2, "Е303ЕЕ163" },
                    { 4, "Honda", 3, 3, "4004АВ163" },
                    { 5, "Kia", 1, 4, "К505КК163" },
                    { 6, "Skoda", 1, 5, "М606ММ163" },
                    { 7, "Kamaz", 2, 5, "Н707НН163" },
                    { 8, "Yamaha", 3, 6, "8008АС163" },
                    { 9, "Renault", 1, 7, "С909СС163" },
                    { 10, "Hyundai", 1, 8, "Т010ТТ163" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "Id", "BoxNumber", "ClientId", "ServiceId", "ServiceStartTime", "VehicleId" },
                values: new object[,]
                {
                    { 1, 1, 5, 3, new DateTime(2026, 9, 14, 6, 30, 0, 0, DateTimeKind.Utc), 6 },
                    { 2, 3, 3, 6, new DateTime(2026, 9, 14, 5, 0, 0, 0, DateTimeKind.Utc), 4 },
                    { 3, 1, 1, 1, new DateTime(2026, 9, 13, 5, 0, 0, 0, DateTimeKind.Utc), 1 },
                    { 4, 4, 6, 7, new DateTime(2026, 9, 14, 5, 50, 0, 0, DateTimeKind.Utc), 8 },
                    { 5, 2, 2, 4, new DateTime(2026, 9, 14, 4, 0, 0, 0, DateTimeKind.Utc), 3 },
                    { 6, 1, 4, 2, new DateTime(2026, 9, 14, 6, 0, 0, 0, DateTimeKind.Utc), 5 },
                    { 7, 1, 1, 1, new DateTime(2026, 9, 14, 5, 30, 0, 0, DateTimeKind.Utc), 1 },
                    { 8, 2, 2, 4, new DateTime(2026, 9, 14, 5, 40, 0, 0, DateTimeKind.Utc), 3 },
                    { 9, 1, 1, 1, new DateTime(2026, 9, 13, 6, 0, 0, 0, DateTimeKind.Utc), 2 },
                    { 10, 3, 3, 6, new DateTime(2026, 9, 14, 6, 0, 0, 0, DateTimeKind.Utc), 4 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_BoxNumber_ServiceStartTime",
                table: "Orders",
                columns: new[] { "BoxNumber", "ServiceStartTime" });

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ClientId",
                table: "Orders",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_ServiceId",
                table: "Orders",
                column: "ServiceId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_VehicleId",
                table: "Orders",
                column: "VehicleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_ClientId",
                table: "Vehicles",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_Vehicles_GovNumber",
                table: "Vehicles",
                column: "GovNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Services");

            migrationBuilder.DropTable(
                name: "Vehicles");

            migrationBuilder.DropTable(
                name: "Clients");
        }
    }
}
