using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicalShare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_Clinical_Profile : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "pk_clinical_profile",
                table: "clinical_profile");

            migrationBuilder.RenameTable(
                name: "clinical_profile",
                newName: "clinical_profiles");

            migrationBuilder.AlterColumn<string>(
                name: "full_name",
                table: "clinical_profiles",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "emergency_contact_phone",
                table: "clinical_profiles",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "emergency_contact_name",
                table: "clinical_profiles",
                type: "character varying(150)",
                maxLength: 150,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AlterColumn<string>(
                name: "blood_type",
                table: "clinical_profiles",
                type: "character varying(3)",
                maxLength: 3,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "text");

            migrationBuilder.AddPrimaryKey(
                name: "pk_clinical_profiles",
                table: "clinical_profiles",
                column: "id");

            migrationBuilder.CreateIndex(
                name: "ix_clinical_profiles_user_id",
                table: "clinical_profiles",
                column: "user_id",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_profiles_user_user_id",
                table: "clinical_profiles",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clinical_profiles_user_user_id",
                table: "clinical_profiles");

            migrationBuilder.DropPrimaryKey(
                name: "pk_clinical_profiles",
                table: "clinical_profiles");

            migrationBuilder.DropIndex(
                name: "ix_clinical_profiles_user_id",
                table: "clinical_profiles");

            migrationBuilder.RenameTable(
                name: "clinical_profiles",
                newName: "clinical_profile");

            migrationBuilder.AlterColumn<string>(
                name: "full_name",
                table: "clinical_profile",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(200)",
                oldMaxLength: 200);

            migrationBuilder.AlterColumn<string>(
                name: "emergency_contact_phone",
                table: "clinical_profile",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "emergency_contact_name",
                table: "clinical_profile",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(150)",
                oldMaxLength: 150);

            migrationBuilder.AlterColumn<string>(
                name: "blood_type",
                table: "clinical_profile",
                type: "text",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "character varying(3)",
                oldMaxLength: 3);

            migrationBuilder.AddPrimaryKey(
                name: "pk_clinical_profile",
                table: "clinical_profile",
                column: "id");
        }
    }
}
