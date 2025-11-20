-- DROP SCHEMA dbo;

CREATE SCHEMA dbo;
-- CatalogueDB.dbo.Catalogues definition

-- Drop table

-- DROP TABLE CatalogueDB.dbo.Catalogues;

CREATE TABLE CatalogueDB.dbo.Catalogues (
	Id int IDENTITY(1,1) NOT NULL,
	Title nvarchar(450) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	Description nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	CONSTRAINT PK_Catalogues PRIMARY KEY (Id)
);
 CREATE UNIQUE NONCLUSTERED INDEX IX_Catalogues_Title ON CatalogueDB.dbo.Catalogues (  Title ASC  )  
	 WHERE  ([Title] IS NOT NULL)
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- CatalogueDB.dbo.Users definition

-- Drop table

-- DROP TABLE CatalogueDB.dbo.Users;

CREATE TABLE CatalogueDB.dbo.Users (
	Id int IDENTITY(1,1) NOT NULL,
	Name nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Surname nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Email nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	BirthDate datetime2 NOT NULL,
	Password nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Roles nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	MustChangePassword bit NOT NULL,
	CONSTRAINT PK_Users PRIMARY KEY (Id)
);


-- CatalogueDB.dbo.[__EFMigrationsHistory] definition

-- Drop table

-- DROP TABLE CatalogueDB.dbo.[__EFMigrationsHistory];

CREATE TABLE CatalogueDB.dbo.[__EFMigrationsHistory] (
	MigrationId nvarchar(150) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	ProductVersion nvarchar(32) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);


-- CatalogueDB.dbo.AuditLogEntries definition

-- Drop table

-- DROP TABLE CatalogueDB.dbo.AuditLogEntries;

CREATE TABLE CatalogueDB.dbo.AuditLogEntries (
	Id int IDENTITY(1,1) NOT NULL,
	[Timestamp] datetimeoffset NOT NULL,
	UserEmail nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	[Action] nvarchar(200) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Details nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	CatalogueId int NULL,
	CONSTRAINT PK_AuditLogEntries PRIMARY KEY (Id),
	CONSTRAINT FK_AuditLogEntries_Catalogues_CatalogueId FOREIGN KEY (CatalogueId) REFERENCES CatalogueDB.dbo.Catalogues(Id)
);
 CREATE NONCLUSTERED INDEX IX_AuditLogEntries_CatalogueId ON CatalogueDB.dbo.AuditLogEntries (  CatalogueId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- CatalogueDB.dbo.Item definition

-- Drop table

-- DROP TABLE CatalogueDB.dbo.Item;

CREATE TABLE CatalogueDB.dbo.Item (
	Id int IDENTITY(1,1) NOT NULL,
	CatalogueId int NOT NULL,
	CreatedById int NULL,
	Title nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Description nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
	Brand nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	Model nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	Category nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	Price float NOT NULL,
	Stock int NOT NULL,
	ImageBase64 nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	StockUmbral int NULL,
	CONSTRAINT PK_Item PRIMARY KEY (Id),
	CONSTRAINT FK_Item_Catalogues_CatalogueId FOREIGN KEY (CatalogueId) REFERENCES CatalogueDB.dbo.Catalogues(Id) ON DELETE CASCADE,
	CONSTRAINT FK_Item_Users_CreatedById FOREIGN KEY (CreatedById) REFERENCES CatalogueDB.dbo.Users(Id)
);
 CREATE NONCLUSTERED INDEX IX_Item_CatalogueId ON CatalogueDB.dbo.Item (  CatalogueId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Item_CreatedById ON CatalogueDB.dbo.Item (  CreatedById ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- CatalogueDB.dbo.Notifications definition

-- Drop table

-- DROP TABLE CatalogueDB.dbo.Notifications;

CREATE TABLE CatalogueDB.dbo.Notifications (
	Id int IDENTITY(1,1) NOT NULL,
	ItemId int NOT NULL,
	[Date] datetime2 NOT NULL,
	IsRead bit NOT NULL,
	UserId int NOT NULL,
	CONSTRAINT PK_Notifications PRIMARY KEY (Id),
	CONSTRAINT FK_Notifications_Item_ItemId FOREIGN KEY (ItemId) REFERENCES CatalogueDB.dbo.Item(Id) ON DELETE CASCADE,
	CONSTRAINT FK_Notifications_Users_UserId FOREIGN KEY (UserId) REFERENCES CatalogueDB.dbo.Users(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Notifications_ItemId ON CatalogueDB.dbo.Notifications (  ItemId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Notifications_UserId ON CatalogueDB.dbo.Notifications (  UserId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- CatalogueDB.dbo.PairInfo definition

-- Drop table

-- DROP TABLE CatalogueDB.dbo.PairInfo;

CREATE TABLE CatalogueDB.dbo.PairInfo (
	Id int IDENTITY(1,1) NOT NULL,
	IdA int NOT NULL,
	IdB int NOT NULL,
	JaccardTitle float NOT NULL,
	JaccardDescription float NOT NULL,
	BrandSimilarity float NOT NULL,
	ModelSimilarity float NOT NULL,
	Score float NOT NULL,
	TokensTitleA nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	TokensTitleB nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	TokensTitleShared nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	TokensDescriptionA nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	TokensDescriptionB nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	TokensDescriptionShared nvarchar(MAX) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	CatalogueId int NOT NULL,
	CONSTRAINT PK_PairInfo PRIMARY KEY (Id),
	CONSTRAINT FK_PairInfo_Catalogues_CatalogueId FOREIGN KEY (CatalogueId) REFERENCES CatalogueDB.dbo.Catalogues(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_PairInfo_CatalogueId ON CatalogueDB.dbo.PairInfo (  CatalogueId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- CatalogueDB.dbo.Cluster definition

-- Drop table

-- DROP TABLE CatalogueDB.dbo.Cluster;

CREATE TABLE CatalogueDB.dbo.Cluster (
	Id int IDENTITY(1,1) NOT NULL,
	CanonicalItemId int NULL,
	CatalogueId int NULL,
	CONSTRAINT PK_Cluster PRIMARY KEY (Id),
	CONSTRAINT FK_Cluster_Catalogues_CatalogueId FOREIGN KEY (CatalogueId) REFERENCES CatalogueDB.dbo.Catalogues(Id),
	CONSTRAINT FK_Cluster_Item_CanonicalItemId FOREIGN KEY (CanonicalItemId) REFERENCES CatalogueDB.dbo.Item(Id)
);
 CREATE UNIQUE NONCLUSTERED INDEX IX_Cluster_CanonicalItemId ON CatalogueDB.dbo.Cluster (  CanonicalItemId ASC  )  
	 WHERE  ([CanonicalItemId] IS NOT NULL)
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_Cluster_CatalogueId ON CatalogueDB.dbo.Cluster (  CatalogueId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- CatalogueDB.dbo.ClusterItem definition

-- Drop table

-- DROP TABLE CatalogueDB.dbo.ClusterItem;

CREATE TABLE CatalogueDB.dbo.ClusterItem (
	ClusterId int NOT NULL,
	ItemId int NOT NULL,
	CONSTRAINT PK_ClusterItem PRIMARY KEY (ClusterId,ItemId),
	CONSTRAINT FK_ClusterItem_Cluster_ClusterId FOREIGN KEY (ClusterId) REFERENCES CatalogueDB.dbo.Cluster(Id) ON DELETE CASCADE,
	CONSTRAINT FK_ClusterItem_Item_ItemId FOREIGN KEY (ItemId) REFERENCES CatalogueDB.dbo.Item(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_ClusterItem_ItemId ON CatalogueDB.dbo.ClusterItem (  ItemId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;