using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ServiceManagementAPI.Migrations
{
    /// <inheritdoc />
    public partial class changeWrokOrderIdToWorkOrderId : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkNotes_WorkOrders_WrokOrderId",
                table: "WorkNotes");

            migrationBuilder.RenameColumn(
                name: "WrokOrderId",
                table: "WorkNotes",
                newName: "WorkOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkNotes_WrokOrderId",
                table: "WorkNotes",
                newName: "IX_WorkNotes_WorkOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkNotes_WorkOrders_WorkOrderId",
                table: "WorkNotes",
                column: "WorkOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkNotes_WorkOrders_WorkOrderId",
                table: "WorkNotes");

            migrationBuilder.RenameColumn(
                name: "WorkOrderId",
                table: "WorkNotes",
                newName: "WrokOrderId");

            migrationBuilder.RenameIndex(
                name: "IX_WorkNotes_WorkOrderId",
                table: "WorkNotes",
                newName: "IX_WorkNotes_WrokOrderId");

            migrationBuilder.AddForeignKey(
                name: "FK_WorkNotes_WorkOrders_WrokOrderId",
                table: "WorkNotes",
                column: "WrokOrderId",
                principalTable: "WorkOrders",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
