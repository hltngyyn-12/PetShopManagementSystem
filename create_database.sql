IF DB_ID('PetShop_db') IS NULL
    CREATE DATABASE PetShop_db
GO

USE PetShop_db
GO

--======================================================
CREATE TABLE [dbo].[tbUser](
    [id] INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    [name] VARCHAR(50) NOT NULL,
    [address] VARCHAR(50) NOT NULL,
    [phone] VARCHAR(50) NOT NULL,
    [role] VARCHAR(50) NOT NULL,
    [dob] DATE NOT NULL,
    [password] VARCHAR(50) NOT NULL
)
GO

INSERT INTO [dbo].[tbUser] ([name], [address], [phone], [role], [dob], [password]) VALUES
('Admin', 'Ho Chi Minh City', '0521781004', 'Administration', '1996-04-30', 'admin'),
('Cam Hien', 'Long Xuyen', '0545181812', 'Cashier', '2004-06-12', '045617'),
('Tri Huu', 'Dong Thap', '0545181834', 'Employee', '2004-09-22', ''),
('Thao Nguyen', 'Ben Tre', '0501937412', 'Cashier', '2004-05-18', '045617'),
('Xuan Nhi', 'Dong Thap', '0545184402', 'Cashier', '2004-02-16', '045617')
GO

--======================================================
CREATE TABLE [dbo].[tbProduct](
    [pcode] INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    [pname] VARCHAR(50) NOT NULL,
    [ptype] VARCHAR(50) NOT NULL,
    [pcategory] VARCHAR(50) NOT NULL,
    [pqty] INT NOT NULL,
    [pprice] DECIMAL(18, 2) NOT NULL
)
GO

INSERT INTO [dbo].[tbProduct] ([pname], [ptype], [pcategory], [pqty], [pprice]) VALUES
('SBSS', 'American Shorthair', 'Cat', 1, 3000.00),
('NONY', 'Persian', 'Cat', 2, 1900.00),
('LOLY', 'British', 'Cat', 6, 3200.00),
('OLLIE', 'Scottish Fold', 'Cat', 5, 1984.00),
('LUNA', 'Munchkin', 'Cat', 5, 2000.00),
('ROCKY', 'Pomeranian', 'Dog', 4, 2900.00),
('CHARLIE', 'Husky', 'Dog', 2, 3810.00),
('FINN', 'Toy Dog', 'Dog', 5, 3200.00),
('LOKI', 'Jack Russell Terrier', 'Dog', 9, 2593.00),
('JACK', 'Samoyed', 'Dog', 4, 1800.00),
('Cat Chicken Dry Food', 'Dry', 'Food', 33, 1900.00)
GO

--======================================================
CREATE TABLE [dbo].[tbCustomer](
    [id] INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    [name] VARCHAR(30) NOT NULL,
    [address] VARCHAR(100) NOT NULL,
    [phone] VARCHAR(20) NOT NULL
)
GO

INSERT INTO [dbo].[tbCustomer] ([name], [address], [phone]) VALUES
('Quynh Anh', 'Ben Tre', '0563823865'),
('Huynh Huong', 'Ben Tre', '0576568527'),
('My Linh', 'Ben Tre', '0519891092'),
('Bao Ngoc', 'Ben Tre', '0547102947')
GO

--======================================================
CREATE TABLE [dbo].[tbCash](
    [cashid] INT IDENTITY(1,1) PRIMARY KEY NOT NULL,
    [cname] NVARCHAR(100) NOT NULL,
    [cashier] NVARCHAR(20) NOT NULL,
    [name] VARCHAR(50) NOT NULL,
    [qty] INT NOT NULL,
    [price] DECIMAL(18, 2) NOT NULL,
    [total] DECIMAL(18, 2) NOT NULL
)
GO
