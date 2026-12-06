

CREATE TABLE DarkKitchenDb.dbo.AuditLogs (
	Id int IDENTITY(1,1) NOT NULL,
	[DateTime] datetime2 NOT NULL,
	EntityName nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	EntityId int NOT NULL,
	Description nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	ResponsibleUser nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	CONSTRAINT PK_AuditLogs PRIMARY KEY (Id)
);


-- DarkKitchenDb.dbo.DeliveryTypes definition

-- Drop table

-- DROP TABLE DarkKitchenDb.dbo.DeliveryTypes;

CREATE TABLE DarkKitchenDb.dbo.DeliveryTypes (
	Id int IDENTITY(1,1) NOT NULL,
	Name nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Cost decimal(18,2) NOT NULL,
	CONSTRAINT PK_DeliveryTypes PRIMARY KEY (Id)
);


-- DarkKitchenDb.dbo.Products definition

-- Drop table

-- DROP TABLE DarkKitchenDb.dbo.Products;

CREATE TABLE DarkKitchenDb.dbo.Products (
	Id int IDENTITY(1,1) NOT NULL,
	Category int NOT NULL,
	IsActive bit NOT NULL,
	Code nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Name nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Description nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	CommercialLine int NOT NULL,
	Photos nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Price decimal(18,2) NOT NULL,
	CONSTRAINT PK_Products PRIMARY KEY (Id)
);


-- DarkKitchenDb.dbo.Promotions definition

-- Drop table

-- DROP TABLE DarkKitchenDb.dbo.Promotions;

CREATE TABLE DarkKitchenDb.dbo.Promotions (
	Id int IDENTITY(1,1) NOT NULL,
	Name nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	DateFrom datetime2 NOT NULL,
	DateTo datetime2 NOT NULL,
	DiscountPercentage int NOT NULL,
	CONSTRAINT PK_Promotions PRIMARY KEY (Id)
);


-- DarkKitchenDb.dbo.Users definition

-- Drop table

-- DROP TABLE DarkKitchenDb.dbo.Users;

CREATE TABLE DarkKitchenDb.dbo.Users (
	Id int IDENTITY(1,1) NOT NULL,
	Name nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Surname nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Password nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Email nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	CountryCode nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Phone nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	[Role] int NOT NULL,
	CONSTRAINT PK_Users PRIMARY KEY (Id)
);


-- DarkKitchenDb.dbo.[__EFMigrationsHistory] definition

-- Drop table

-- DROP TABLE DarkKitchenDb.dbo.[__EFMigrationsHistory];

CREATE TABLE DarkKitchenDb.dbo.[__EFMigrationsHistory] (
	MigrationId nvarchar(150) COLLATE Modern_Spanish_CI_AS NOT NULL,
	ProductVersion nvarchar(32) COLLATE Modern_Spanish_CI_AS NOT NULL,
	CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);


-- DarkKitchenDb.dbo.Orders definition

-- Drop table

-- DROP TABLE DarkKitchenDb.dbo.Orders;

CREATE TABLE DarkKitchenDb.dbo.Orders (
	Id int IDENTITY(1,1) NOT NULL,
	ClientId int NOT NULL,
	Address_Id int NOT NULL,
	Address_Street nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Address_DoorNumber nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Address_Apartment nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NULL,
	Status int NOT NULL,
	[Date] datetime2 NOT NULL,
	StatusUpdatedAt datetime2 NOT NULL,
	OrderNumber int NOT NULL,
	DeliveryTypeId int DEFAULT 0 NOT NULL,
	CONSTRAINT PK_Orders PRIMARY KEY (Id),
	CONSTRAINT FK_Orders_DeliveryTypes_DeliveryTypeId FOREIGN KEY (DeliveryTypeId) REFERENCES DarkKitchenDb.dbo.DeliveryTypes(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_Orders_DeliveryTypeId ON DarkKitchenDb.dbo.Orders (  DeliveryTypeId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- DarkKitchenDb.dbo.ProductPromotion definition

-- Drop table

-- DROP TABLE DarkKitchenDb.dbo.ProductPromotion;

CREATE TABLE DarkKitchenDb.dbo.ProductPromotion (
	ProductsId int NOT NULL,
	PromotionId int NOT NULL,
	CONSTRAINT PK_ProductPromotion PRIMARY KEY (ProductsId,PromotionId),
	CONSTRAINT FK_ProductPromotion_Products_ProductsId FOREIGN KEY (ProductsId) REFERENCES DarkKitchenDb.dbo.Products(Id) ON DELETE CASCADE,
	CONSTRAINT FK_ProductPromotion_Promotions_PromotionId FOREIGN KEY (PromotionId) REFERENCES DarkKitchenDb.dbo.Promotions(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_ProductPromotion_PromotionId ON DarkKitchenDb.dbo.ProductPromotion (  PromotionId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- DarkKitchenDb.dbo.OrderProducts definition

-- Drop table

-- DROP TABLE DarkKitchenDb.dbo.OrderProducts;

CREATE TABLE DarkKitchenDb.dbo.OrderProducts (
	Id int IDENTITY(1,1) NOT NULL,
	ProductId int NOT NULL,
	Quantity int NOT NULL,
	OrderId int NULL,
	CONSTRAINT PK_OrderProducts PRIMARY KEY (Id),
	CONSTRAINT FK_OrderProducts_Orders_OrderId FOREIGN KEY (OrderId) REFERENCES DarkKitchenDb.dbo.Orders(Id) ON DELETE CASCADE,
	CONSTRAINT FK_OrderProducts_Products_ProductId FOREIGN KEY (ProductId) REFERENCES DarkKitchenDb.dbo.Products(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_OrderProducts_OrderId ON DarkKitchenDb.dbo.OrderProducts (  OrderId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;
 CREATE NONCLUSTERED INDEX IX_OrderProducts_ProductId ON DarkKitchenDb.dbo.OrderProducts (  ProductId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;


-- DarkKitchenDb.dbo.OrderPromotion definition

-- Drop table

-- DROP TABLE DarkKitchenDb.dbo.OrderPromotion;

CREATE TABLE DarkKitchenDb.dbo.OrderPromotion (
	OrderId int NOT NULL,
	PromotionsId int NOT NULL,
	CONSTRAINT PK_OrderPromotion PRIMARY KEY (OrderId,PromotionsId),
	CONSTRAINT FK_OrderPromotion_Orders_OrderId FOREIGN KEY (OrderId) REFERENCES DarkKitchenDb.dbo.Orders(Id) ON DELETE CASCADE,
	CONSTRAINT FK_OrderPromotion_Promotions_PromotionsId FOREIGN KEY (PromotionsId) REFERENCES DarkKitchenDb.dbo.Promotions(Id) ON DELETE CASCADE
);
 CREATE NONCLUSTERED INDEX IX_OrderPromotion_PromotionsId ON DarkKitchenDb.dbo.OrderPromotion (  PromotionsId ASC  )  
	 WITH (  PAD_INDEX = OFF ,FILLFACTOR = 100  ,SORT_IN_TEMPDB = OFF , IGNORE_DUP_KEY = OFF , STATISTICS_NORECOMPUTE = OFF , ONLINE = OFF , ALLOW_ROW_LOCKS = ON , ALLOW_PAGE_LOCKS = ON  )
	 ON [PRIMARY ] ;