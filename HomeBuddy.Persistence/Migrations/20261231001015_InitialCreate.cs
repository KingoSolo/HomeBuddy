using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace HomeBuddy.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.EnsureSchema(
                name: "HOMEBUDDY");

            migrationBuilder.CreateTable(
                name: "BASIC_USER",
                schema: "HOMEBUDDY",
                columns: table => new
                {
                    ID = table.Column<string>(type: "text", nullable: false),
                    NAME = table.Column<string>(type: "text", nullable: false),
                    API_KEY = table.Column<string>(type: "text", nullable: false),
                    STATUS = table.Column<int>(type: "integer", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CREATED_BY = table.Column<string>(type: "text", nullable: true),
                    UPDATED_BY = table.Column<string>(type: "text", nullable: true),
                    UPDATED_AT = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BASIC_USER", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ROLE",
                schema: "HOMEBUDDY",
                columns: table => new
                {
                    ID = table.Column<string>(type: "text", nullable: false),
                    NAME = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NORMALIZED_NAME = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    CONCURRENCY_STAMP = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ROLE", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "USER",
                schema: "HOMEBUDDY",
                columns: table => new
                {
                    ID = table.Column<string>(type: "text", nullable: false),
                    FIRST_NAME = table.Column<string>(type: "text", nullable: true),
                    LAST_NAME = table.Column<string>(type: "text", nullable: true),
                    IS_ACTIVE = table.Column<bool>(type: "boolean", nullable: false),
                    IS_LOGGED_IN = table.Column<bool>(type: "boolean", nullable: false),
                    DEFAULT_ROLE = table.Column<int>(type: "integer", nullable: true),
                    LAST_LOGIN_TIME = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CREATED_AT = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UpdatedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    USER_NAME = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NORMALIZED_USER_NAME = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EMAIL = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NORMALIZED_EMAIL = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EMAIL_CONFIRMED = table.Column<bool>(type: "boolean", nullable: false),
                    PASSWORD_HASH = table.Column<string>(type: "text", nullable: true),
                    SECURITY_STAMP = table.Column<string>(type: "text", nullable: true),
                    CONCURRENCY_STAMP = table.Column<string>(type: "text", nullable: true),
                    PHONE_NUMBER = table.Column<string>(type: "text", nullable: true),
                    PHONE_NUMBER_CONFIRMED = table.Column<bool>(type: "boolean", nullable: false),
                    TWO_FACTOR_ENABLED = table.Column<bool>(type: "boolean", nullable: false),
                    LOCKOUT_END = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LOCKOUT_ENABLED = table.Column<bool>(type: "boolean", nullable: false),
                    ACCESS_FAILED_COUNT = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USER", x => x.ID);
                });

            migrationBuilder.CreateTable(
                name: "ROLE_CLAIMS",
                schema: "HOMEBUDDY",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    ROLE_ID = table.Column<string>(type: "text", nullable: false),
                    CLAIM_TYPE = table.Column<string>(type: "text", nullable: true),
                    CLAIM_VALUE = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ROLE_CLAIMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_ROLE_CLAIMS_ROLE_ROLE_ID",
                        column: x => x.ROLE_ID,
                        principalSchema: "HOMEBUDDY",
                        principalTable: "ROLE",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USER_CLAIMS",
                schema: "HOMEBUDDY",
                columns: table => new
                {
                    ID = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    USER_ID = table.Column<string>(type: "text", nullable: false),
                    CLAIM_TYPE = table.Column<string>(type: "text", nullable: true),
                    CLAIM_VALUE = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USER_CLAIMS", x => x.ID);
                    table.ForeignKey(
                        name: "FK_USER_CLAIMS_USER_USER_ID",
                        column: x => x.USER_ID,
                        principalSchema: "HOMEBUDDY",
                        principalTable: "USER",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USER_LOGINS",
                schema: "HOMEBUDDY",
                columns: table => new
                {
                    LOGIN_PROVIDER = table.Column<string>(type: "text", nullable: false),
                    PROVIDER_KEY = table.Column<string>(type: "text", nullable: false),
                    PROVIDER_DISPLAY_NAME = table.Column<string>(type: "text", nullable: true),
                    USER_ID = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USER_LOGINS", x => new { x.LOGIN_PROVIDER, x.PROVIDER_KEY });
                    table.ForeignKey(
                        name: "FK_USER_LOGINS_USER_USER_ID",
                        column: x => x.USER_ID,
                        principalSchema: "HOMEBUDDY",
                        principalTable: "USER",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USER_ROLES",
                schema: "HOMEBUDDY",
                columns: table => new
                {
                    USER_ID = table.Column<string>(type: "text", nullable: false),
                    ROLE_ID = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USER_ROLES", x => new { x.USER_ID, x.ROLE_ID });
                    table.ForeignKey(
                        name: "FK_USER_ROLES_ROLE_ROLE_ID",
                        column: x => x.ROLE_ID,
                        principalSchema: "HOMEBUDDY",
                        principalTable: "ROLE",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_USER_ROLES_USER_USER_ID",
                        column: x => x.USER_ID,
                        principalSchema: "HOMEBUDDY",
                        principalTable: "USER",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "USER_TOKENS",
                schema: "HOMEBUDDY",
                columns: table => new
                {
                    USER_ID = table.Column<string>(type: "text", nullable: false),
                    LOGIN_PROVIDER = table.Column<string>(type: "text", nullable: false),
                    NAME = table.Column<string>(type: "text", nullable: false),
                    VALUE = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_USER_TOKENS", x => new { x.USER_ID, x.LOGIN_PROVIDER, x.NAME });
                    table.ForeignKey(
                        name: "FK_USER_TOKENS_USER_USER_ID",
                        column: x => x.USER_ID,
                        principalSchema: "HOMEBUDDY",
                        principalTable: "USER",
                        principalColumn: "ID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                schema: "HOMEBUDDY",
                table: "BASIC_USER",
                columns: new[] { "ID", "API_KEY", "CREATED_AT", "CREATED_BY", "NAME", "STATUS", "UPDATED_AT", "UPDATED_BY" },
                values: new object[,]
                {
                    { "BSR_482242804225Y91361313", "SEC_EPDGYJMVUXEGELEZWHBZGDPZHNIKIZWXUTMJHBNMWWMPBYMFOY", new DateTime(2023, 10, 20, 0, 0, 0, 0, DateTimeKind.Utc), "System", "Access Bank Key 1", 1, new DateTime(2023, 10, 20, 0, 0, 0, 0, DateTimeKind.Utc), "System" },
                    { "BSR_482242804225Y91908738", "SEC_EPDGYJMVUXEGELEZWHBZGDPZHNIKIZWXUTMJHBNMWWKDHWIWW", new DateTime(2023, 10, 20, 0, 0, 0, 0, DateTimeKind.Utc), "System", "AFF Key 1", 1, new DateTime(2023, 10, 20, 0, 0, 0, 0, DateTimeKind.Utc), "System" }
                });

            migrationBuilder.InsertData(
                schema: "HOMEBUDDY",
                table: "ROLE",
                columns: new[] { "ID", "CONCURRENCY_STAMP", "NAME", "NORMALIZED_NAME" },
                values: new object[,]
                {
                    { "0b8f7c52-3a1e-4d53-9f0b-6f2a4c1d7e01", "71f781f7-e957-469b-96df-9f2035147a23", "Admin", "ADMIN" },
                    { "0b8f7c52-3a1e-4d53-9f0b-6f2a4c1d7e02", "71f781f7-e957-469b-96df-9f2035147a56", "Landlord", "LANDLORD" },
                    { "0b8f7c52-3a1e-4d53-9f0b-6f2a4c1d7e03", "71f781f7-e957-469b-96df-9f2035147a87", "Tenant", "TENANT" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_BASIC_USER_API_KEY",
                schema: "HOMEBUDDY",
                table: "BASIC_USER",
                column: "API_KEY",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                schema: "HOMEBUDDY",
                table: "ROLE",
                column: "NORMALIZED_NAME",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ROLE_CLAIMS_ROLE_ID",
                schema: "HOMEBUDDY",
                table: "ROLE_CLAIMS",
                column: "ROLE_ID");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                schema: "HOMEBUDDY",
                table: "USER",
                column: "NORMALIZED_EMAIL");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                schema: "HOMEBUDDY",
                table: "USER",
                column: "NORMALIZED_USER_NAME",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_USER_CLAIMS_USER_ID",
                schema: "HOMEBUDDY",
                table: "USER_CLAIMS",
                column: "USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_USER_LOGINS_USER_ID",
                schema: "HOMEBUDDY",
                table: "USER_LOGINS",
                column: "USER_ID");

            migrationBuilder.CreateIndex(
                name: "IX_USER_ROLES_ROLE_ID",
                schema: "HOMEBUDDY",
                table: "USER_ROLES",
                column: "ROLE_ID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "BASIC_USER",
                schema: "HOMEBUDDY");

            migrationBuilder.DropTable(
                name: "ROLE_CLAIMS",
                schema: "HOMEBUDDY");

            migrationBuilder.DropTable(
                name: "USER_CLAIMS",
                schema: "HOMEBUDDY");

            migrationBuilder.DropTable(
                name: "USER_LOGINS",
                schema: "HOMEBUDDY");

            migrationBuilder.DropTable(
                name: "USER_ROLES",
                schema: "HOMEBUDDY");

            migrationBuilder.DropTable(
                name: "USER_TOKENS",
                schema: "HOMEBUDDY");

            migrationBuilder.DropTable(
                name: "ROLE",
                schema: "HOMEBUDDY");

            migrationBuilder.DropTable(
                name: "USER",
                schema: "HOMEBUDDY");
        }
    }
}
