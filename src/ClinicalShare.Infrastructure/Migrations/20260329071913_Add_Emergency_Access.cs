using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicalShare.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class Add_Emergency_Access : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "emergency_access",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    clinical_profile_id = table.Column<Guid>(type: "uuid", nullable: false),
                    access_guid = table.Column<Guid>(type: "uuid", nullable: false),
                    pin_hash = table.Column<string>(type: "text", nullable: false),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    created_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    last_rotation_at = table.Column<DateTime>(type: "timestamp with time zone", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("pk_emergency_access", x => x.id);
                    table.ForeignKey(
                        name: "fk_emergency_access_clinical_profile_clinical_profile_id",
                        column: x => x.clinical_profile_id,
                        principalTable: "clinical_profile",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "ix_emergency_access_access_guid",
                table: "emergency_access",
                column: "access_guid",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "ix_emergency_access_clinical_profile_id",
                table: "emergency_access",
                column: "clinical_profile_id",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "emergency_access");
        }
    }
}
