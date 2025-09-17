using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlgoNest.Migrations
{
    /// <inheritdoc />
    public partial class Initial124 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comment_Comment_ParentCommentId",
                schema: "co",
                table: "Comment");

            migrationBuilder.DropIndex(
                name: "IX_Comment_ParentCommentId",
                schema: "co",
                table: "Comment");

            migrationBuilder.DropColumn(
                name: "ParentCommentId",
                schema: "co",
                table: "Comment");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "ParentCommentId",
                schema: "co",
                table: "Comment",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Comment_ParentCommentId",
                schema: "co",
                table: "Comment",
                column: "ParentCommentId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_Comment_ParentCommentId",
                schema: "co",
                table: "Comment",
                column: "ParentCommentId",
                principalSchema: "co",
                principalTable: "Comment",
                principalColumn: "CommentId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
