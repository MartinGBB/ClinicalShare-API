using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicalShare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Rename_ClinicalProfile_Table : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clinical_profiles_user_user_id",
                table: "clinical_profiles");

            migrationBuilder.DropPrimaryKey(
                name: "pk_clinical_profiles",
                table: "clinical_profiles");

            migrationBuilder.RenameTable(
                name: "clinical_profiles",
                newName: "clinical_profile");

            migrationBuilder.RenameIndex(
                name: "ix_clinical_profiles_user_id",
                table: "clinical_profile",
                newName: "ix_clinical_profile_user_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_clinical_profile",
                table: "clinical_profile",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_profile_user_user_id",
                table: "clinical_profile",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "fk_clinical_profile_user_user_id",
                table: "clinical_profile");

            migrationBuilder.DropPrimaryKey(
                name: "pk_clinical_profile",
                table: "clinical_profile");

            migrationBuilder.RenameTable(
                name: "clinical_profile",
                newName: "clinical_profiles");

            migrationBuilder.RenameIndex(
                name: "ix_clinical_profile_user_id",
                table: "clinical_profiles",
                newName: "ix_clinical_profiles_user_id");

            migrationBuilder.AddPrimaryKey(
                name: "pk_clinical_profiles",
                table: "clinical_profiles",
                column: "id");

            migrationBuilder.AddForeignKey(
                name: "fk_clinical_profiles_user_user_id",
                table: "clinical_profiles",
                column: "user_id",
                principalTable: "users",
                principalColumn: "id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
