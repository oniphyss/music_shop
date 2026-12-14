drop database if exists musicshopdb;
create database musicshopdb;
use musicshopdb;

create table `role`
(
  RoleID int primary key auto_increment,
  RoleName varchar(100) not null
);

create table `user`
(
  UserID int primary key auto_increment,
  UserSurname varchar(100) not null,
  UserName varchar(100) not null,
  UserPatronymic varchar(100) not null,
  UserLogin varchar(100) not null,
  UserPassword varchar(255) not null,
  UserRole int not null,
  foreign key (UserRole) references `role`(RoleID)
);

create table `client`
(
  ClientID int primary key auto_increment,
  Surname varchar(255) not null,
  Name varchar(255) not null,
  Patronymic varchar(255) not null,
  PhoneNumber varchar(50) not null
);

create table `category`
(
  CategoryID int primary key auto_increment,
  CategoryName varchar(255) not null
);

create table `supplier`
(
  SupplierID int primary key auto_increment,
  SupplierName varchar(100) not null,
  SupplierContactPerson varchar(150) not null,
  SupplierPhone varchar(100) not null,
  SupplierAddress varchar(255) not null
);

create table `product`
(
  ProductArticleNumber varchar(100) primary key,
  ProductName varchar(255) not null,
  ProductCost decimal(10,2) not null,
  ProductDiscount int null,
  ProductCategory int not null,
  ProductSupplier int not null,
  ProductQuantityInStock int not null,
  ProductDescription varchar(255) null,
  ProductPhoto varchar(100) null,
  foreign key (ProductCategory) references `category`(CategoryID),
  foreign key (ProductSupplier) references `supplier`(SupplierID)
);

create table `orderstatus`
(
  OrderStatusID int primary key auto_increment,
  OrderStatusName varchar(100) not null
);

create table `order`
(
  OrderID int primary key auto_increment,
  OrderDate date not null,
  OrderClient int not null,
  OrderUser int not null,
  OrderStatus int not null,
  TotalAmount decimal(10,2) not null,
  foreign key (OrderClient) references `client`(ClientID),
  foreign key (OrderUser) references `user`(UserID),
  foreign key (OrderStatus) references `orderstatus`(OrderStatusID)
);

create table `orderproduct`
(
  OrderID int not null,
  ProductArticleNumber varchar(100) not null,
  OrderProductQuantity int not null,
  primary key (OrderID, ProductArticleNumber),
  foreign key (OrderID) references `order`(OrderID),
  foreign key (ProductArticleNumber) references `product`(ProductArticleNumber)
);

CREATE TABLE `writeoff`
(
    WriteOffID INT PRIMARY KEY AUTO_INCREMENT,
    WriteOffUser INT NOT NULL,
    WriteOffProduct VARCHAR(6) NOT NULL,
    WriteOffQuantity INT NOT NULL,
    WriteOffSum DECIMAL(10,2) NOT NULL,
    WriteOffReason ENUM('Истечение срока годности', 'Брак и порча', 'Кража', 'Форс-мажор') NOT NULL,
    WriteOffDate DATETIME NOT NULL,

    FOREIGN KEY (WriteOffUser) REFERENCES user(UserID),
    FOREIGN KEY (WriteOffProduct) REFERENCES product(ProductArticleNumber)
);
