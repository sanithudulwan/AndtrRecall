
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Medical_Device_Safety_Recall.Migrations
{
    public partial class InitialCreate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Rename the existing table instead of creating a new one.
            migrationBuilder.RenameTable(
                name: "SharedFindings",
                newName: "Shares");

            // Rename existing indexes.
            migrationBuilder.RenameIndex(
                name: "IX_SharedFindings_CustomerId",
                table: "Shares",
                newName: "IX_Shares_CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_SharedFindings_RiskReviewId",
                table: "Shares",
                newName: "IX_Shares_RiskReviewId");

            // Rename the primary key constraint.
            migrationBuilder.Sql(
                "EXEC sp_rename N'dbo.PK_SharedFindings', N'PK_Shares', N'OBJECT';");

            // Rename foreign key constraints.
            migrationBuilder.Sql(
                "EXEC sp_rename N'dbo.FK_SharedFindings_Reviews_RiskReviewId', N'FK_Shares_Reviews_RiskReviewId', N'OBJECT';");

            migrationBuilder.Sql(
                "EXEC sp_rename N'dbo.FK_SharedFindings_AspNetUsers_CustomerId', N'FK_Shares_AspNetUsers_CustomerId', N'OBJECT';");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Restore the original foreign key names.
            migrationBuilder.Sql(
                "EXEC sp_rename N'dbo.FK_Shares_Reviews_RiskReviewId', N'FK_SharedFindings_Reviews_RiskReviewId', N'OBJECT';");

            migrationBuilder.Sql(
                "EXEC sp_rename N'dbo.FK_Shares_AspNetUsers_CustomerId', N'FK_SharedFindings_AspNetUsers_CustomerId', N'OBJECT';");

            // Restore the original primary key name.
            migrationBuilder.Sql(
                "EXEC sp_rename N'dbo.PK_Shares', N'PK_SharedFindings', N'OBJECT';");

            // Restore the original index names.
            migrationBuilder.RenameIndex(
                name: "IX_Shares_CustomerId",
                table: "Shares",
                newName: "IX_SharedFindings_CustomerId");

            migrationBuilder.RenameIndex(
                name: "IX_Shares_RiskReviewId",
                table: "Shares",
                newName: "IX_SharedFindings_RiskReviewId");

            // Restore the original table name.
            migrationBuilder.RenameTable(
                name: "Shares",
                newName: "SharedFindings");
        }
    }
}
