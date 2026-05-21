CREATE TABLE [Actors] (
    [ActorId] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Bio] nvarchar(1000) NULL,
    [ProfileImageUrl] nvarchar(500) NULL,
    CONSTRAINT [PK__Actors__57B3EA4BB37E6DF8] PRIMARY KEY ([ActorId])
);
GO


CREATE TABLE [Categories] (
    [CategoryId] int NOT NULL IDENTITY,
    [Name] nvarchar(100) NOT NULL,
    [Description] nvarchar(500) NULL,
    CONSTRAINT [PK__Categori__19093A0B2E3C43C4] PRIMARY KEY ([CategoryId])
);
GO


CREATE TABLE [PromoCodes] (
    [PromoCodeId] int NOT NULL IDENTITY,
    [Code] nvarchar(20) NOT NULL,
    [DiscountPercentage] decimal(5,2) NOT NULL,
    [ExpiryDate] datetime2 NOT NULL,
    [IsActive] bit NOT NULL,
    [UsageLimit] int NULL,
    [CurrentUsage] int NOT NULL,
    CONSTRAINT [PK_PromoCodes] PRIMARY KEY ([PromoCodeId])
);
GO


CREATE TABLE [Users] (
    [UserId] int NOT NULL IDENTITY,
    [FullName] nvarchar(100) NOT NULL,
    [Email] nvarchar(100) NOT NULL,
    [PasswordHash] nvarchar(255) NOT NULL,
    [Role] nvarchar(20) NOT NULL,
    [IsDeleted] bit NOT NULL,
    [CreatedAt] datetime NOT NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__Users__1788CC4CEF16D2F7] PRIMARY KEY ([UserId])
);
GO


CREATE TABLE [Movies] (
    [MovieId] int NOT NULL IDENTITY,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(2000) NULL,
    [ReleaseDate] date NULL,
    [Duration] int NULL,
    [Language] nvarchar(500) NULL,
    [Rating] decimal(3,1) NULL,
    [PosterUrl] nvarchar(500) NULL,
    [Price] decimal(10,2) NOT NULL,
    [Stock] int NOT NULL,
    [CategoryId] int NOT NULL,
    [ImdbId] nvarchar(20) NULL,
    [ImdbRating] decimal(3,1) NULL,
    [ImdbVotes] nvarchar(20) NULL,
    [Director] nvarchar(200) NULL,
    [Writer] nvarchar(200) NULL,
    [Country] nvarchar(500) NULL,
    [Awards] nvarchar(500) NULL,
    [Metascore] nvarchar(10) NULL,
    [Rated] nvarchar(20) NULL,
    [TrailerUrl] nvarchar(500) NULL,
    CONSTRAINT [PK__Movies__4BD2941AE63B058C] PRIMARY KEY ([MovieId]),
    CONSTRAINT [FK_Movies_Categories] FOREIGN KEY ([CategoryId]) REFERENCES [Categories] ([CategoryId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Bookings] (
    [BookingId] int NOT NULL IDENTITY,
    [BookingDate] datetime NOT NULL DEFAULT ((getdate())),
    [TotalAmount] decimal(10,2) NOT NULL,
    [PaymentStatus] nvarchar(20) NOT NULL DEFAULT N'Pending',
    [UserId] int NOT NULL,
    [PromoCodeId] int NULL,
    CONSTRAINT [PK__Bookings__73951AED694D3B52] PRIMARY KEY ([BookingId]),
    CONSTRAINT [FK_Bookings_PromoCodes] FOREIGN KEY ([PromoCodeId]) REFERENCES [PromoCodes] ([PromoCodeId]),
    CONSTRAINT [FK_Bookings_Users] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Notifications] (
    [NotificationId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [Title] nvarchar(200) NOT NULL,
    [Message] nvarchar(500) NOT NULL,
    [IsRead] bit NULL DEFAULT CAST(0 AS bit),
    [CreatedAt] datetime NULL DEFAULT ((getdate())),
    [Type] nvarchar(50) NULL,
    CONSTRAINT [PK__Notifica__20CF2E1289EF9474] PRIMARY KEY ([NotificationId]),
    CONSTRAINT [FK__Notificat__UserI__75A278F5] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId])
);
GO


CREATE TABLE [MovieActors] (
    [MovieId] int NOT NULL,
    [ActorId] int NOT NULL,
    CONSTRAINT [PK__MovieAct__EEA9AABE089D6F2C] PRIMARY KEY ([MovieId], [ActorId]),
    CONSTRAINT [FK_MovieActors_Actors] FOREIGN KEY ([ActorId]) REFERENCES [Actors] ([ActorId]) ON DELETE CASCADE,
    CONSTRAINT [FK_MovieActors_Movies] FOREIGN KEY ([MovieId]) REFERENCES [Movies] ([MovieId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Reviews] (
    [ReviewId] int NOT NULL IDENTITY,
    [Rating] int NOT NULL,
    [Comment] nvarchar(1000) NULL,
    [CreatedAt] datetime NOT NULL DEFAULT ((getdate())),
    [UserId] int NOT NULL,
    [MovieId] int NOT NULL,
    CONSTRAINT [PK__Reviews__74BC79CECE430943] PRIMARY KEY ([ReviewId]),
    CONSTRAINT [FK_Reviews_Movies] FOREIGN KEY ([MovieId]) REFERENCES [Movies] ([MovieId]) ON DELETE CASCADE,
    CONSTRAINT [FK_Reviews_Users] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Showtimes] (
    [ShowtimeId] int NOT NULL IDENTITY,
    [MovieId] int NOT NULL,
    [StartTime] datetime2 NOT NULL,
    [TheaterName] nvarchar(100) NOT NULL,
    [AvailableSeats] int NOT NULL,
    CONSTRAINT [PK_Showtimes] PRIMARY KEY ([ShowtimeId]),
    CONSTRAINT [FK_Showtimes_Movies] FOREIGN KEY ([MovieId]) REFERENCES [Movies] ([MovieId]) ON DELETE CASCADE
);
GO


CREATE TABLE [Watchlist] (
    [WatchlistId] int NOT NULL IDENTITY,
    [UserId] int NOT NULL,
    [MovieId] int NOT NULL,
    [AddedAt] datetime NULL DEFAULT ((getdate())),
    CONSTRAINT [PK__Watchlis__48DE55CB4CFD6341] PRIMARY KEY ([WatchlistId]),
    CONSTRAINT [FK__Watchlist__Movie__71D1E811] FOREIGN KEY ([MovieId]) REFERENCES [Movies] ([MovieId]),
    CONSTRAINT [FK__Watchlist__UserI__70DDC3D8] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId])
);
GO


CREATE TABLE [ReviewLikes] (
    [ReviewLikeId] int NOT NULL IDENTITY,
    [ReviewId] int NOT NULL,
    [UserId] int NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    CONSTRAINT [PK_ReviewLikes] PRIMARY KEY ([ReviewLikeId]),
    CONSTRAINT [FK_ReviewLikes_Reviews] FOREIGN KEY ([ReviewId]) REFERENCES [Reviews] ([ReviewId]) ON DELETE CASCADE,
    CONSTRAINT [FK_ReviewLikes_Users_UserId] FOREIGN KEY ([UserId]) REFERENCES [Users] ([UserId])
);
GO


CREATE TABLE [BookingItems] (
    [BookingItemId] int NOT NULL IDENTITY,
    [Quantity] int NOT NULL,
    [Price] decimal(10,2) NOT NULL,
    [BookingId] int NOT NULL,
    [MovieId] int NOT NULL,
    [ShowtimeId] int NULL,
    [SeatNumber] nvarchar(max) NULL,
    CONSTRAINT [PK__BookingI__0CBA44C0F7FA52F6] PRIMARY KEY ([BookingItemId]),
    CONSTRAINT [FK_BookingItems_Bookings] FOREIGN KEY ([BookingId]) REFERENCES [Bookings] ([BookingId]) ON DELETE CASCADE,
    CONSTRAINT [FK_BookingItems_Movies] FOREIGN KEY ([MovieId]) REFERENCES [Movies] ([MovieId]),
    CONSTRAINT [FK_BookingItems_Showtimes] FOREIGN KEY ([ShowtimeId]) REFERENCES [Showtimes] ([ShowtimeId])
);
GO


CREATE TABLE [Seats] (
    [SeatId] int NOT NULL IDENTITY,
    [ShowtimeId] int NOT NULL,
    [SeatNumber] nvarchar(10) NOT NULL,
    [Row] nvarchar(5) NOT NULL,
    [IsAvailable] bit NOT NULL,
    CONSTRAINT [PK_Seats] PRIMARY KEY ([SeatId]),
    CONSTRAINT [FK_Seats_Showtimes] FOREIGN KEY ([ShowtimeId]) REFERENCES [Showtimes] ([ShowtimeId]) ON DELETE CASCADE
);
GO


CREATE INDEX [IX_BookingItems_BookingId] ON [BookingItems] ([BookingId]);
GO


CREATE INDEX [IX_BookingItems_MovieId] ON [BookingItems] ([MovieId]);
GO


CREATE INDEX [IX_BookingItems_ShowtimeId] ON [BookingItems] ([ShowtimeId]);
GO


CREATE INDEX [IX_Bookings_PromoCodeId] ON [Bookings] ([PromoCodeId]);
GO


CREATE INDEX [IX_Bookings_UserId] ON [Bookings] ([UserId]);
GO


CREATE INDEX [IX_MovieActors_ActorId] ON [MovieActors] ([ActorId]);
GO


CREATE INDEX [IX_Movies_CategoryId] ON [Movies] ([CategoryId]);
GO


CREATE INDEX [IX_Notifications_UserId] ON [Notifications] ([UserId]);
GO


CREATE UNIQUE INDEX [IX_PromoCodes_Code] ON [PromoCodes] ([Code]);
GO


CREATE INDEX [IX_ReviewLikes_ReviewId] ON [ReviewLikes] ([ReviewId]);
GO


CREATE INDEX [IX_ReviewLikes_UserId] ON [ReviewLikes] ([UserId]);
GO


CREATE INDEX [IX_Reviews_MovieId] ON [Reviews] ([MovieId]);
GO


CREATE INDEX [IX_Reviews_UserId] ON [Reviews] ([UserId]);
GO


CREATE INDEX [IX_Seats_ShowtimeId] ON [Seats] ([ShowtimeId]);
GO


CREATE INDEX [IX_Showtimes_MovieId] ON [Showtimes] ([MovieId]);
GO


CREATE UNIQUE INDEX [UQ__Users__A9D105345E641ED8] ON [Users] ([Email]);
GO


CREATE INDEX [IX_Watchlist_MovieId] ON [Watchlist] ([MovieId]);
GO


CREATE UNIQUE INDEX [UQ_Watchlist] ON [Watchlist] ([UserId], [MovieId]);
GO


