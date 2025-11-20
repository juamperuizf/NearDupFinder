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


INSERT INTO CatalogueDB.dbo.Users (Name,Surname,Email,BirthDate,Password,Roles,MustChangePassword) VALUES
	 (N'FirstUser',N'AllPriviliges',N'admin@mail.com','1988-07-10 00:00:00.0000000',N'A2PP6ZkUYIA6O0LVVH7urjddwqxsAajDB7miYRb4u5o=',N'Admin;Supervisor;Operator',0),
	 (N'UserII',N'II',N'ii@mail.com','2000-01-01 00:00:00.0000000',N'TqnsV36iQASckBPHNt60LjAuev8QW9eJzaQBblz6zYs=',N'Operator',1),
	 (N'UserIII',N'III',N'iii@mail.com','2000-01-01 00:00:00.0000000',N'TqnsV36iQASckBPHNt60LjAuev8QW9eJzaQBblz6zYs=',N'Operator',0),
	 (N'UserIV',N'IV',N'iv@mail.com','2000-01-01 00:00:00.0000000',N'TqnsV36iQASckBPHNt60LjAuev8QW9eJzaQBblz6zYs=',N'Operator',0),
	 (N'UserV',N'V',N'v@mail.com','2000-01-01 00:00:00.0000000',N'TqnsV36iQASckBPHNt60LjAuev8QW9eJzaQBblz6zYs=',N'Supervisor',0),
	 (N'UserVI',N'VI',N'vi@mail.com','2000-01-01 00:00:00.0000000',N'TqnsV36iQASckBPHNt60LjAuev8QW9eJzaQBblz6zYs=',N'Supervisor;Operator',0),
	 (N'UserVII',N'VII',N'vii@mail.com','2000-01-01 00:00:00.0000000',N'TqnsV36iQASckBPHNt60LjAuev8QW9eJzaQBblz6zYs=',N'Admin',0),
	 (N'VIII',N'VIII',N'viii@mail.com','2000-01-01 00:00:00.0000000',N'TqnsV36iQASckBPHNt60LjAuev8QW9eJzaQBblz6zYs=',N'Admin;Operator',0),
	 (N'UserVIV',N'VIV',N'viv@mail.com','2000-01-01 00:00:00.0000000',N'TqnsV36iQASckBPHNt60LjAuev8QW9eJzaQBblz6zYs=',N'Admin;Supervisor',0);

INSERT INTO CatalogueDB.dbo.Catalogues (Title,Description) VALUES
	 (N'Cat1',N'CatDesc1'),
	 (N'Cat2',N'CatDesc2'),
	 (N'Cat3',N'CatDesc3'),
	 (N'Cat4',N'CatDesc4'),
	 (N'Cat5',N'CatDesc5');
	 
	 INSERT INTO CatalogueDB.dbo.Item (CatalogueId,CreatedById,Title,Description,Brand,Model,Category,Price,Stock,ImageBase64,StockUmbral) VALUES
	 (1,1,N'item 1 cluster1',N'uno uno',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (1,1,N'item 2 cluster1',N'dos uno',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (2,1,N'item 3 cluster1',N'tres uno',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (2,1,N'item 4 cluster1 ',N'cuatro uno',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (3,1,N'item 5 cluster1',N'cinco uno',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (3,1,N'item 6 cluster1',N'seis uno',N'brand1',N'model',NULL,1.0,1,NULL,NULL),
	 (1,1,N'item 7 cluster2',N'siete dos',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (1,1,N'item 8 cluster2',N'ocho dos',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (4,1,N'item 9 cluster1',N'nueve uno',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (4,1,N'item 10 cluster1',N'diez uno',N'brand',N'model',NULL,1.0,1,NULL,NULL);
INSERT INTO CatalogueDB.dbo.Item (CatalogueId,CreatedById,Title,Description,Brand,Model,Category,Price,Stock,ImageBase64,StockUmbral) VALUES
	 (2,1,N'item 11 cluster2',N'once dos',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (2,1,N'item 12 cluster2',N'doce dos',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (2,1,N'item 1 3 cluster2',N'trece dos',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (5,1,N'item 14',N'catorce',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (5,1,N'item 15',N'quince',N'brand',N'model',NULL,1.0,1,NULL,NULL),
	 (5,1,N'item 16',N'dieciseis',NULL,N'model',NULL,1.0,1,NULL,NULL),
	 (5,1,N'item 17',N'diecisiete',N'brand',NULL,NULL,1.0,1,NULL,NULL),
	 (5,1,N'item 18',N'dieciocho',NULL,NULL,N'category',1.0,1,NULL,NULL),
	 (5,1,N'item 19',N'diecinueve',NULL,NULL,NULL,1.0,1,NULL,NULL),
	 (2,1,N'item 2 0 cluster1 o cluster2',N'veinte dos uno tres cuatro once doce',N'brand',N'model',NULL,1.0,1,NULL,NULL);
	 
	 INSERT INTO CatalogueDB.dbo.Cluster (CanonicalItemId,CatalogueId) VALUES
	 (1,1),
	 (4,2),
	 (5,3),
	 (7,1),
	 (9,4),
	 (13,2);
	 
	 INSERT INTO CatalogueDB.dbo.ClusterItem (ClusterId,ItemId) VALUES
	 (1,1),
	 (1,2),
	 (2,3),
	 (2,4),
	 (3,5),
	 (3,6),
	 (4,7),
	 (4,8),
	 (5,9),
	 (5,10);
INSERT INTO CatalogueDB.dbo.ClusterItem (ClusterId,ItemId) VALUES
	 (6,11),
	 (6,12),
	 (6,13);
	 
	 INSERT INTO CatalogueDB.dbo.PairInfo (IdA,IdB,JaccardTitle,JaccardDescription,BrandSimilarity,ModelSimilarity,Score,TokensTitleA,TokensTitleB,TokensTitleShared,TokensDescriptionA,TokensDescriptionB,TokensDescriptionShared,CatalogueId) VALUES
	 (4,20,0.6666666666666666,0.2857142857142857,1.0,1.0,0.6,N'["item","cluster1"]',N'["item","cluster1","cluster2"]',N'["item","cluster1"]',N'["cuatr","uno"]',N'["veint","dos","uno","tres","cuatr","once","doc"]',N'["cuatr","uno"]',2);
	 
	 INSERT INTO CatalogueDB.dbo.AuditLogEntries ([Timestamp],UserEmail,[Action],Details,CatalogueId) VALUES
	 ('2025-11-18 13:53:35.4879270 +00:00',N'admin@mail.com',N'Edited user',N'Edited user ''admin@mail.com''.',NULL),
	 ('2025-11-18 14:05:09.6425895 +00:00',N'admin@mail.com',N'Edited user',N'Edited user ''admin@mail.com''.',NULL),
	 ('2025-11-18 14:06:13.9874181 +00:00',N'admin@mail.com',N'Created user',N'Created user ''ii@mail.com''.',NULL),
	 ('2025-11-18 14:06:41.8336387 +00:00',N'admin@mail.com',N'Created user',N'Created user ''iii@mail.com''.',NULL),
	 ('2025-11-18 14:06:52.1384175 +00:00',N'admin@mail.com',N'Edited user',N'Edited user ''ii@mail.com''.',NULL),
	 ('2025-11-18 14:07:45.7560761 +00:00',N'admin@mail.com',N'Created user',N'Created user ''iv@mail.com''.',NULL),
	 ('2025-11-18 14:08:21.8656821 +00:00',N'admin@mail.com',N'Created user',N'Created user ''v@mail.com''.',NULL),
	 ('2025-11-18 14:09:16.0618870 +00:00',N'admin@mail.com',N'Created user',N'Created user ''vi@mail.com''.',NULL),
	 ('2025-11-18 14:09:48.4296358 +00:00',N'admin@mail.com',N'Created user',N'Created user ''vii@mail.com''.',NULL),
	 ('2025-11-18 14:10:21.4727246 +00:00',N'admin@mail.com',N'Created user',N'Created user ''viii@mail.com''.',NULL);
INSERT INTO CatalogueDB.dbo.AuditLogEntries ([Timestamp],UserEmail,[Action],Details,CatalogueId) VALUES
	 ('2025-11-18 14:11:15.5539825 +00:00',N'admin@mail.com',N'Created user',N'Created user ''viv@mail.com''.',NULL),
	 ('2025-11-18 15:30:36.6292366 +00:00',N'admin@mail.com',N'Create Item',N'Item ''1'' added to catalogue ''Cat1''.',NULL),
	 ('2025-11-18 12:31:22.8542146 -03:00',N'',N'',N'Duplicate detection of item ''1'' with item ''2'' in catalogue ''Cat1''.',NULL),
	 ('2025-11-18 15:31:22.9065745 +00:00',N'admin@mail.com',N'Create Item',N'Item ''2'' added to catalogue ''Cat1''.',NULL),
	 ('2025-11-18 15:31:22.9165735 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''1'' with item ''2'' in catalogue ''Cat1''. Duration ''00:00:01.3998276''.',NULL),
	 ('2025-11-18 15:31:31.8579058 +00:00',N'admin@mail.com',N'Confirmed duplicate',N'Confirm duplicate of item ''1'' and ''2'' in catalogue ''Cat1''.',NULL),
	 ('2025-11-18 15:32:11.9265496 +00:00',N'admin@mail.com',N'Create Item',N'Item ''3'' added to catalogue ''Cat2''.',NULL),
	 ('2025-11-18 12:32:37.8819055 -03:00',N'',N'',N'Duplicate detection of item ''3'' with item ''4'' in catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:32:37.8973583 +00:00',N'admin@mail.com',N'Create Item',N'Item ''4'' added to catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:32:37.9053881 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''3'' with item ''4'' in catalogue ''Cat2''. Duration ''00:00:00.0156901''.',NULL);
INSERT INTO CatalogueDB.dbo.AuditLogEntries ([Timestamp],UserEmail,[Action],Details,CatalogueId) VALUES
	 ('2025-11-18 15:33:51.9096164 +00:00',N'admin@mail.com',N'Confirmed duplicate',N'Confirm duplicate of item ''3'' and ''4'' in catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:34:39.8131472 +00:00',N'admin@mail.com',N'Create Item',N'Item ''5'' added to catalogue ''Cat3''.',NULL),
	 ('2025-11-18 12:35:05.1377117 -03:00',N'',N'',N'Duplicate detection of item ''5'' with item ''6'' in catalogue ''Cat3''.',NULL),
	 ('2025-11-18 15:35:05.1510153 +00:00',N'admin@mail.com',N'Create Item',N'Item ''6'' added to catalogue ''Cat3''.',NULL),
	 ('2025-11-18 15:35:05.1570503 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''5'' with item ''6'' in catalogue ''Cat3''. Duration ''00:00:00.0140406''.',NULL),
	 ('2025-11-18 15:35:08.5853245 +00:00',N'admin@mail.com',N'Confirmed duplicate',N'Confirm duplicate of item ''5'' and ''6'' in catalogue ''Cat3''.',NULL),
	 ('2025-11-18 15:36:00.0242372 +00:00',N'admin@mail.com',N'Create Item',N'Item ''7'' added to catalogue ''Cat1''.',NULL),
	 ('2025-11-18 12:36:35.7159858 -03:00',N'',N'',N'Duplicate detection of item ''7'' with item ''8'' in catalogue ''Cat1''.',NULL),
	 ('2025-11-18 15:36:35.7294306 +00:00',N'admin@mail.com',N'Create Item',N'Item ''8'' added to catalogue ''Cat1''.',NULL),
	 ('2025-11-18 15:36:35.7362548 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''7'' with item ''8'' in catalogue ''Cat1''. Duration ''00:00:00.0145537''.',NULL);
INSERT INTO CatalogueDB.dbo.AuditLogEntries ([Timestamp],UserEmail,[Action],Details,CatalogueId) VALUES
	 ('2025-11-18 15:36:47.9632658 +00:00',N'admin@mail.com',N'Confirmed duplicate',N'Confirm duplicate of item ''7'' and ''8'' in catalogue ''Cat1''.',NULL),
	 ('2025-11-18 15:37:45.6362876 +00:00',N'admin@mail.com',N'Create Item',N'Item ''9'' added to catalogue ''Cat4''.',NULL),
	 ('2025-11-18 12:38:02.0491076 -03:00',N'',N'',N'Duplicate detection of item ''9'' with item ''10'' in catalogue ''Cat4''.',NULL),
	 ('2025-11-18 15:38:02.0621740 +00:00',N'admin@mail.com',N'Create Item',N'Item ''10'' added to catalogue ''Cat4''.',NULL),
	 ('2025-11-18 15:38:02.0731995 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''9'' with item ''10'' in catalogue ''Cat4''. Duration ''00:00:00.0138858''.',NULL),
	 ('2025-11-18 15:38:06.2780128 +00:00',N'admin@mail.com',N'Confirmed duplicate',N'Confirm duplicate of item ''9'' and ''10'' in catalogue ''Cat4''.',NULL),
	 ('2025-11-18 15:38:34.5625755 +00:00',N'admin@mail.com',N'Create Item',N'Item ''11'' added to catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:38:55.3513142 +00:00',N'admin@mail.com',N'Create Item',N'Item ''12'' added to catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:39:27.5658922 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''11'' in catalogue ''Cat2'' has been edited.',NULL),
	 ('2025-11-18 12:40:13.0539264 -03:00',N'',N'',N'Duplicate detection of item ''11'' with item ''13'' in catalogue ''Cat2''.',NULL);
INSERT INTO CatalogueDB.dbo.AuditLogEntries ([Timestamp],UserEmail,[Action],Details,CatalogueId) VALUES
	 ('2025-11-18 12:40:13.0542641 -03:00',N'',N'',N'Duplicate detection of item ''12'' with item ''13'' in catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:40:13.1173329 +00:00',N'admin@mail.com',N'Create Item',N'Item ''13'' added to catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:40:13.1246971 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''11'' with item ''13'' in catalogue ''Cat2''. Duration ''00:00:00.0079958''.',NULL),
	 ('2025-11-18 15:40:13.1333351 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''12'' with item ''13'' in catalogue ''Cat2''. Duration ''00:00:00.0083317''.',NULL),
	 ('2025-11-18 15:40:20.0155357 +00:00',N'admin@mail.com',N'Confirmed duplicate',N'Confirm duplicate of item ''11'' and ''13'' in catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:40:20.5569065 +00:00',N'admin@mail.com',N'Confirmed duplicate',N'Confirm duplicate of item ''12'' and ''13'' in catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:41:50.2567259 +00:00',N'admin@mail.com',N'Create Item',N'Item ''14'' added to catalogue ''Cat5''.',NULL),
	 ('2025-11-18 15:42:10.1207787 +00:00',N'admin@mail.com',N'Create Item',N'Item ''15'' added to catalogue ''Cat5''.',NULL),
	 ('2025-11-18 15:42:36.5436288 +00:00',N'admin@mail.com',N'Create Item',N'Item ''16'' added to catalogue ''Cat5''.',NULL),
	 ('2025-11-18 15:43:01.7395090 +00:00',N'admin@mail.com',N'Create Item',N'Item ''17'' added to catalogue ''Cat5''.',NULL);
INSERT INTO CatalogueDB.dbo.AuditLogEntries ([Timestamp],UserEmail,[Action],Details,CatalogueId) VALUES
	 ('2025-11-18 15:43:22.2488533 +00:00',N'admin@mail.com',N'Create Item',N'Item ''18'' added to catalogue ''Cat5''.',NULL),
	 ('2025-11-18 15:43:35.7074124 +00:00',N'admin@mail.com',N'Create Item',N'Item ''19'' added to catalogue ''Cat5''.',NULL),
	 ('2025-11-18 15:45:08.7242577 +00:00',N'admin@mail.com',N'Create Item',N'Item ''20'' added to catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:45:24.1363579 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''20'' in catalogue ''Cat2'' has been edited.',NULL),
	 ('2025-11-18 15:45:48.0325605 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''20'' in catalogue ''Cat2'' has been edited.',NULL),
	 ('2025-11-18 15:46:24.3767270 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''20'' in catalogue ''Cat2'' has been edited.',NULL),
	 ('2025-11-18 15:46:31.4471461 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''20'' in catalogue ''Cat2'' has been edited.',NULL),
	 ('2025-11-18 15:46:44.2040043 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''20'' in catalogue ''Cat2'' has been edited.',NULL),
	 ('2025-11-18 15:46:50.1333908 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''20'' in catalogue ''Cat2'' has been edited.',NULL),
	 ('2025-11-18 15:47:01.2406677 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''20'' in catalogue ''Cat2'' has been edited.',NULL);
INSERT INTO CatalogueDB.dbo.AuditLogEntries ([Timestamp],UserEmail,[Action],Details,CatalogueId) VALUES
	 ('2025-11-18 15:47:15.1767801 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''20'' in catalogue ''Cat2'' has been edited.',NULL),
	 ('2025-11-18 15:47:32.5939840 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''20'' in catalogue ''Cat2'' has been edited.',NULL),
	 ('2025-11-18 12:47:32.5935952 -03:00',N'',N'',N'Duplicate detection of item ''4'' with item ''20'' in catalogue ''Cat2''.',NULL),
	 ('2025-11-18 12:50:30.5681045 -03:00',N'',N'',N'Duplicate detection of item ''7'' with item ''21'' in catalogue ''Cat1''.',NULL),
	 ('2025-11-18 15:50:30.5964045 +00:00',N'admin@mail.com',N'Create Item',N'Item ''21'' added to catalogue ''Cat1''.',NULL),
	 ('2025-11-18 15:50:30.6066174 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''7'' with item ''21'' in catalogue ''Cat1''. Duration ''00:00:00.0153946''.',NULL),
	 ('2025-11-18 15:50:48.8642680 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''21'' in catalogue ''Cat1'' has been edited.',NULL),
	 ('2025-11-18 15:52:05.4164086 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''21'' in catalogue ''Cat1'' has been edited.',NULL),
	 ('2025-11-18 15:52:20.8905484 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''21'' in catalogue ''Cat1'' has been edited.',NULL),
	 ('2025-11-18 15:52:48.7194257 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''21'' in catalogue ''Cat1'' has been edited.',NULL);
INSERT INTO CatalogueDB.dbo.AuditLogEntries ([Timestamp],UserEmail,[Action],Details,CatalogueId) VALUES
	 ('2025-11-18 15:53:08.1941535 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''21'' in catalogue ''Cat1'' has been edited.',NULL),
	 ('2025-11-18 15:53:55.7323546 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''21'' in catalogue ''Cat1'' has been edited.',NULL),
	 ('2025-11-18 12:53:55.7322239 -03:00',N'',N'',N'Duplicate detection of item ''1'' with item ''21'' in catalogue ''Cat1''.',1),
	 ('2025-11-18 15:55:44.3845134 +00:00',N'admin@mail.com',N'Delete Item',N'Item ''21'' in catalogue ''Cat1'' has been deleted.',NULL),
	 ('2025-11-18 15:56:23.8258741 +00:00',N'admin@mail.com',N'Create Item',N'Item ''22'' added to catalogue ''Cat5''.',NULL),
	 ('2025-11-18 15:56:41.9559350 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''22'' in catalogue ''Cat5'' has been edited.',NULL),
	 ('2025-11-18 15:57:01.8392300 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''22'' in catalogue ''Cat5'' has been edited.',NULL),
	 ('2025-11-18 12:57:01.8386842 -03:00',N'',N'',N'Duplicate detection of item ''14'' with item ''22'' in catalogue ''Cat5''.',5),
	 ('2025-11-18 12:57:01.8388267 -03:00',N'',N'',N'Duplicate detection of item ''15'' with item ''22'' in catalogue ''Cat5''.',5),
	 ('2025-11-18 15:57:41.0894407 +00:00',N'admin@mail.com',N'Delete Item',N'Item ''22'' in catalogue ''Cat5'' has been deleted.',NULL);
INSERT INTO CatalogueDB.dbo.AuditLogEntries ([Timestamp],UserEmail,[Action],Details,CatalogueId) VALUES
	 ('2025-11-18 12:58:51.1078218 -03:00',N'',N'',N'Duplicate detection of item ''4'' with item ''23'' in catalogue ''Cat2''.',NULL),
	 ('2025-11-18 12:58:51.1080529 -03:00',N'',N'',N'Duplicate detection of item ''20'' with item ''23'' in catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:58:51.1242957 +00:00',N'admin@mail.com',N'Create Item',N'Item ''23'' added to catalogue ''Cat2''.',NULL),
	 ('2025-11-18 15:58:51.1300305 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''4'' with item ''20'' in catalogue ''Cat2''. Duration ''-00:11:18.5043598''.',NULL),
	 ('2025-11-18 15:58:51.1388261 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''4'' with item ''23'' in catalogue ''Cat2''. Duration ''00:00:00.0098662''.',NULL),
	 ('2025-11-18 15:58:51.1453207 +00:00',N'admin@mail.com',N'Duplicate detected',N'Duplicate detection of item ''20'' with item ''23'' in catalogue ''Cat2''. Duration ''00:00:00.0100956''.',NULL),
	 ('2025-11-18 16:00:02.3867080 +00:00',N'admin@mail.com',N'Edit Item',N'Item ''23'' in catalogue ''Cat2'' has been edited.',NULL),
	 ('2025-11-18 16:00:18.0575492 +00:00',N'admin@mail.com',N'Delete Item',N'Item ''23'' in catalogue ''Cat2'' has been deleted.',NULL);
	 
	 INSERT INTO CatalogueDB.dbo.Notifications (ItemId,[Date],IsRead,UserId) VALUES
	 (1,'2025-11-20 11:49:03.5588623',0,1),
	 (7,'2025-11-20 11:49:31.8934866',1,1);
