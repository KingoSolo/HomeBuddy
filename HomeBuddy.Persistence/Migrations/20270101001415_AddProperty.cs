using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HomeBuddy.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddProperty : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "PROPERTY",
                schema: "HOMEBUDDY",
                columns: table => new
                {
                    ID = table.Column<string>(type: "text", nullable: false),
                    TITLE = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    DESCRIPTION = table.Column<string>(type: "character varying(4000)", maxLength: 4000, nullable: false),
                    PURPOSE = table.Column<int>(type: "integer", nullable: false),
                    PRICE = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    STATE = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    CITY = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    ADDRESS = table.Column<string>(type: "character varying(250)", maxLength: 250, nullable: false),
                    BEDROOMS = table.Column<int>(type: "integer", nullable: false),
                    BATHROOMS = table.Column<int>(type: "integer", nullable: false),
                    STATUS = table.Column<int>(type: "integer", nullable: false),
                    LANDLORD_ID = table.Column<string>(type: "text", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CREATED_BY = table.Column<string>(type: "text", nullable: true),
                    UPDATED_BY = table.Column<string>(type: "text", nullable: true),
                    UPDATED_AT = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PROPERTY", x => x.ID);
                    table.ForeignKey(
                        name: "FK_PROPERTY_USER_LANDLORD_ID",
                        column: x => x.LANDLORD_ID,
                        principalSchema: "HOMEBUDDY",
                        principalTable: "USER",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_PROPERTY_LANDLORD_ID",
                schema: "HOMEBUDDY",
                table: "PROPERTY",
                column: "LANDLORD_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "PROPERTY",
                schema: "HOMEBUDDY");
        }
    }
}
