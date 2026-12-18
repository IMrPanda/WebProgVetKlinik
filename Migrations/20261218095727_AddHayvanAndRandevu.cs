using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace WebProgVetKlinik.Migrations
{
    /// <inheritdoc />
    public partial class AddHayvanAndRandevu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_AspNetUsers_UserId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Clinics_ClinicId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Pets_HayvanId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Services_ServiceId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Appointments_Veterinarians_VeterinerId",
                table: "Appointments");

            migrationBuilder.DropForeignKey(
                name: "FK_Pets_AspNetUsers_UserId",
                table: "Pets");

            migrationBuilder.DropForeignKey(
                name: "FK_Veterinarians_Clinics_ClinicId",
                table: "Veterinarians");

            migrationBuilder.DropForeignKey(
                name: "FK_VeterinerMüsaitler_Veterinarians_VeterinerId",
                table: "VeterinerMüsaitler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Veterinarians",
                table: "Veterinarians");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Pets",
                table: "Pets");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Appointments",
                table: "Appointments");

            migrationBuilder.RenameTable(
                name: "Veterinarians",
                newName: "Veterinerler");

            migrationBuilder.RenameTable(
                name: "Pets",
                newName: "Hayvanlar");

            migrationBuilder.RenameTable(
                name: "Appointments",
                newName: "Randevular");

            migrationBuilder.RenameIndex(
                name: "IX_Veterinarians_ClinicId",
                table: "Veterinerler",
                newName: "IX_Veterinerler_ClinicId");

            migrationBuilder.RenameIndex(
                name: "IX_Pets_UserId",
                table: "Hayvanlar",
                newName: "IX_Hayvanlar_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_VeterinerId",
                table: "Randevular",
                newName: "IX_Randevular_VeterinerId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_UserId",
                table: "Randevular",
                newName: "IX_Randevular_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_ServiceId",
                table: "Randevular",
                newName: "IX_Randevular_ServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_HayvanId",
                table: "Randevular",
                newName: "IX_Randevular_HayvanId");

            migrationBuilder.RenameIndex(
                name: "IX_Appointments_ClinicId",
                table: "Randevular",
                newName: "IX_Randevular_ClinicId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Veterinerler",
                table: "Veterinerler",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Hayvanlar",
                table: "Hayvanlar",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Randevular",
                table: "Randevular",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Hayvanlar_AspNetUsers_UserId",
                table: "Hayvanlar",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_AspNetUsers_UserId",
                table: "Randevular",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Clinics_ClinicId",
                table: "Randevular",
                column: "ClinicId",
                principalTable: "Clinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Hayvanlar_HayvanId",
                table: "Randevular",
                column: "HayvanId",
                principalTable: "Hayvanlar",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Services_ServiceId",
                table: "Randevular",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Randevular_Veterinerler_VeterinerId",
                table: "Randevular",
                column: "VeterinerId",
                principalTable: "Veterinerler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Veterinerler_Clinics_ClinicId",
                table: "Veterinerler",
                column: "ClinicId",
                principalTable: "Clinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VeterinerMüsaitler_Veterinerler_VeterinerId",
                table: "VeterinerMüsaitler",
                column: "VeterinerId",
                principalTable: "Veterinerler",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Hayvanlar_AspNetUsers_UserId",
                table: "Hayvanlar");

            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_AspNetUsers_UserId",
                table: "Randevular");

            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Clinics_ClinicId",
                table: "Randevular");

            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Hayvanlar_HayvanId",
                table: "Randevular");

            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Services_ServiceId",
                table: "Randevular");

            migrationBuilder.DropForeignKey(
                name: "FK_Randevular_Veterinerler_VeterinerId",
                table: "Randevular");

            migrationBuilder.DropForeignKey(
                name: "FK_Veterinerler_Clinics_ClinicId",
                table: "Veterinerler");

            migrationBuilder.DropForeignKey(
                name: "FK_VeterinerMüsaitler_Veterinerler_VeterinerId",
                table: "VeterinerMüsaitler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Veterinerler",
                table: "Veterinerler");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Randevular",
                table: "Randevular");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Hayvanlar",
                table: "Hayvanlar");

            migrationBuilder.RenameTable(
                name: "Veterinerler",
                newName: "Veterinarians");

            migrationBuilder.RenameTable(
                name: "Randevular",
                newName: "Appointments");

            migrationBuilder.RenameTable(
                name: "Hayvanlar",
                newName: "Pets");

            migrationBuilder.RenameIndex(
                name: "IX_Veterinerler_ClinicId",
                table: "Veterinarians",
                newName: "IX_Veterinarians_ClinicId");

            migrationBuilder.RenameIndex(
                name: "IX_Randevular_VeterinerId",
                table: "Appointments",
                newName: "IX_Appointments_VeterinerId");

            migrationBuilder.RenameIndex(
                name: "IX_Randevular_UserId",
                table: "Appointments",
                newName: "IX_Appointments_UserId");

            migrationBuilder.RenameIndex(
                name: "IX_Randevular_ServiceId",
                table: "Appointments",
                newName: "IX_Appointments_ServiceId");

            migrationBuilder.RenameIndex(
                name: "IX_Randevular_HayvanId",
                table: "Appointments",
                newName: "IX_Appointments_HayvanId");

            migrationBuilder.RenameIndex(
                name: "IX_Randevular_ClinicId",
                table: "Appointments",
                newName: "IX_Appointments_ClinicId");

            migrationBuilder.RenameIndex(
                name: "IX_Hayvanlar_UserId",
                table: "Pets",
                newName: "IX_Pets_UserId");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Veterinarians",
                table: "Veterinarians",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Appointments",
                table: "Appointments",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Pets",
                table: "Pets",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_AspNetUsers_UserId",
                table: "Appointments",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Clinics_ClinicId",
                table: "Appointments",
                column: "ClinicId",
                principalTable: "Clinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Pets_HayvanId",
                table: "Appointments",
                column: "HayvanId",
                principalTable: "Pets",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Services_ServiceId",
                table: "Appointments",
                column: "ServiceId",
                principalTable: "Services",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Appointments_Veterinarians_VeterinerId",
                table: "Appointments",
                column: "VeterinerId",
                principalTable: "Veterinarians",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_Pets_AspNetUsers_UserId",
                table: "Pets",
                column: "UserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Veterinarians_Clinics_ClinicId",
                table: "Veterinarians",
                column: "ClinicId",
                principalTable: "Clinics",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_VeterinerMüsaitler_Veterinarians_VeterinerId",
                table: "VeterinerMüsaitler",
                column: "VeterinerId",
                principalTable: "Veterinarians",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
