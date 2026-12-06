
-- DarkKitchenDb.dbo.AuditLogs definition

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

CREATE TABLE DarkKitchenDb.dbo.DeliveryTypes (
	Id int IDENTITY(1,1) NOT NULL,
	Name nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	Cost decimal(18,2) NOT NULL,
	CONSTRAINT PK_DeliveryTypes PRIMARY KEY (Id)
);


-- DarkKitchenDb.dbo.Products definition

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

CREATE TABLE DarkKitchenDb.dbo.Promotions (
	Id int IDENTITY(1,1) NOT NULL,
	Name nvarchar(MAX) COLLATE Modern_Spanish_CI_AS NOT NULL,
	DateFrom datetime2 NOT NULL,
	DateTo datetime2 NOT NULL,
	DiscountPercentage int NOT NULL,
	CONSTRAINT PK_Promotions PRIMARY KEY (Id)
);


-- DarkKitchenDb.dbo.Users definition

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

CREATE TABLE DarkKitchenDb.dbo.[__EFMigrationsHistory] (
	MigrationId nvarchar(150) COLLATE Modern_Spanish_CI_AS NOT NULL,
	ProductVersion nvarchar(32) COLLATE Modern_Spanish_CI_AS NOT NULL,
	CONSTRAINT PK___EFMigrationsHistory PRIMARY KEY (MigrationId)
);


-- DarkKitchenDb.dbo.Orders definition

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


     -- DATOS

INSERT INTO DarkKitchenDb.dbo.[__EFMigrationsHistory] (MigrationId, ProductVersion) VALUES
('20260421224005_InitialCreate',         '8.0.0'),
('20260421224244_FixDecimalPrecision',   '8.0.0'),
('20260425024417_AddPromotionProducts',  '8.0.0'),
('20260512224853_AddDeliveryTypeEntity', '8.0.0'),
('20260514211655_AddAuditLog',           '8.0.0');

-- Users  (Role: 0=Client, 1=Dispatcher, 2=Admin)
INSERT INTO DarkKitchenDb.dbo.Users (Name, Surname, Password, Email, CountryCode, Phone, [Role]) VALUES
('Admin',   'Admin',   'CAMBIAR_PASSWORD_ADMIN', 'admin@darkkitchen.com',      'UY', '+59894000000', 2),
('Carlos',  'Lopez',   'Pass@19283746A!',  'dispatcher@darkkitchen.com', 'UY', '+59894111111', 1),
('Juan',    'Perez',   'Pass@19283746A!',  'juan@email.com',             'UY', '+59894123456', 0),
('Maria',   'Garcia',  'Pass@19283746A!',  'maria@email.com',            'UY', '+59891234568', 0),
('Pedro',   'Suarez',  'Pass@19283746A!',  'pedro@email.com',            'UY', '+59891234569', 0);

-- DeliveryTypes
INSERT INTO DarkKitchenDb.dbo.DeliveryTypes (Name, Cost) VALUES
('Express',   150.00),
('24 horas',   80.00);

-- Products  (Category: 0=Fritos, 1=Pastas, 2=Parrilla | CommercialLine: 0=MinutasClasicas, 1=ComboBurgers, 2=Desayunos)
INSERT INTO DarkKitchenDb.dbo.Products (Category, IsActive, Code, Name, Description, CommercialLine, Photos, Price) VALUES
(0, 1, 'BURG001', 'Hamburguesa clasica',     'Hamburguesa con queso cheddar y papas fritas incluidas',  1, '["https://misitio.com/images/hamburguesa.jpg"]', 250.00),
(1, 1, 'PAST001', 'Pasta con salsa',         'Pasta fresca con salsa de tomate casera',                 0, '["https://misitio.com/images/pasta.jpg"]',        180.00),
(2, 1, 'PARR001', 'Asado mixto',             'Parrillada mixta con papas al horno incluidas',           0, '["https://misitio.com/images/asado.jpg"]',        450.00),
(0, 1, 'BURG002', 'Combo burger doble',      'Doble hamburguesa con bacon, cheddar y aros de cebolla',  1, '["https://misitio.com/images/burgdoble.jpg"]',   320.00),
(2, 1, 'PARR002', 'Chivito al plato',        'Chivito completo con ensalada mixta',                     0, '["https://misitio.com/images/chivito.jpg"]',      390.00),
(1, 1, 'PAST002', 'Ravioles de ricota',      'Ravioles caseros rellenos de ricota y espinaca',          0, '["https://misitio.com/images/ravioles.jpg"]',     220.00),
(0, 1, 'DESA001', 'Desayuno completo',       'Cafe, tostadas, jugo de naranja y medialunas',            2, '["https://misitio.com/images/desayuno.jpg"]',     150.00),
(0, 0, 'BURG003', 'Hamburguesa vegetariana', 'Hamburguesa de lentejas con vegetales asados (inactiva)', 1, '["https://misitio.com/images/veggie.jpg"]',       210.00);

-- Promotions
INSERT INTO DarkKitchenDb.dbo.Promotions (Name, DateFrom, DateTo, DiscountPercentage) VALUES
('Promo Junio',  '2026-06-01', '2026-06-30', 15),
('Promo Julio',  '2026-07-01', '2026-07-31', 20),
('Black Friday', '2026-11-27', '2026-11-29', 30),
('Promo Pasada', '2026-01-01', '2026-01-31', 10);

-- ProductPromotion
INSERT INTO DarkKitchenDb.dbo.ProductPromotion (ProductsId, PromotionId) VALUES
(1, 1),
(4, 1),
(2, 2),
(6, 2),
(3, 3),
(5, 3),
(7, 4);

-- Orders  (Status: 0=Pending, 1=Prepared, 2=Cancelled, 3=OnTheWay, 4=Delivered, 5=NotDelivered, 6=Delayed)
-- ClientId: 3=Juan, 4=Maria, 5=Pedro  |  DeliveryTypeId: 1=Express, 2=24horas
INSERT INTO DarkKitchenDb.dbo.Orders (ClientId, DeliveryTypeId, Address_Id, Address_Street, Address_DoorNumber, Address_Apartment, Status, [Date], StatusUpdatedAt, OrderNumber) VALUES
(3, 1, 0, '18 de Julio',  '1234', '101',  0, '2026-06-10 10:00:00', '2026-06-10 10:00:00', 1),
(3, 1, 0, '18 de Julio',  '1234', '101',  1, '2026-06-10 11:00:00', '2026-06-10 11:15:00', 2),
(4, 2, 0, 'Rivera',       '2345', '202',  4, '2026-06-09 09:00:00', '2026-06-09 14:00:00', 3),
(4, 1, 0, 'Rivera',       '2345', '202',  3, '2026-06-10 12:00:00', '2026-06-10 12:30:00', 4),
(5, 2, 0, 'Bvar. Artigas','500',  NULL,   2, '2026-06-08 08:00:00', '2026-06-08 08:10:00', 5),
(3, 1, 0, '18 de Julio',  '1234', '101',  6, '2026-06-10 13:00:00', '2026-06-10 13:05:00', 6),
(5, 1, 0, 'Bvar. Artigas','500',  NULL,   4, '2026-06-07 10:00:00', '2026-06-07 12:00:00', 7);

-- OrderProducts
INSERT INTO DarkKitchenDb.dbo.OrderProducts (ProductId, Quantity, OrderId) VALUES
(1, 2, 1),
(7, 1, 1),
(1, 1, 2),
(4, 1, 2),
(2, 2, 3),
(6, 1, 3),
(3, 1, 4),
(5, 1, 4),
(1, 3, 5),
(4, 2, 6),
(7, 2, 6),
(3, 1, 7),
(2, 1, 7);

-- OrderPromotion
INSERT INTO DarkKitchenDb.dbo.OrderPromotion (OrderId, PromotionsId) VALUES
(1, 1),
(2, 1),
(3, 2),
(6, 1);

-- AuditLogs
INSERT INTO DarkKitchenDb.dbo.AuditLogs ([DateTime], EntityName, EntityId, Description, ResponsibleUser) VALUES
('2026-06-10 10:00:00', 'Order',   1, 'Pedido creado',                      'juan@email.com'),
('2026-06-10 11:15:00', 'Order',   2, 'Estado actualizado a Prepared',      'dispatcher@darkkitchen.com'),
('2026-06-09 14:00:00', 'Order',   3, 'Estado actualizado a Delivered',     'dispatcher@darkkitchen.com'),
('2026-06-10 12:30:00', 'Order',   4, 'Estado actualizado a OnTheWay',      'dispatcher@darkkitchen.com'),
('2026-06-08 08:10:00', 'Order',   5, 'Pedido cancelado por el cliente',    'pedro@email.com'),
('2026-06-10 13:05:00', 'Order',   6, 'Estado actualizado a Delayed',       'dispatcher@darkkitchen.com'),
('2026-06-05 09:00:00', 'Product', 8, 'Producto desactivado',               'admin@darkkitchen.com');
