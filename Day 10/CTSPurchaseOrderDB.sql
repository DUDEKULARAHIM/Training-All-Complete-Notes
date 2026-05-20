create DATABASE CTSPurchaseOrderDB

use CTSPurchaseOrderDB

create TABLE Item (
    ItemCode int PRIMARY KEY,
    ItemDescripton varchar(40) NOT NULL,
    ItemRate MONEY)

create table Supplier(
    SuplNo int primary key,
    SuplName varchar(30) NOT NULL, 
    SuplAddress varchar(50))

create table POMaster(
     PODate DATETIME,
    SuplNo int,
    constraint Suplno_fk FOREIGN KEY (SuplNo) REFERENCES Supplier(SuplNo))

create table PODetail (
    Pono int, ItemCode int, Quantity INT,
    constraint PoNo_pk Primary key (Pono,ItemCode),
    CONSTRAINT Pono_fk FOREIGN KEY (Pono) REFERENCES POMaster(PoNo),
    CONSTRAINT POD_key_fk FOREIGN KEY (ItemCode) REFERENCES Item(ItemCode))

