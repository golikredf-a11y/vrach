using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EmailSendings.Migrations
{
    /// <inheritdoc />
    public partial class OtherTables : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_DiagnosisModel_Inspections_InspectionModelId",
                table: "DiagnosisModel");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionsConsultations_InspectionCommentModel_RootComment~",
                table: "InspectionsConsultations");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionsConsultations_Inspections_InspectionModelId",
                table: "InspectionsConsultations");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionsConsultations_Spacialities_SpecialityId",
                table: "InspectionsConsultations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InspectionsConsultations",
                table: "InspectionsConsultations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_DiagnosisModel",
                table: "DiagnosisModel");

            migrationBuilder.RenameTable(
                name: "InspectionsConsultations",
                newName: "InspectionConsultationModel");

            migrationBuilder.RenameTable(
                name: "DiagnosisModel",
                newName: "Diagnoses");

            migrationBuilder.RenameIndex(
                name: "IX_InspectionsConsultations_SpecialityId",
                table: "InspectionConsultationModel",
                newName: "IX_InspectionConsultationModel_SpecialityId");

            migrationBuilder.RenameIndex(
                name: "IX_InspectionsConsultations_RootCommentId",
                table: "InspectionConsultationModel",
                newName: "IX_InspectionConsultationModel_RootCommentId");

            migrationBuilder.RenameIndex(
                name: "IX_InspectionsConsultations_InspectionModelId",
                table: "InspectionConsultationModel",
                newName: "IX_InspectionConsultationModel_InspectionModelId");

            migrationBuilder.RenameIndex(
                name: "IX_DiagnosisModel_InspectionModelId",
                table: "Diagnoses",
                newName: "IX_Diagnoses_InspectionModelId");

            migrationBuilder.AlterColumn<Guid>(
                name: "PreviousInspectionId",
                table: "Inspections",
                type: "uuid",
                nullable: true,
                oldClrType: typeof(Guid),
                oldType: "uuid");

            migrationBuilder.AddPrimaryKey(
                name: "PK_InspectionConsultationModel",
                table: "InspectionConsultationModel",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Diagnoses",
                table: "Diagnoses",
                column: "Id");

            migrationBuilder.CreateTable(
                name: "Consultations",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    InspectionId = table.Column<Guid>(type: "uuid", nullable: false),
                    SpecialityId = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Consultations", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Consultations_Spacialities_SpecialityId",
                        column: x => x.SpecialityId,
                        principalTable: "Spacialities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Comments",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "uuid", nullable: false),
                    CreateTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    ModifyTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Content = table.Column<string>(type: "text", nullable: false),
                    AuthorId = table.Column<Guid>(type: "uuid", nullable: false),
                    Author = table.Column<string>(type: "text", nullable: false),
                    ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                    ConsultationModelId = table.Column<Guid>(type: "uuid", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Comments", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Comments_Consultations_ConsultationModelId",
                        column: x => x.ConsultationModelId,
                        principalTable: "Consultations",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateIndex(
                name: "IX_Comments_ConsultationModelId",
                table: "Comments",
                column: "ConsultationModelId");

            migrationBuilder.CreateIndex(
                name: "IX_Consultations_SpecialityId",
                table: "Consultations",
                column: "SpecialityId");

            migrationBuilder.AddForeignKey(
                name: "FK_Diagnoses_Inspections_InspectionModelId",
                table: "Diagnoses",
                column: "InspectionModelId",
                principalTable: "Inspections",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionConsultationModel_InspectionCommentModel_RootComm~",
                table: "InspectionConsultationModel",
                column: "RootCommentId",
                principalTable: "InspectionCommentModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionConsultationModel_Inspections_InspectionModelId",
                table: "InspectionConsultationModel",
                column: "InspectionModelId",
                principalTable: "Inspections",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionConsultationModel_Spacialities_SpecialityId",
                table: "InspectionConsultationModel",
                column: "SpecialityId",
                principalTable: "Spacialities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Diagnoses_Inspections_InspectionModelId",
                table: "Diagnoses");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionConsultationModel_InspectionCommentModel_RootComm~",
                table: "InspectionConsultationModel");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionConsultationModel_Inspections_InspectionModelId",
                table: "InspectionConsultationModel");

            migrationBuilder.DropForeignKey(
                name: "FK_InspectionConsultationModel_Spacialities_SpecialityId",
                table: "InspectionConsultationModel");

            migrationBuilder.DropTable(
                name: "Comments");

            migrationBuilder.DropTable(
                name: "Consultations");

            migrationBuilder.DropPrimaryKey(
                name: "PK_InspectionConsultationModel",
                table: "InspectionConsultationModel");

            migrationBuilder.DropPrimaryKey(
                name: "PK_Diagnoses",
                table: "Diagnoses");

            migrationBuilder.RenameTable(
                name: "InspectionConsultationModel",
                newName: "InspectionsConsultations");

            migrationBuilder.RenameTable(
                name: "Diagnoses",
                newName: "DiagnosisModel");

            migrationBuilder.RenameIndex(
                name: "IX_InspectionConsultationModel_SpecialityId",
                table: "InspectionsConsultations",
                newName: "IX_InspectionsConsultations_SpecialityId");

            migrationBuilder.RenameIndex(
                name: "IX_InspectionConsultationModel_RootCommentId",
                table: "InspectionsConsultations",
                newName: "IX_InspectionsConsultations_RootCommentId");

            migrationBuilder.RenameIndex(
                name: "IX_InspectionConsultationModel_InspectionModelId",
                table: "InspectionsConsultations",
                newName: "IX_InspectionsConsultations_InspectionModelId");

            migrationBuilder.RenameIndex(
                name: "IX_Diagnoses_InspectionModelId",
                table: "DiagnosisModel",
                newName: "IX_DiagnosisModel_InspectionModelId");

            migrationBuilder.AlterColumn<Guid>(
                name: "PreviousInspectionId",
                table: "Inspections",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"),
                oldClrType: typeof(Guid),
                oldType: "uuid",
                oldNullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_InspectionsConsultations",
                table: "InspectionsConsultations",
                column: "Id");

            migrationBuilder.AddPrimaryKey(
                name: "PK_DiagnosisModel",
                table: "DiagnosisModel",
                column: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_DiagnosisModel_Inspections_InspectionModelId",
                table: "DiagnosisModel",
                column: "InspectionModelId",
                principalTable: "Inspections",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionsConsultations_InspectionCommentModel_RootComment~",
                table: "InspectionsConsultations",
                column: "RootCommentId",
                principalTable: "InspectionCommentModel",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionsConsultations_Inspections_InspectionModelId",
                table: "InspectionsConsultations",
                column: "InspectionModelId",
                principalTable: "Inspections",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_InspectionsConsultations_Spacialities_SpecialityId",
                table: "InspectionsConsultations",
                column: "SpecialityId",
                principalTable: "Spacialities",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
