using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GlobalLogisticsManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class InitialAzureSchemaCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "GLMS_Clients",
                columns: table => new
                {
                    ClientId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    ContactDetails = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GLMS_Clients", x => x.ClientId);
                });

            migrationBuilder.CreateTable(
                name: "GLMS_Contracts",
                columns: table => new
                {
                    ContractId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ClientId = table.Column<int>(type: "int", nullable: false),
                    StartDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    EndDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ServiceLevel = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    SignedAgreementFileName = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    SignedAgreementFilePath = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GLMS_Contracts", x => x.ContractId);
                    table.ForeignKey(
                        name: "FK_GLMS_Contracts_GLMS_Clients_ClientId",
                        column: x => x.ClientId,
                        principalTable: "GLMS_Clients",
                        principalColumn: "ClientId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "GLMS_ServiceRequests",
                columns: table => new
                {
                    ServiceRequestId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ContractId = table.Column<int>(type: "int", nullable: false),
                    Description = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    CostInZar = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    CostInUsd = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_GLMS_ServiceRequests", x => x.ServiceRequestId);
                    table.ForeignKey(
                        name: "FK_GLMS_ServiceRequests_GLMS_Contracts_ContractId",
                        column: x => x.ContractId,
                        principalTable: "GLMS_Contracts",
                        principalColumn: "ContractId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_GLMS_Contracts_ClientId",
                table: "GLMS_Contracts",
                column: "ClientId");

            migrationBuilder.CreateIndex(
                name: "IX_GLMS_ServiceRequests_ContractId",
                table: "GLMS_ServiceRequests",
                column: "ContractId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "GLMS_ServiceRequests");

            migrationBuilder.DropTable(
                name: "GLMS_Contracts");

            migrationBuilder.DropTable(
                name: "GLMS_Clients");
        }
    }
}
