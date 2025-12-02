using System;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace findmyfriendapi.Migrations
{
    /// <inheritdoc />
    public partial class AddAuthentication : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "idx_responses_phone",
                table: "location_responses");

            migrationBuilder.DropIndex(
                name: "idx_responses_timestamp",
                table: "location_responses");

            migrationBuilder.DropIndex(
                name: "idx_requests_phone",
                table: "location_requests");

            migrationBuilder.DropIndex(
                name: "idx_requests_timestamp",
                table: "location_requests");

            migrationBuilder.AddColumn<int>(
                name: "user_id",
                table: "location_responses",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "user_id",
                table: "location_requests",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateTable(
                name: "users",
                columns: table => new
                {
                    id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("MySql:ValueGenerationStrategy", MySqlValueGenerationStrategy.IdentityColumn),
                    username = table.Column<string>(type: "varchar(50)", maxLength: 50, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    password_hash = table.Column<string>(type: "varchar(255)", maxLength: 255, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    email = table.Column<string>(type: "varchar(100)", maxLength: 100, nullable: false)
                        .Annotation("MySql:CharSet", "utf8mb4"),
                    created_at = table.Column<DateTime>(type: "datetime(6)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_users", x => x.id);
                })
                .Annotation("MySql:CharSet", "utf8mb4");

            migrationBuilder.CreateIndex(
                name: "IX_location_responses_user_id_phone_number_timestamp",
                table: "location_responses",
                columns: new[] { "user_id", "phone_number", "timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_location_requests_user_id_phone_number_timestamp",
                table: "location_requests",
                columns: new[] { "user_id", "phone_number", "timestamp" });

            migrationBuilder.CreateIndex(
                name: "IX_users_email",
                table: "users",
                column: "email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_users_username",
                table: "users",
                column: "username",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_location_requests_users_user_id",
                table: "location_requests",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_location_responses_users_user_id",
                table: "location_responses",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_location_requests_users_user_id",
                table: "location_requests");

            migrationBuilder.DropForeignKey(
                name: "FK_location_responses_users_user_id",
                table: "location_responses");

            migrationBuilder.DropTable(
                name: "users");

            migrationBuilder.DropIndex(
                name: "IX_location_responses_user_id_phone_number_timestamp",
                table: "location_responses");

            migrationBuilder.DropIndex(
                name: "IX_location_requests_user_id_phone_number_timestamp",
                table: "location_requests");

            migrationBuilder.DropColumn(
                name: "user_id",
                table: "location_responses");

            migrationBuilder.DropColumn(
                name: "user_id",
                table: "location_requests");

            migrationBuilder.CreateIndex(
                name: "idx_responses_phone",
                table: "location_responses",
                column: "phone_number");

            migrationBuilder.CreateIndex(
                name: "idx_responses_timestamp",
                table: "location_responses",
                column: "timestamp");

            migrationBuilder.CreateIndex(
                name: "idx_requests_phone",
                table: "location_requests",
                column: "phone_number");

            migrationBuilder.CreateIndex(
                name: "idx_requests_timestamp",
                table: "location_requests",
                column: "timestamp");
        }
    }
}
