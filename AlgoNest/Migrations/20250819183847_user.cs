using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace AlgoNest.Migrations
{
    /// <inheritdoc />
    public partial class user : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<Guid>(
                name: "PostId1",
                schema: "Re",
                table: "Reaction",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                schema: "Re",
                table: "Reaction",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId",
                schema: "po",
                table: "Posts",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "PostId1",
                schema: "co",
                table: "Comment",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.AddColumn<Guid>(
                name: "UserId1",
                schema: "co",
                table: "Comment",
                type: "uniqueidentifier",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_Reaction_PostId1",
                schema: "Re",
                table: "Reaction",
                column: "PostId1");

            migrationBuilder.CreateIndex(
                name: "IX_Reaction_UserId1",
                schema: "Re",
                table: "Reaction",
                column: "UserId1");

            migrationBuilder.CreateIndex(
                name: "IX_Posts_UserId",
                schema: "po",
                table: "Posts",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_PostId1",
                schema: "co",
                table: "Comment",
                column: "PostId1");

            migrationBuilder.CreateIndex(
                name: "IX_Comment_UserId1",
                schema: "co",
                table: "Comment",
                column: "UserId1");

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_Posts_PostId1",
                schema: "co",
                table: "Comment",
                column: "PostId1",
                principalSchema: "po",
                principalTable: "Posts",
                principalColumn: "PostId");

            migrationBuilder.AddForeignKey(
                name: "FK_Comment_User_UserId1",
                schema: "co",
                table: "Comment",
                column: "UserId1",
                principalSchema: "US",
                principalTable: "User",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Posts_User_UserId",
                schema: "po",
                table: "Posts",
                column: "UserId",
                principalSchema: "US",
                principalTable: "User",
                principalColumn: "UserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reaction_Posts_PostId1",
                schema: "Re",
                table: "Reaction",
                column: "PostId1",
                principalSchema: "po",
                principalTable: "Posts",
                principalColumn: "PostId");

            migrationBuilder.AddForeignKey(
                name: "FK_Reaction_User_UserId1",
                schema: "Re",
                table: "Reaction",
                column: "UserId1",
                principalSchema: "US",
                principalTable: "User",
                principalColumn: "UserId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Comment_Posts_PostId1",
                schema: "co",
                table: "Comment");

            migrationBuilder.DropForeignKey(
                name: "FK_Comment_User_UserId1",
                schema: "co",
                table: "Comment");

            migrationBuilder.DropForeignKey(
                name: "FK_Posts_User_UserId",
                schema: "po",
                table: "Posts");

            migrationBuilder.DropForeignKey(
                name: "FK_Reaction_Posts_PostId1",
                schema: "Re",
                table: "Reaction");

            migrationBuilder.DropForeignKey(
                name: "FK_Reaction_User_UserId1",
                schema: "Re",
                table: "Reaction");

            migrationBuilder.DropIndex(
                name: "IX_Reaction_PostId1",
                schema: "Re",
                table: "Reaction");

            migrationBuilder.DropIndex(
                name: "IX_Reaction_UserId1",
                schema: "Re",
                table: "Reaction");

            migrationBuilder.DropIndex(
                name: "IX_Posts_UserId",
                schema: "po",
                table: "Posts");

            migrationBuilder.DropIndex(
                name: "IX_Comment_PostId1",
                schema: "co",
                table: "Comment");

            migrationBuilder.DropIndex(
                name: "IX_Comment_UserId1",
                schema: "co",
                table: "Comment");

            migrationBuilder.DropColumn(
                name: "PostId1",
                schema: "Re",
                table: "Reaction");

            migrationBuilder.DropColumn(
                name: "UserId1",
                schema: "Re",
                table: "Reaction");

            migrationBuilder.DropColumn(
                name: "UserId",
                schema: "po",
                table: "Posts");

            migrationBuilder.DropColumn(
                name: "PostId1",
                schema: "co",
                table: "Comment");

            migrationBuilder.DropColumn(
                name: "UserId1",
                schema: "co",
                table: "Comment");
        }
    }
}
