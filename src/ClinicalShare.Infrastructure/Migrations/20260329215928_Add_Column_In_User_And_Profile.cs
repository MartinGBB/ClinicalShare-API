using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicalShare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_Column_In_User_And_Profile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "gender",
                table: "users",
                type: "character varying(1)",
                maxLength: 1,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "diseases",
                table: "clinical_profile",
                type: "text",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "gender",
                table: "users");

            migrationBuilder.DropColumn(
                name: "diseases",
                table: "clinical_profile");
        }
    }
}
