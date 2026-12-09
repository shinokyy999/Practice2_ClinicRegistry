using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ClinicRegistry.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Doctors",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Specialty = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Cabinet = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Doctors", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Patients",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    BirthDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Phone = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false),
                    CardNumber = table.Column<string>(type: "nvarchar(8)", maxLength: 8, nullable: false),
                    IsArchived = table.Column<bool>(type: "bit", nullable: false),
                    DoctorId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Patients", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Patients_Doctors_DoctorId",
                        column: x => x.DoctorId,
                        principalTable: "Doctors",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Doctors",
                columns: new[] { "Id", "Cabinet", "FullName", "Specialty" },
                values: new object[,]
                {
                    { 1, 101, "Мельник Ольга Василівна", "терапевт" },
                    { 2, 205, "Бойко Сергій Миколайович", "кардіолог" },
                    { 3, 210, "Кравець Наталія Іванівна", "невролог" }
                });

            migrationBuilder.InsertData(
                table: "Patients",
                columns: new[] { "Id", "BirthDate", "CardNumber", "DoctorId", "FullName", "IsArchived", "Phone" },
                values: new object[,]
                {
                    { 1, new DateTime(1958, 2, 14, 0, 0, 0, 0, DateTimeKind.Unspecified), "10000001", 1, "Коваленко Іван Петрович", false, "+380501112233" },
                    { 2, new DateTime(1990, 7, 3, 0, 0, 0, 0, DateTimeKind.Unspecified), "10000002", 2, "Сидоренко Марія Олегівна", false, "+380672223344" },
                    { 3, new DateTime(1975, 11, 21, 0, 0, 0, 0, DateTimeKind.Unspecified), "10000003", 1, "Ткаченко Олег Іванович", false, "+380933334455" },
                    { 4, new DateTime(2001, 5, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "10000004", 3, "Литвин Анна Сергіївна", false, "+380664445566" },
                    { 5, new DateTime(1949, 1, 30, 0, 0, 0, 0, DateTimeKind.Unspecified), "10000005", 2, "Гончар Петро Миколайович", false, "+380505556677" },
                    { 6, new DateTime(1985, 9, 17, 0, 0, 0, 0, DateTimeKind.Unspecified), "10000006", 3, "Савчук Ірина Василівна", false, "+380976667788" },
                    { 7, new DateTime(1962, 4, 2, 0, 0, 0, 0, DateTimeKind.Unspecified), "10000007", 1, "Бондар Василь Андрійович", false, "+380687778899" },
                    { 8, new DateTime(2004, 12, 25, 0, 0, 0, 0, DateTimeKind.Unspecified), "10000008", 2, "Остапенко Юлія Романівна", false, "+380638889900" },
                    { 9, new DateTime(1955, 8, 8, 0, 0, 0, 0, DateTimeKind.Unspecified), "10000009", 2, "Шевчук Андрій Олегович", false, "+380951231231" },
                    { 10, new DateTime(1998, 3, 19, 0, 0, 0, 0, DateTimeKind.Unspecified), "10000010", 3, "Кузьменко Дарина Ігорівна", false, "+380731112244" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Patients_CardNumber",
                table: "Patients",
                column: "CardNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Patients_DoctorId",
                table: "Patients",
                column: "DoctorId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Patients");

            migrationBuilder.DropTable(
                name: "Doctors");
        }
    }
}
