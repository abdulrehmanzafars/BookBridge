-- ============================================================
--  BookBridge Database Script
--  Generated from EF Core Migrations (.NET 10 / EF Core 10)
--  Creates BookBridgeDb, all tables, __EFMigrationsHistory,
--  both SQL Server triggers, and valid sample data.
--  Run this in SSMS or sqlcmd on SQL Server.
-- ============================================================

USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = N'BookBridgeDb')
BEGIN
    ALTER DATABASE [BookBridgeDb] SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE [BookBridgeDb];
END;
GO

CREATE DATABASE [BookBridgeDb];
GO

USE [BookBridgeDb];
GO

SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

-- ============================================================
--  EF Core Migrations Schema + Seeded Categories + Triggers
-- ============================================================

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
CREATE TABLE [AspNetRoles] (
    [Id] nvarchar(450) NOT NULL,
    [Name] nvarchar(256) NULL,
    [NormalizedName] nvarchar(256) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoles] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetUsers] (
    [Id] nvarchar(450) NOT NULL,
    [FullName] nvarchar(max) NOT NULL,
    [ProfilePicture] nvarchar(max) NULL,
    [Address] nvarchar(max) NULL,
    [City] nvarchar(max) NULL,
    [CNIC] nvarchar(max) NULL,
    [IsVerified] bit NOT NULL,
    [IsBanned] bit NOT NULL,
    [BanReason] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [LastActive] datetime2 NULL,
    [WalletBalance] decimal(18,2) NOT NULL,
    [AverageRating] float NOT NULL,
    [TotalRatings] int NOT NULL,
    [UserName] nvarchar(256) NULL,
    [NormalizedUserName] nvarchar(256) NULL,
    [Email] nvarchar(256) NULL,
    [NormalizedEmail] nvarchar(256) NULL,
    [EmailConfirmed] bit NOT NULL,
    [PasswordHash] nvarchar(max) NULL,
    [SecurityStamp] nvarchar(max) NULL,
    [ConcurrencyStamp] nvarchar(max) NULL,
    [PhoneNumber] nvarchar(max) NULL,
    [PhoneNumberConfirmed] bit NOT NULL,
    [TwoFactorEnabled] bit NOT NULL,
    [LockoutEnd] datetimeoffset NULL,
    [LockoutEnabled] bit NOT NULL,
    [AccessFailedCount] int NOT NULL,
    CONSTRAINT [PK_AspNetUsers] PRIMARY KEY ([Id])
);

CREATE TABLE [Categories] (
    [Id] int NOT NULL IDENTITY,
    [Name] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Icon] nvarchar(max) NULL,
    [BookCount] int NOT NULL,
    CONSTRAINT [PK_Categories] PRIMARY KEY ([Id])
);

CREATE TABLE [AspNetRoleClaims] (
    [Id] int NOT NULL IDENTITY,
    [RoleId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetRoleClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetRoleClaims_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserClaims] (
    [Id] int NOT NULL IDENTITY,
    [UserId] nvarchar(450) NOT NULL,
    [ClaimType] nvarchar(max) NULL,
    [ClaimValue] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserClaims] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_AspNetUserClaims_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserLogins] (
    [LoginProvider] nvarchar(450) NOT NULL,
    [ProviderKey] nvarchar(450) NOT NULL,
    [ProviderDisplayName] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserLogins] PRIMARY KEY ([LoginProvider], [ProviderKey]),
    CONSTRAINT [FK_AspNetUserLogins_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserRoles] (
    [UserId] nvarchar(450) NOT NULL,
    [RoleId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_AspNetUserRoles] PRIMARY KEY ([UserId], [RoleId]),
    CONSTRAINT [FK_AspNetUserRoles_AspNetRoles_RoleId] FOREIGN KEY ([RoleId]) REFERENCES [AspNetRoles] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_AspNetUserRoles_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [AspNetUserTokens] (
    [UserId] nvarchar(450) NOT NULL,
    [LoginProvider] nvarchar(450) NOT NULL,
    [Name] nvarchar(450) NOT NULL,
    [Value] nvarchar(max) NULL,
    CONSTRAINT [PK_AspNetUserTokens] PRIMARY KEY ([UserId], [LoginProvider], [Name]),
    CONSTRAINT [FK_AspNetUserTokens_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Notifications] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Body] nvarchar(max) NOT NULL,
    [Link] nvarchar(max) NULL,
    [Type] nvarchar(max) NOT NULL,
    [IsRead] bit NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_Notifications] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Notifications_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Reports] (
    [Id] int NOT NULL IDENTITY,
    [Reason] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NULL,
    [Status] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ReporterId] nvarchar(450) NOT NULL,
    [ReportedUserId] nvarchar(max) NULL,
    [ReportedBookId] int NULL,
    CONSTRAINT [PK_Reports] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Reports_AspNetUsers_ReporterId] FOREIGN KEY ([ReporterId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [SupportTickets] (
    [Id] int NOT NULL IDENTITY,
    [Subject] nvarchar(max) NOT NULL,
    [Description] nvarchar(max) NOT NULL,
    [Status] nvarchar(max) NOT NULL,
    [Priority] nvarchar(max) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ResolvedAt] datetime2 NULL,
    [AdminReply] nvarchar(max) NULL,
    [UserId] nvarchar(450) NOT NULL,
    CONSTRAINT [PK_SupportTickets] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_SupportTickets_AspNetUsers_UserId] FOREIGN KEY ([UserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Books] (
    [Id] int NOT NULL IDENTITY,
    [Title] nvarchar(max) NOT NULL,
    [Author] nvarchar(max) NOT NULL,
    [ISBN] nvarchar(max) NULL,
    [Description] nvarchar(max) NULL,
    [Publisher] nvarchar(max) NULL,
    [PublishedYear] int NULL,
    [Language] nvarchar(max) NOT NULL,
    [Pages] int NULL,
    [Condition] int NOT NULL,
    [TransactionType] int NOT NULL,
    [Status] int NOT NULL,
    [Price] decimal(18,2) NULL,
    [DepositAmount] decimal(18,2) NULL,
    [BorrowDurationDays] int NULL,
    [Location] nvarchar(max) NULL,
    [City] nvarchar(max) NULL,
    [IsFeatured] bit NOT NULL,
    [ViewCount] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NOT NULL,
    [OwnerId] nvarchar(450) NOT NULL,
    [CategoryId] int NOT NULL,
    CONSTRAINT [PK_Books] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Books_AspNetUsers_OwnerId] FOREIGN KEY ([OwnerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Books_Categories_CategoryId] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [BookImages] (
    [Id] int NOT NULL IDENTITY,
    [ImagePath] nvarchar(max) NOT NULL,
    [IsPrimary] bit NOT NULL,
    [BookId] int NOT NULL,
    CONSTRAINT [PK_BookImages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_BookImages_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [BorrowRequests] (
    [Id] int NOT NULL IDENTITY,
    [RequestedAt] datetime2 NOT NULL,
    [ApprovedAt] datetime2 NULL,
    [BorrowedAt] datetime2 NULL,
    [DueDate] datetime2 NULL,
    [ReturnedAt] datetime2 NULL,
    [Status] int NOT NULL,
    [BorrowDays] int NOT NULL,
    [Message] nvarchar(max) NULL,
    [RejectionReason] nvarchar(max) NULL,
    [IsLate] bit NOT NULL,
    [BorrowerId] nvarchar(450) NOT NULL,
    [OwnerId] nvarchar(450) NOT NULL,
    [BookId] int NOT NULL,
    CONSTRAINT [PK_BorrowRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_BorrowRequests_AspNetUsers_BorrowerId] FOREIGN KEY ([BorrowerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_BorrowRequests_AspNetUsers_OwnerId] FOREIGN KEY ([OwnerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_BorrowRequests_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Conversations] (
    [Id] int NOT NULL IDENTITY,
    [CreatedAt] datetime2 NOT NULL,
    [LastMessageAt] datetime2 NULL,
    [User1Id] nvarchar(450) NOT NULL,
    [User2Id] nvarchar(450) NOT NULL,
    [BookId] int NULL,
    CONSTRAINT [PK_Conversations] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Conversations_AspNetUsers_User1Id] FOREIGN KEY ([User1Id]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Conversations_AspNetUsers_User2Id] FOREIGN KEY ([User2Id]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Conversations_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id])
);

CREATE TABLE [ExchangeRequests] (
    [Id] int NOT NULL IDENTITY,
    [Status] int NOT NULL,
    [Message] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [RequesterId] nvarchar(450) NOT NULL,
    [RequestedBookId] int NOT NULL,
    [OfferedBookId] int NULL,
    CONSTRAINT [PK_ExchangeRequests] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_ExchangeRequests_AspNetUsers_RequesterId] FOREIGN KEY ([RequesterId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ExchangeRequests_Books_OfferedBookId] FOREIGN KEY ([OfferedBookId]) REFERENCES [Books] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_ExchangeRequests_Books_RequestedBookId] FOREIGN KEY ([RequestedBookId]) REFERENCES [Books] ([Id]) ON DELETE NO ACTION
);

CREATE TABLE [Reviews] (
    [Id] int NOT NULL IDENTITY,
    [Rating] int NOT NULL,
    [Comment] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [ReviewerId] nvarchar(450) NOT NULL,
    [ReviewedUserId] nvarchar(450) NOT NULL,
    [BookId] int NULL,
    CONSTRAINT [PK_Reviews] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Reviews_AspNetUsers_ReviewedUserId] FOREIGN KEY ([ReviewedUserId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Reviews_AspNetUsers_ReviewerId] FOREIGN KEY ([ReviewerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Reviews_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id])
);

CREATE TABLE [Transactions] (
    [Id] int NOT NULL IDENTITY,
    [Type] int NOT NULL,
    [Status] int NOT NULL,
    [Amount] decimal(18,2) NOT NULL,
    [StripePaymentIntentId] nvarchar(max) NULL,
    [PaymentMethod] nvarchar(max) NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CompletedAt] datetime2 NULL,
    [Notes] nvarchar(max) NULL,
    [BuyerId] nvarchar(450) NOT NULL,
    [SellerId] nvarchar(450) NOT NULL,
    [BookId] int NOT NULL,
    CONSTRAINT [PK_Transactions] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Transactions_AspNetUsers_BuyerId] FOREIGN KEY ([BuyerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Transactions_AspNetUsers_SellerId] FOREIGN KEY ([SellerId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE NO ACTION,
    CONSTRAINT [FK_Transactions_Books_BookId] FOREIGN KEY ([BookId]) REFERENCES [Books] ([Id]) ON DELETE CASCADE
);

CREATE TABLE [Messages] (
    [Id] int NOT NULL IDENTITY,
    [Content] nvarchar(max) NOT NULL,
    [ImagePath] nvarchar(max) NULL,
    [IsRead] bit NOT NULL,
    [SentAt] datetime2 NOT NULL,
    [SenderId] nvarchar(450) NOT NULL,
    [ConversationId] int NOT NULL,
    CONSTRAINT [PK_Messages] PRIMARY KEY ([Id]),
    CONSTRAINT [FK_Messages_AspNetUsers_SenderId] FOREIGN KEY ([SenderId]) REFERENCES [AspNetUsers] ([Id]) ON DELETE CASCADE,
    CONSTRAINT [FK_Messages_Conversations_ConversationId] FOREIGN KEY ([ConversationId]) REFERENCES [Conversations] ([Id]) ON DELETE CASCADE
);

IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BookCount', N'Description', N'Icon', N'Name') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] ON;
INSERT INTO [Categories] ([Id], [BookCount], [Description], [Icon], [Name])
VALUES (1, 0, N'Novels, stories, and literary fiction', N'bi-book', N'Fiction'),
(2, 0, N'Biographies, self-help, and real-world stories', N'bi-journal-text', N'Non-Fiction'),
(3, 0, N'Computing, engineering, and sciences', N'bi-cpu', N'Science & Technology'),
(4, 0, N'Finance, marketing, and entrepreneurship', N'bi-briefcase', N'Business'),
(5, 0, N'Textbooks and study materials', N'bi-mortarboard', N'Academic'),
(6, 0, N'Books for kids and young readers', N'bi-star', N'Children'),
(7, 0, N'Historical events and civilizations', N'bi-hourglass', N'History'),
(8, 0, N'Spiritual and philosophical works', N'bi-heart', N'Religion & Philosophy'),
(9, 0, N'Art, architecture, and creative design', N'bi-palette', N'Arts & Design'),
(10, 0, N'Medicine, fitness, and mental health', N'bi-heart-pulse', N'Health & Wellness');
IF EXISTS (SELECT * FROM [sys].[identity_columns] WHERE [name] IN (N'Id', N'BookCount', N'Description', N'Icon', N'Name') AND [object_id] = OBJECT_ID(N'[Categories]'))
    SET IDENTITY_INSERT [Categories] OFF;

CREATE INDEX [IX_AspNetRoleClaims_RoleId] ON [AspNetRoleClaims] ([RoleId]);

CREATE UNIQUE INDEX [RoleNameIndex] ON [AspNetRoles] ([NormalizedName]) WHERE [NormalizedName] IS NOT NULL;

CREATE INDEX [IX_AspNetUserClaims_UserId] ON [AspNetUserClaims] ([UserId]);

CREATE INDEX [IX_AspNetUserLogins_UserId] ON [AspNetUserLogins] ([UserId]);

CREATE INDEX [IX_AspNetUserRoles_RoleId] ON [AspNetUserRoles] ([RoleId]);

CREATE INDEX [EmailIndex] ON [AspNetUsers] ([NormalizedEmail]);

CREATE UNIQUE INDEX [UserNameIndex] ON [AspNetUsers] ([NormalizedUserName]) WHERE [NormalizedUserName] IS NOT NULL;

CREATE INDEX [IX_BookImages_BookId] ON [BookImages] ([BookId]);

CREATE INDEX [IX_Books_CategoryId] ON [Books] ([CategoryId]);

CREATE INDEX [IX_Books_OwnerId] ON [Books] ([OwnerId]);

CREATE INDEX [IX_Books_Status] ON [Books] ([Status]);

CREATE INDEX [IX_Books_TransactionType] ON [Books] ([TransactionType]);

CREATE INDEX [IX_BorrowRequests_BookId] ON [BorrowRequests] ([BookId]);

CREATE INDEX [IX_BorrowRequests_BorrowerId] ON [BorrowRequests] ([BorrowerId]);

CREATE INDEX [IX_BorrowRequests_OwnerId] ON [BorrowRequests] ([OwnerId]);

CREATE INDEX [IX_Conversations_BookId] ON [Conversations] ([BookId]);

CREATE INDEX [IX_Conversations_User1Id] ON [Conversations] ([User1Id]);

CREATE INDEX [IX_Conversations_User2Id] ON [Conversations] ([User2Id]);

CREATE INDEX [IX_ExchangeRequests_OfferedBookId] ON [ExchangeRequests] ([OfferedBookId]);

CREATE INDEX [IX_ExchangeRequests_RequestedBookId] ON [ExchangeRequests] ([RequestedBookId]);

CREATE INDEX [IX_ExchangeRequests_RequesterId] ON [ExchangeRequests] ([RequesterId]);

CREATE INDEX [IX_Messages_ConversationId] ON [Messages] ([ConversationId]);

CREATE INDEX [IX_Messages_SenderId] ON [Messages] ([SenderId]);

CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);

CREATE INDEX [IX_Reports_ReporterId] ON [Reports] ([ReporterId]);

CREATE INDEX [IX_Reviews_BookId] ON [Reviews] ([BookId]);

CREATE INDEX [IX_Reviews_ReviewedUserId] ON [Reviews] ([ReviewedUserId]);

CREATE INDEX [IX_Reviews_ReviewerId] ON [Reviews] ([ReviewerId]);

CREATE INDEX [IX_SupportTickets_UserId] ON [SupportTickets] ([UserId]);

CREATE INDEX [IX_Transactions_BookId] ON [Transactions] ([BookId]);

CREATE INDEX [IX_Transactions_BuyerId] ON [Transactions] ([BuyerId]);

CREATE INDEX [IX_Transactions_SellerId] ON [Transactions] ([SellerId]);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260515193909_InitialCreate', N'10.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
CREATE TABLE [NewsletterSubscriptions] (
    [Id] int NOT NULL IDENTITY,
    [Email] nvarchar(max) NOT NULL,
    [SubscribedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_NewsletterSubscriptions] PRIMARY KEY ([Id])
);

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20260602184041_AddNewsletterSubscription', N'10.0.0');

COMMIT;
GO

BEGIN TRANSACTION;
DROP TABLE [ExchangeRequests];

DROP TABLE [NewsletterSubscriptions];

DROP TRIGGER IF EXISTS [dbo].[TR_BorrowRequests_UpdateBookStatus];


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
');

DROP TRIGGER IF EXISTS [dbo].[TR_Reviews_RecalculateUserRating];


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
');

INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
VALUES (N'20261226100515_DropNewsletterExchangeAndAddTriggers', N'10.0.0');

COMMIT;
GO

-- ============================================================
--  Sample Data (Roles, Users with real Identity hashes, Books,
--  Borrow Requests, and Reviews)
--  Note: Categories (10 rows) are already seeded by InitialCreate above.
-- ============================================================

-- 1. Roles (Admin and User only)
DECLARE @AdminRoleId NVARCHAR(450) = N'11111111-1111-1111-1111-111111111111';
DECLARE @UserRoleId  NVARCHAR(450) = N'22222222-2222-2222-2222-222222222222';

INSERT INTO [AspNetRoles] ([Id], [Name], [NormalizedName], [ConcurrencyStamp]) VALUES
(@AdminRoleId, N'Admin', N'ADMIN', NEWID()),
(@UserRoleId,  N'User',  N'USER',  NEWID());

-- 2. Sample Accounts (real ASP.NET Core Identity PasswordHasher<ApplicationUser> hashes)
--    admin@bookbridge.com / Admin@123456 (Admin)
--    ahmed@example.com    / User@123456  (User)
--    sara@example.com     / User@123456  (User)
--    usman@example.com    / User@123456  (User)
DECLARE @AdminId NVARCHAR(450) = N'aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa';
DECLARE @AhmedId NVARCHAR(450) = N'bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb';
DECLARE @SaraId  NVARCHAR(450) = N'cccccccc-cccc-cccc-cccc-cccccccccccc';
DECLARE @UsmanId NVARCHAR(450) = N'dddddddd-dddd-dddd-dddd-dddddddddddd';

INSERT INTO [AspNetUsers] (
    [Id], [FullName], [ProfilePicture], [Address], [City], [CNIC],
    [IsVerified], [IsBanned], [BanReason], [CreatedAt], [LastActive],
    [WalletBalance], [AverageRating], [TotalRatings],
    [UserName], [NormalizedUserName], [Email], [NormalizedEmail],
    [EmailConfirmed], [PasswordHash], [SecurityStamp], [ConcurrencyStamp],
    [PhoneNumber], [PhoneNumberConfirmed], [TwoFactorEnabled],
    [LockoutEnd], [LockoutEnabled], [AccessFailedCount]
) VALUES
(
    @AdminId, N'BookBridge Admin', NULL, N'BookBridge HQ', N'Lahore', NULL,
    1, 0, NULL, GETUTCDATE(), NULL,
    0.00, 0, 0,
    N'admin@bookbridge.com', N'ADMIN@BOOKBRIDGE.COM', N'admin@bookbridge.com', N'ADMIN@BOOKBRIDGE.COM',
    1, N'AQAAAAIAAYagAAAAEEEpX/huNPUUlHfPlVh1u5HJQafUy7qd9hTUBK0NpVZv8sog1XLaFi04kqGe/e1fiw==', NEWID(), NEWID(),
    NULL, 0, 0,
    NULL, 1, 0
),
(
    @AhmedId, N'Ahmed Khan', NULL, N'Model Town', N'Lahore', NULL,
    1, 0, NULL, GETUTCDATE(), NULL,
    500.00, 0, 0,
    N'ahmed@example.com', N'AHMED@EXAMPLE.COM', N'ahmed@example.com', N'AHMED@EXAMPLE.COM',
    1, N'AQAAAAIAAYagAAAAEHnxpfWUNfWbpJDAzygSCf/bQB6DdGCWT4k+s2w9nPAFDsEfpapUD5Ks9qKTmybH1Q==', NEWID(), NEWID(),
    N'0300-1111111', 0, 0,
    NULL, 1, 0
),
(
    @SaraId, N'Sara Malik', NULL, N'Clifton', N'Karachi', NULL,
    1, 0, NULL, GETUTCDATE(), NULL,
    250.00, 0, 0,
    N'sara@example.com', N'SARA@EXAMPLE.COM', N'sara@example.com', N'SARA@EXAMPLE.COM',
    1, N'AQAAAAIAAYagAAAAEPySiJl8mz+pjckoM226/aCPv5sqoJfmA6hbbYm2spQZ/f9gsdLwkGbrIm/b/cRlXw==', NEWID(), NEWID(),
    N'0300-2222222', 0, 0,
    NULL, 1, 0
),
(
    @UsmanId, N'Usman Tariq', NULL, N'F-8', N'Islamabad', NULL,
    1, 0, NULL, GETUTCDATE(), NULL,
    100.00, 0, 0,
    N'usman@example.com', N'USMAN@EXAMPLE.COM', N'usman@example.com', N'USMAN@EXAMPLE.COM',
    1, N'AQAAAAIAAYagAAAAEPxv9Ggi/wG09ZfZsJx9ShQHg9C1k2U2Ikz3A2EGHs04cKKLbbxt8cFZXFjc9UFGRw==', NEWID(), NEWID(),
    N'0300-3333333', 0, 0,
    NULL, 1, 0
);

INSERT INTO [AspNetUserRoles] ([UserId], [RoleId]) VALUES
(@AdminId, @AdminRoleId),
(@AhmedId, @UserRoleId),
(@SaraId,  @UserRoleId),
(@UsmanId, @UserRoleId);

-- 3. Sample Books (all 4 TransactionTypes: Sell=0, Donate=1, Borrow=2, Exchange=3)
DECLARE @FictionCatId  INT = (SELECT [Id] FROM [Categories] WHERE [Name] = N'Fiction');
DECLARE @BusinessCatId INT = (SELECT [Id] FROM [Categories] WHERE [Name] = N'Business');
DECLARE @AcademicCatId INT = (SELECT [Id] FROM [Categories] WHERE [Name] = N'Academic');
DECLARE @ScienceCatId  INT = (SELECT [Id] FROM [Categories] WHERE [Name] = N'Science & Technology');

-- Book 1: Sell
INSERT INTO [Books] ([Title],[Author],[ISBN],[Description],[Publisher],[PublishedYear],[Language],[Pages],[Condition],[TransactionType],[Status],[Price],[DepositAmount],[BorrowDurationDays],[Location],[City],[IsFeatured],[ViewCount],[CreatedAt],[UpdatedAt],[OwnerId],[CategoryId])
VALUES (N'The Alchemist', N'Paulo Coelho', N'9780062315007', N'A classic novel about following your dreams.', N'HarperOne', 1988, N'English', 208, 1, 0, 0, 350.00, NULL, NULL, N'Model Town', N'Lahore', 1, 12, GETUTCDATE(), GETUTCDATE(), @AhmedId, @FictionCatId);
DECLARE @BookSell1Id INT = SCOPE_IDENTITY();

-- Book 2: Borrow (will be borrowed by Sara via BorrowRequest trigger below)
INSERT INTO [Books] ([Title],[Author],[ISBN],[Description],[Publisher],[PublishedYear],[Language],[Pages],[Condition],[TransactionType],[Status],[Price],[DepositAmount],[BorrowDurationDays],[Location],[City],[IsFeatured],[ViewCount],[CreatedAt],[UpdatedAt],[OwnerId],[CategoryId])
VALUES (N'Atomic Habits', N'James Clear', N'9780735211292', N'Practical guide to building good habits and breaking bad ones.', N'Avery', 2018, N'English', 320, 0, 2, 0, NULL, 200.00, 14, N'Model Town', N'Lahore', 1, 20, GETUTCDATE(), GETUTCDATE(), @AhmedId, @BusinessCatId);
DECLARE @BookBorrow1Id INT = SCOPE_IDENTITY();

-- Book 3: Donate (Price is NULL)
INSERT INTO [Books] ([Title],[Author],[ISBN],[Description],[Publisher],[PublishedYear],[Language],[Pages],[Condition],[TransactionType],[Status],[Price],[DepositAmount],[BorrowDurationDays],[Location],[City],[IsFeatured],[ViewCount],[CreatedAt],[UpdatedAt],[OwnerId],[CategoryId])
VALUES (N'Introduction to Python', N'Mark Lutz', NULL, N'Comprehensive Python programming guide for beginners.', N'O''Reilly', 2013, N'English', 550, 2, 1, 0, NULL, NULL, NULL, N'Clifton', N'Karachi', 0, 8, GETUTCDATE(), GETUTCDATE(), @SaraId, @AcademicCatId);
DECLARE @BookDonateId INT = SCOPE_IDENTITY();

-- Book 4: Exchange (Price is NULL)
INSERT INTO [Books] ([Title],[Author],[ISBN],[Description],[Publisher],[PublishedYear],[Language],[Pages],[Condition],[TransactionType],[Status],[Price],[DepositAmount],[BorrowDurationDays],[Location],[City],[IsFeatured],[ViewCount],[CreatedAt],[UpdatedAt],[OwnerId],[CategoryId])
VALUES (N'Rich Dad Poor Dad', N'Robert Kiyosaki', N'9781612680194', N'Financial literacy book available for swapping.', N'Plata', 1997, N'English', 336, 1, 3, 0, NULL, NULL, NULL, N'Clifton', N'Karachi', 0, 15, GETUTCDATE(), GETUTCDATE(), @SaraId, @BusinessCatId);
DECLARE @BookExchangeId INT = SCOPE_IDENTITY();

-- Book 5: Sell
INSERT INTO [Books] ([Title],[Author],[ISBN],[Description],[Publisher],[PublishedYear],[Language],[Pages],[Condition],[TransactionType],[Status],[Price],[DepositAmount],[BorrowDurationDays],[Location],[City],[IsFeatured],[ViewCount],[CreatedAt],[UpdatedAt],[OwnerId],[CategoryId])
VALUES (N'1984', N'George Orwell', N'9780451524935', N'A dystopian masterpiece about surveillance and freedom.', N'Signet', 1949, N'English', 328, 1, 0, 0, 450.00, NULL, NULL, N'F-8', N'Islamabad', 1, 18, GETUTCDATE(), GETUTCDATE(), @UsmanId, @FictionCatId);
DECLARE @BookSell2Id INT = SCOPE_IDENTITY();

-- Book 6: Borrow (available)
INSERT INTO [Books] ([Title],[Author],[ISBN],[Description],[Publisher],[PublishedYear],[Language],[Pages],[Condition],[TransactionType],[Status],[Price],[DepositAmount],[BorrowDurationDays],[Location],[City],[IsFeatured],[ViewCount],[CreatedAt],[UpdatedAt],[OwnerId],[CategoryId])
VALUES (N'Clean Code', N'Robert C. Martin', N'9780132350884', N'Handbook of agile software craftsmanship.', N'Prentice Hall', 2008, N'English', 464, 1, 2, 0, NULL, 300.00, 14, N'F-8', N'Islamabad', 0, 25, GETUTCDATE(), GETUTCDATE(), @UsmanId, @ScienceCatId);
DECLARE @BookBorrow2Id INT = SCOPE_IDENTITY();

-- 4. Sample Borrow Requests
-- Insert as Pending (0), then update Approved (1) so TR_BorrowRequests_UpdateBookStatus sets Book 2 to Borrowed (1).
INSERT INTO [BorrowRequests] ([RequestedAt],[ApprovedAt],[BorrowedAt],[DueDate],[ReturnedAt],[Status],[BorrowDays],[Message],[RejectionReason],[IsLate],[BorrowerId],[OwnerId],[BookId])
VALUES
(GETUTCDATE(), NULL, NULL, NULL, NULL, 0, 14, N'Would love to read Atomic Habits for two weeks!', NULL, 0, @SaraId,  @AhmedId, @BookBorrow1Id);
DECLARE @ActiveBorrowReqId INT = SCOPE_IDENTITY();

UPDATE [BorrowRequests]
SET [Status] = 1, -- Approved -> trigger updates Book.Status to Borrowed (1)
    [ApprovedAt] = GETUTCDATE(),
    [BorrowedAt] = GETUTCDATE(),
    [DueDate] = DATEADD(DAY, 14, GETUTCDATE())
WHERE [Id] = @ActiveBorrowReqId;

INSERT INTO [BorrowRequests] ([RequestedAt],[ApprovedAt],[BorrowedAt],[DueDate],[ReturnedAt],[Status],[BorrowDays],[Message],[RejectionReason],[IsLate],[BorrowerId],[OwnerId],[BookId])
VALUES
(GETUTCDATE(), NULL, NULL, NULL, NULL, 0, 7, N'Can I borrow Clean Code for exam prep?', NULL, 0, @AhmedId, @UsmanId, @BookBorrow2Id);

-- 5. Sample Reviews (TR_Reviews_RecalculateUserRating automatically updates AverageRating & TotalRatings)
INSERT INTO [Reviews] ([Rating],[Comment],[CreatedAt],[ReviewerId],[ReviewedUserId],[BookId]) VALUES
(5, N'Excellent seller! Book was in perfect condition and handed over quickly.', GETUTCDATE(), @AhmedId, @SaraId,  @BookExchangeId),
(4, N'Friendly and helpful book donor. Smooth communication.',                    GETUTCDATE(), @UsmanId, @SaraId,  @BookDonateId),
(5, N'Great lender! Atomic Habits looked brand new.',                              GETUTCDATE(), @SaraId,  @AhmedId, @BookBorrow1Id),
(5, N'Prompt response and fair price for 1984.',                                   GETUTCDATE(), @AhmedId, @UsmanId, @BookSell2Id);

-- 6. Sample Notification
INSERT INTO [Notifications] ([Title],[Body],[Link],[Type],[IsRead],[CreatedAt],[UserId]) VALUES
(N'Welcome to BookBridge!', N'Your account is ready. Start browsing or list your first book.', N'/Books', N'success', 0, GETUTCDATE(), @AdminId);
GO
