create database my_ECom;



create table USERS (
userID int primary key identity(1,1),
userName varchar (25) not null,
userPass varchar (15) not null,
userRole varchar (20)
);

alter table USERS 
add userEmail varchar(40);

ALTER TABLE USERS
ADD CONSTRAINT uniq_email UNIQUE (userEmail);

ALTER TABLE USERS
ADD CONSTRAINT uniq_name UNIQUE (userName);

create table CATEGORIES (
categoryID int primary key identity(1,1),
categoryName varchar(30) not null unique,
parentCategoryID int foreign key references CATEGORIES(categoryID) default null
);






create table SUPPLIERS(
supplierID int primary key identity(1,1),
supplierName varchar(50) not null,
supplierLocation varchar(50),
supplierRating float
);






create table PRODUCTS(
productID int primary key identity(1,1),
productName varchar (30),
category varchar (30),
price float,
stockQuantity int
);

alter table PRODUCTS
drop column category;

alter table PRODUCTS
add categoryID int;

alter table PRODUCTS
add constraint fk_cate_prod foreign key (categoryID) references CATEGORIES(categoryID) on delete set null on update cascade;

alter table PRODUCTS
add supplierID int;

alter table PRODUCTS
add constraint fk_supp_prod foreign key (supplierID) references SUPPLIERS(supplierID) on delete set null on update cascade;

alter table PRODUCTS
add Barcode as (cast(100000 + productID as varchar(10)));










create table SALES (
saleID int primary key identity(1,1),
saleDate datetime default getdate(),
totalAmount float
);






create table SALES_DETAILS (
 detailID int primary key identity(1,1),
 saleID int,
 productID int,
 quantity int not null,
 unitPrice float
);

alter table SALES_DETAILS
add constraint FK_SalesDetails_Sales_Cascade
foreign key (saleID) references SALES(saleID)
on delete cascade on update cascade;

alter table SALES_DETAILS
add constraint FK_SalesDetails_Products_SetNull
foreign key (productID) references PRODUCTS(productID)
on delete set null
on update cascade;






create table FORECAST_DATA (
forecastID int primary key identity(1,1),
targetDay int,
predictedRevenue float,
calculationDate datetime default getdate()
);






create view v_InvoiceDetails as
select 
s.saleID,
s.saleDate,
s.totalAmount as GrandTotal,
p.productName,
sd.quantity,
p.price as UnitPrice,
(sd.quantity * p.price) as SubTotal
from SALES s
inner join SALES_DETAILS sd on s.saleID = sd.saleID
inner join PRODUCTS p on sd.productID = p.productID;








select * from PRODUCTS;
select * from SALES;
select * from USERS;
select * from SALES_DETAILS;
select * from FORECAST_DATA;
select * from SUPPLIERS;
select * from CATEGORIES;

select * from v_InvoiceDetails;


insert into USERS (userName,userPass,userRole) values ('jamal','qazwsx12','Admin');

insert into CATEGORIES (categoryName) values ('Computers'),('Electronics'),('Accessories'),('Appliances');

update CATEGORIES
set parentCategoryID = 2
where categoryID in (1,3,4);

insert into SUPPLIERS (supplierName, supplierLocation, supplierRating) values ('Stark Tech','New york',4.3), ('Lex Corps','Metropolis',3.9),('Wayne Enterprises','Gotham', 4.8);


insert into sales (saledate, totalamount) values ('2026-04-01 09:15:00', 5000), ('2026-04-02 11:30:00', 7000), ('2026-04-03 14:45:00', 4500),
('2026-12-04 10:20:00', 8000), ('2026-04-05 16:10:00', 9500), ('2026-04-06 13:05:00', 6000), ('2026-04-07 08:50:00', 11000), ('2026-04-08 15:25:00', 12000),
('2026-04-09 12:40:00', 10500), ('2026-06-10 17:55:00', 13000), ('2026-04-11 14:15:00', 15000), ('2026-04-12 18:30:00', 14000);

















