using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BookBridge.Migrations
{
    /// <inheritdoc />
    public partial class DropNewsletterExchangeAndAddTriggers : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "ExchangeRequests");

            migrationBuilder.DropTable(
                name: "NewsletterSubscriptions");

            // Drop existing triggers if present so the migration is safe to re-run
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS [dbo].[TR_BorrowRequests_UpdateBookStatus];");

            // EXEC(...) guarantees CREATE TRIGGER is the first statement in its SQL batch,
            // both during EF Core MigrateAsync() and in generated SQL migration scripts.
            migrationBuilder.Sql(@"
EXEC(N'
CREATE TRIGGER [dbo].[TR_BorrowRequests_UpdateBookStatus]
ON [dbo].[BorrowRequests]
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    -- Skip work if Status column was not part of the UPDATE statement.
    IF NOT UPDATE([Status])
        RETURN;

    -- Handle multiple updated rows in one set-based statement.
    -- When Status becomes Approved (1) -> Book.Status = Borrowed (1).
    -- When Status becomes Completed (4) -> Book.Status = Available (0).
    UPDATE b
    SET b.[Status] = CASE
                        WHEN changed.NewStatus = 1 THEN 1 -- Borrowed
                        WHEN changed.NewStatus = 4 THEN 0 -- Available
                     END,
        b.[UpdatedAt] = GETUTCDATE()
    FROM [dbo].[Books] b
    INNER JOIN (
        SELECT
            i.[BookId],
            -- If one UPDATE sets both Approved (1) and Completed (4) on the same book,
            -- keep the book Borrowed (1).
            CASE
                WHEN MAX(CASE WHEN i.[Status] = 1 THEN 1 ELSE 0 END) = 1 THEN 1
                ELSE 4
            END AS NewStatus
        FROM inserted i
        INNER JOIN deleted d ON i.[Id] = d.[Id]
        WHERE i.[Status] <> d.[Status]
          AND i.[Status] IN (1, 4)
        GROUP BY i.[BookId]
    ) changed ON b.[Id] = changed.[BookId];
END;
');");

            migrationBuilder.Sql("DROP TRIGGER IF EXISTS [dbo].[TR_Reviews_RecalculateUserRating];");
            migrationBuilder.Sql(@"
EXEC(N'
CREATE TRIGGER [dbo].[TR_Reviews_RecalculateUserRating]
ON [dbo].[Reviews]
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    -- Collect all distinct users affected by insert, update (even changing ReviewedUserId), or delete.
    ;WITH AffectedUsers AS (
        SELECT [ReviewedUserId] AS UserId FROM inserted WHERE [ReviewedUserId] IS NOT NULL
        UNION
        SELECT [ReviewedUserId] AS UserId FROM deleted WHERE [ReviewedUserId] IS NOT NULL
    ),
    UserStats AS (
        SELECT
            r.[ReviewedUserId] AS UserId,
            AVG(CAST(r.[Rating] AS FLOAT)) AS AvgRating,
            COUNT(*) AS TotalCount
        FROM [dbo].[Reviews] r
        INNER JOIN AffectedUsers a ON r.[ReviewedUserId] = a.UserId
        GROUP BY r.[ReviewedUserId]
    )
    UPDATE u
    SET u.[AverageRating] = ISNULL(s.AvgRating, 0),
        u.[TotalRatings] = ISNULL(s.TotalCount, 0)
    FROM [dbo].[AspNetUsers] u
    INNER JOIN AffectedUsers a ON u.[Id] = a.UserId
    LEFT JOIN UserStats s ON u.[Id] = s.UserId;
END;
');");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS [dbo].[TR_BorrowRequests_UpdateBookStatus];");
            migrationBuilder.Sql("DROP TRIGGER IF EXISTS [dbo].[TR_Reviews_RecalculateUserRating];");

            migrationBuilder.CreateTable(
                name: "ExchangeRequests",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OfferedBookId = table.Column<int>(type: "int", nullable: true),
                    RequestedBookId = table.Column<int>(type: "int", nullable: false),
                    RequesterId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    CreatedAt = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Message = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    Status = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ExchangeRequests", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ExchangeRequests_AspNetUsers_RequesterId",
                        column: x => x.RequesterId,
                        principalTable: "AspNetUsers",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExchangeRequests_Books_OfferedBookId",
                        column: x => x.OfferedBookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_ExchangeRequests_Books_RequestedBookId",
                        column: x => x.RequestedBookId,
                        principalTable: "Books",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "NewsletterSubscriptions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    SubscribedAt = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NewsletterSubscriptions", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRequests_OfferedBookId",
                table: "ExchangeRequests",
                column: "OfferedBookId");

            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRequests_RequestedBookId",
                table: "ExchangeRequests",
                column: "RequestedBookId");

            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRequests_RequesterId",
                table: "ExchangeRequests",
                column: "RequesterId");
        }
    }
}
