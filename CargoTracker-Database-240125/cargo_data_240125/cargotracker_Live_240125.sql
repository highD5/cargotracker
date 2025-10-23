-- --------------------------------------------------------
-- Host:                         182.50.133.91
-- Server version:               5.7.26-29-log - Percona Server (GPL), Release rel5.7, Revision 26
-- Server OS:                    Linux
-- HeidiSQL Version:             12.5.0.6677
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Dumping database structure for cargotracker_uat
DROP DATABASE IF EXISTS `cargotracker_uat`;
CREATE DATABASE IF NOT EXISTS `cargotracker_uat` /*!40100 DEFAULT CHARACTER SET utf8 */;
USE `cargotracker_uat`;

-- Dumping structure for table cargotracker_uat.brand
DROP TABLE IF EXISTS `brand`;
CREATE TABLE IF NOT EXISTS `brand` (
  `BrandId` int(11) NOT NULL AUTO_INCREMENT,
  `VarietyId` int(11) NOT NULL,
  `BrandName` varchar(20) NOT NULL,
  `Description` varchar(50) DEFAULT NULL,
  `Active` bit(1) NOT NULL DEFAULT b'1',
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  PRIMARY KEY (`BrandId`),
  KEY `VarietyId` (`VarietyId`),
  CONSTRAINT `brand_ibfk_1` FOREIGN KEY (`VarietyId`) REFERENCES `varieties` (`VarietyId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.cargoallocation
DROP TABLE IF EXISTS `cargoallocation`;
CREATE TABLE IF NOT EXISTS `cargoallocation` (
  `allocationid` int(6) unsigned NOT NULL AUTO_INCREMENT,
  `shipperid` int(11) NOT NULL,
  `brandid` int(11) NOT NULL,
  `AvailbleQty` decimal(6,2) DEFAULT NULL,
  `orderid` int(11) DEFAULT NULL,
  `BLNO` int(11) DEFAULT NULL,
  `POD` varchar(50) DEFAULT NULL,
  `ReqQty` decimal(6,2) DEFAULT NULL,
  `AllocateQty` decimal(6,2) DEFAULT NULL,
  `BalanceQty` decimal(6,2) DEFAULT NULL,
  `CreatedBy` int(11) DEFAULT NULL,
  `CreatedDate` datetime DEFAULT NULL,
  `ModifiedBy` int(11) DEFAULT NULL,
  `ModifiedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`allocationid`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.cargoarrival
DROP TABLE IF EXISTS `cargoarrival`;
CREATE TABLE IF NOT EXISTS `cargoarrival` (
  `CargoArrivalId` int(11) NOT NULL AUTO_INCREMENT,
  `SupplierInvoiceNo` varchar(40) DEFAULT NULL,
  `VehicleNo` varchar(20) NOT NULL,
  `Supplier` varchar(40) DEFAULT NULL,
  `ShipperId` int(11) NOT NULL,
  `BrandId` int(11) NOT NULL,
  `UnloadingLocationId` int(11) NOT NULL,
  `DriverPhoneNo` varchar(20) NOT NULL,
  `BagsCount` int(11) NOT NULL,
  `BagSize` varchar(10) NOT NULL,
  `vehiclephoto` longblob,
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  `OriginId` int(11) DEFAULT NULL,
  `Collections` varchar(20) DEFAULT NULL,
  `ImgSrc` longtext,
  `IsCam` int(11) DEFAULT NULL,
  PRIMARY KEY (`CargoArrivalId`),
  KEY `ShipperId` (`ShipperId`),
  KEY `BrandId` (`BrandId`),
  KEY `UnloadingLocationId` (`UnloadingLocationId`),
  CONSTRAINT `cargoarrival_ibfk_1` FOREIGN KEY (`ShipperId`) REFERENCES `shipper` (`ShipperId`),
  CONSTRAINT `cargoarrival_ibfk_2` FOREIGN KEY (`BrandId`) REFERENCES `brand` (`BrandId`),
  CONSTRAINT `cargoarrival_ibfk_3` FOREIGN KEY (`UnloadingLocationId`) REFERENCES `unloadinglocations` (`UnloadingLocationId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.cargounloading
DROP TABLE IF EXISTS `cargounloading`;
CREATE TABLE IF NOT EXISTS `cargounloading` (
  `CargoUnloadingId` int(11) NOT NULL AUTO_INCREMENT,
  `VehicleNo` int(11) NOT NULL,
  `Weight` int(11) NOT NULL,
  `GROSSWT` decimal(11,2) DEFAULT NULL,
  `RECDWT` decimal(11,2) DEFAULT NULL,
  `NETTWT` decimal(11,2) DEFAULT NULL,
  `TAREWT` decimal(11,2) DEFAULT NULL,
  `BAGWT` int(11) NOT NULL,
  `SUPPLIERINVOICEPic` longblob,
  `WEIGHMENTSLIPPic` longblob,
  `VEHICLEPHOTOPic` longblob,
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  `Vech_ImgSrc` longtext,
  `Supplier_ImgSrc` longtext,
  `WeighmentSlip_ImgSrc` longtext,
  `No_ofBagsRecevied` int(11) NOT NULL,
  `Remark` varchar(100) DEFAULT NULL,
  `Rate` int(11) NOT NULL,
  `unloadinglocationId` int(11) DEFAULT NULL,
  `ShipperId` int(11) DEFAULT NULL,
  `BrandId` int(11) DEFAULT NULL,
  PRIMARY KEY (`CargoUnloadingId`),
  UNIQUE KEY `VehicleNo_index` (`VehicleNo`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.city
DROP TABLE IF EXISTS `city`;
CREATE TABLE IF NOT EXISTS `city` (
  `CityId` int(11) NOT NULL,
  `Name` varchar(100) DEFAULT NULL,
  `StateId` int(11) NOT NULL,
  PRIMARY KEY (`CityId`),
  KEY `StateId` (`StateId`),
  CONSTRAINT `city_ibfk_1` FOREIGN KEY (`StateId`) REFERENCES `state` (`StateId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.containerstuffing
DROP TABLE IF EXISTS `containerstuffing`;
CREATE TABLE IF NOT EXISTS `containerstuffing` (
  `ContainerStuffingId` int(11) NOT NULL AUTO_INCREMENT,
  `shipperId` int(11) DEFAULT NULL,
  `BrandId` int(11) NOT NULL,
  `orderId` int(11) NOT NULL,
  `OrderContainerID` int(11) NOT NULL,
  `LinerSeal` varchar(20) NOT NULL,
  `CustomSeal` varchar(20) NOT NULL,
  `LINERSEALPHOTO` longblob,
  `CONTAINERPHOTO` longblob,
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `modifieddate` datetime NOT NULL,
  `LinerImgSrc` longtext,
  `CustomImgSrc` longtext,
  `Remark` varchar(100) DEFAULT NULL,
  `FumigationImgSrc` longtext,
  `Fumigationphoto` longblob,
  `fumigationtype` varchar(50) DEFAULT NULL,
  `GelPackets` int(11) DEFAULT NULL,
  PRIMARY KEY (`ContainerStuffingId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.country
DROP TABLE IF EXISTS `country`;
CREATE TABLE IF NOT EXISTS `country` (
  `CountryId` int(11) NOT NULL DEFAULT '0',
  `ShortName` varchar(3) NOT NULL,
  `Name` varchar(150) NOT NULL,
  `PhoneCode` int(11) NOT NULL,
  `GMT` varchar(150) DEFAULT NULL,
  PRIMARY KEY (`CountryId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.errorlog
DROP TABLE IF EXISTS `errorlog`;
CREATE TABLE IF NOT EXISTS `errorlog` (
  `Id` int(11) NOT NULL AUTO_INCREMENT,
  `Session_Id` varchar(200) NOT NULL,
  `IsCookieless` smallint(6) NOT NULL,
  `IsNewSession` smallint(6) NOT NULL,
  `Source` varchar(200) NOT NULL,
  `StackTrace` text,
  `Message` text,
  `TargetSite` text,
  `ActionMethod` varchar(1000) DEFAULT NULL,
  `Controller` varchar(50) NOT NULL,
  `UserId` int(11) DEFAULT NULL,
  `Createddate` datetime NOT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.fumigationtype
DROP TABLE IF EXISTS `fumigationtype`;
CREATE TABLE IF NOT EXISTS `fumigationtype` (
  `FumigationTypeId` int(11) NOT NULL AUTO_INCREMENT,
  `FumigationName` varchar(100) NOT NULL,
  `Active` int(11) NOT NULL,
  PRIMARY KEY (`FumigationTypeId`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for procedure cargotracker_uat.GetAdminArrival_Data
DROP PROCEDURE IF EXISTS `GetAdminArrival_Data`;
DELIMITER //
CREATE PROCEDURE `GetAdminArrival_Data`($type varchar(20))
begin
if($type='All')then
select s.shipperId,s.ShipperName FROM shipper s
inner join orders o on  o.shippername=s.shipperid
where s.Active=1 and o.InvoiceStatus=1 order by s.ShipperName;-- shipperDdl

-- select BrandId,BrandName,varietyId from brand where active=1 order by BrandName;

select b.BrandId,b.BrandName,b.varietyId from brand b
inner join orderbrands ob on ob.brandid=b.BrandId
inner join orders o on o.orderid=ob.orderid
where b.active=1 and o.InvoiceStatus=1  order by b.BrandName;

end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.GetAllCreateOrder_Data
DROP PROCEDURE IF EXISTS `GetAllCreateOrder_Data`;
DELIMITER //
CREATE PROCEDURE `GetAllCreateOrder_Data`($type varchar(20))
begin
if($type='RefNo')then
SELECT orderId FROM orders ORDER BY orderId DESC LIMIT 1;

else
select shipperId,ShipperName FROM shipper where Active=1 order by ShipperName; -- shipperDdl

select VendorId,VendorName FROM vendor where vendorTypeId=1 and active=1 order by VendorName; -- fumigationCompany

select fumigationtypeId, FumigationName FROM fumigationtype where active=1 order by FumigationName; -- fumigationTypes

select VendorId,VendorName FROM vendor where vendorTypeId=2 and active=1 order by VendorName; -- Gelsupplier

select VendorId,VendorName FROM vendor where vendorTypeId=3 and active=1 order by VendorName; -- Surveyor

select varietyId,varietyName FROM varieties where active=1 and VarietyId in(select distinct VarietyId from brand)
order by varietyName;

select BrandId,BrandName,varietyId from brand where active=1 order by BrandName;

end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.GetCustomerUpdate
DROP PROCEDURE IF EXISTS `GetCustomerUpdate`;
DELIMITER //
CREATE PROCEDURE `GetCustomerUpdate`($shipperid int)
begin

CREATE TEMPORARY TABLE tmp
(
select b.brandname as BrandName,o.ShipperInvoiceNo as `Invoice#`,ifnull(date_format(o.PlanVesselDate,'%d-%b-%Y'),null) as `Planned Vessel Date`,SUM(ob.ContainerCount)as `Containers Required`,
 SUM((select count(orderbrandcontainerid) from orderbrandcontainer where brandid=ob.brandid and orderid=ob.orderid))as `Containers picked`,
 SUM((select count(containerstuffingid) from containerstuffing where orderid=ob.orderid and brandid=ob.brandid))as `Stuffing completed`,
 -- SUM(ob.OrderQty)as `Stock Required`,
 SUM(ob.OrderQty)as `Order Quantity`,
 SUM(ifnull((select SUM((bagscount*bagsize)/1000) from cargoarrival where brandid=ob.brandid and
 shipperid in(select shippername from orders where orderid=ob.orderid)),0)) as `Stock Arrived`,
 ((SUM(ob.OrderQty))-(SUM(ifnull((select SUM((bagscount*bagsize)/1000) from cargoarrival where brandid=ob.brandid and
 shipperid in(select shippername from orders where orderid=ob.orderid)),0))))as `Order pending`
from orderbrands ob
inner join brand b on b.brandid=ob.brandid
inner join orders o on o.orderid=ob.orderid
where ob.orderid in(select orderid from orders where shippername=$shipperid) and o.InvoiceStatus=1
GROUP BY ob.BrandId,o.ShipperInvoiceNo WITH ROLLUP
);
UPDATE tmp
SET BrandName = 'Total',`Planned Vessel Date`=' '
WHERE `Invoice#` IS NULL;

SELECT * FROM tmp;
select shipperName from shipper where shipperid=$shipperid;
drop  TEMPORARY TABLE tmp;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.GetOrderBrandBy_Id
DROP PROCEDURE IF EXISTS `GetOrderBrandBy_Id`;
DELIMITER //
CREATE PROCEDURE `GetOrderBrandBy_Id`($orderBrandId int,$type varchar(50),$orderId int,$shipperId int)
begin
set @orderId=(select orderId FROM orderbrands where OrderBrandsId=$orderBrandId);




if($type='brand')then
set @brandid=(select  BrandId  FROM orderbrands where orderbrandsid=$orderBrandId);

if exists(select cargoarrivalid from cargoarrival where shipperid=$shipperId and brandid=@brandid)then
set @isArrival=1;
else
set @isArrival=0;
end if;
select orderId,BrandId,Varietyid,OrderQty,perBagQty,ContainerCount,AllocatedQty,@isArrival as isArrival from orderbrands
where OrderBrandsId=$orderBrandId;
elseif($type='container')then
select ordercontainerId,orderId,BrandID,Varietyid,ContainerNumber,ifnull(date_format(Date,'%d-%b-%Y'),null) as Date
,LinerSeal,CustomSeal from ordercontainer
where OrderId=$orderBrandId;
else
set @brandid=(select ob.brandid FROM orderbrands ob inner join brand b on b.BrandId = ob.BrandID where ob.orderBrandsId=$orderBrandId);
set @varietyid=(select ob.varietyid FROM orderbrands ob inner join brand b on b.BrandId = ob.BrandID where ob.orderBrandsId=$orderBrandId);
select b.BrandName,ob.brandid,ob.varietyid,ob.PerBagQty,ob.OrderQty,ob.allocatedqty,ob.ContainerCount FROM orderbrands ob
inner join brand b on b.BrandId = ob.BrandID
where ob.orderBrandsId=$orderBrandId;

if not exists(select orderid from orderbrandcontainer where orderid=@orderId)then

 select orderContainerId,ContainerNumber,'0'as bagscount,(select sum(containercount) FROM orderbrands where orderid=@orderId)-
(select count(*) from orderbrandcontainer where orderid=@orderId)as TotalContainer,'0' as Ischecked
FROM ordercontainer where orderId=@orderId;
-- select orderContainerId,ContainerNumber,'0'as bagscount,(select sum(containercount) FROM orderbrands where orderid=@orderId)-
-- (select count(*) from orderbrandcontainer where orderid=@orderId)as TotalContainer,'0' as Ischecked, @brandid brandid, @varietyid varietyid
-- FROM orderContainer where orderId=@orderId and
 -- OrderContainerID not in(select OrderContainerID FROM orderbrandcontainer where orderid=@orderId);
 
 
select * from orderbrandcontainer where BrandID =@brandid and Varietyid =@varietyid ;
select * from orderbrandcontainer where OrderId =@orderId;
 else
 select distinct *, (SELECT COUNT(*) FROM orderbrandcontainer WHERE OrderContainerId = T.OrderContainerId) allocatedCount
 from (
 select  obc.orderbrandcontainerid,oc.orderContainerId,oc.ContainerNumber,obc.bagscount,(select  COUNT(*) from ordercontainer where orderid=@orderId)as TotalContainer,
 (CASE WHEN (obc.brandid=@brandid AND obc.varietyid=@varietyid)then  '1' else  '0' end)as Ischecked
 from orderbrandcontainer obc
inner join ordercontainer oc on oc.orderContainerId=obc.orderContainerId
where oc.orderid=@orderId and obc.brandid=@brandid and obc.Varietyid=@varietyid
 union
 select  obc.orderbrandcontainerid,oc.orderContainerId,oc.ContainerNumber,obc.bagscount,(select  COUNT(*) from ordercontainer where orderid=@orderId)as TotalContainer,
  (CASE WHEN (obc.brandid!=@brandid AND obc.varietyid!=@varietyid)then  '1' else  '0' end)as Ischecked 
 from orderbrandcontainer obc
inner join ordercontainer oc on oc.orderContainerId=obc.orderContainerId
 where oc.orderid=@orderId and obc.brandid!=@brandid and obc.Varietyid!=@varietyid 
union
SELECT 0,orderContainerId,ContainerNumber,'0'as bagscount, (select  COUNT(*) from ordercontainer where orderid=@orderId)as TotalContainer
,'0'as Ischecked from ordercontainer  
WHERE orderid=@orderId ) T
group by orderContainerId;
-- or ContainerNumber in (select distinct ContainerNumber from orderbrandcontainer where bagscount=0);
-- orderContainerId NOT IN (SELECT orderContainerId FROM orderbrandcontainer)
-- and orderid=@orderId;

select * from orderbrandcontainer where BrandID =@brandid and Varietyid =@varietyid;
select * from orderbrandcontainer where OrderId =@orderId;

 end if;
 
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.GetRemoteCargoCreate_Data
DROP PROCEDURE IF EXISTS `GetRemoteCargoCreate_Data`;
DELIMITER //
CREATE PROCEDURE `GetRemoteCargoCreate_Data`($type varchar(20),$shipperId int)
begin
if($type='All')then
select distinct s.shipperId,s.ShipperName from shipper s 
inner join orders o on s.shipperid = o.shipperName
where o.InvoiceStatus = 1;

select BrandId,BrandName,varietyId from brand where active=1;

select UnloadinglocationId,Unloadinglocation FROM unloadinglocations where active=1 order by UnloadingLocation;

select originId,Originname from origin where Active = 1 order by Originname;

elseif($type='getbrand')then

select distinct  b.BrandId,b.BrandName from orderbrands ob
inner join brand b on b.brandid=ob.brandid
where orderid in (select distinct(orderid) from orders where orders.InvoiceStatus=1
and orders.shipperName=$shipperId) order by b.BrandName ;
elseif($type='getshipper')then
select distinct c.shipperid,sh.shippername from cargoarrival c
inner join shipper sh on sh.shipperid=c.shipperid
where unloadinglocationid=$shipperId order by sh.shippername;

end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.GetRemoteContainerStuffingCreate_Data
DROP PROCEDURE IF EXISTS `GetRemoteContainerStuffingCreate_Data`;
DELIMITER //
CREATE PROCEDURE `GetRemoteContainerStuffingCreate_Data`($type varchar(20),$shipperId int,$BrandId int,$orderid int)
begin
if($type='All')then
select distinct s.shipperId,s.ShipperName from shipper s 
inner join orders o on s.shipperid = o.shipperName
where o.InvoiceStatus = 1;


select BrandId,BrandName from brand where active=1 order by BrandName;

select orderId ,shipperName, ShipperInvoiceNo from orders order by shipperInvoiceNo;

select orderContainerID ,orderId, ContainerNumber from ordercontainer order by ContainerNumber ;

elseif($type='getbrand')then

select distinct  b.BrandId,b.BrandName from orderbrands ob
inner join brand b on b.brandid=ob.brandid
where orderid in (select distinct(orderid) from orders where orders.InvoiceStatus=1
and orders.shipperName=$shipperId) order by b.BrandName ;

-- select OrderId,shipperInvoiceNo from orders where shipperName=$shipperId
-- and orders.InvoiceStatus=1 order by shipperInvoiceNo;

elseif($type='GetInvoice')Then
select o.orderid,o.shipperInvoiceNo from orders o
inner join orderbrands ob on ob.orderid=o.orderid
where o.Invoicestatus=1 and o.shipperName=$shipperid and ob.brandid=$BrandId order by o.shipperInvoiceNo;
-- select o.orderid,o.shipperInvoiceNo from orders o
-- inner join Cargoallocation ca on ca.orderid=o.orderid
-- where o.Invoicestatus=1 and ca.shipperid=$shipperid and ca.brandid=$BrandId; -- and ca.BalanceQty=0;

elseif($type='GetContainer')Then
-- select ordercontainerId, containerNumber from ordercontainer where orderid = $orderid;



-- select distinct oc.ordercontainerId , oc.containerNumber ,cs.shipperid,cs.BrandId from ordercontainer oc
-- inner join containerstuffing cs on cs.orderid = oc.orderid
-- where oc.ordercontainerId not in (select ordercontainerId from containerstuffing where orderid =  $orderid) 
-- and cs.shipperid = $shipperid  and cs.brandid = $BrandId;

select  oc.ordercontainerId , oc.containerNumber  from ordercontainer 
oc where oc.orderid=$orderid and 
oc.ordercontainerId not in (select ordercontainerId from containerstuffing where orderid =$orderid) ;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.LMS_Proc_InserPageAccess
DROP PROCEDURE IF EXISTS `LMS_Proc_InserPageAccess`;
DELIMITER //
CREATE PROCEDURE `LMS_Proc_InserPageAccess`(      
   p_cm_syscode int ,    
   p_um_syscode int ,    
   p_privateip varchar(100)/* =null */,    
   p_publicip varchar(100)/* =null */,    
   p_Module varchar(100),    
   p_ViewName varchar(100))
BEGIN    
   declare v_id bigint;    
     If    
EXISTS     
               (    
                  SELECT lms_static_pagesaccess.id, lms_static_pagesaccess.module, lms_static_pagesaccess.PageName, lms_static_pagesaccess.Active    
                  FROM lms_static_pagesaccess    
                  WHERE lms_static_pagesaccess.module = p_Module AND lms_static_pagesaccess.PageName = p_ViewName    
               )     
              
Then    
  SET v_id =     
               (    
                  SELECT lms_static_pagesaccess.id    
                  FROM lms_static_pagesaccess    
                  WHERE lms_static_pagesaccess.module = p_Module AND lms_static_pagesaccess.PageName = p_ViewName    
               );    
            INSERT rmspageaccess(    
               rmspageaccess.Page_id,     
               rmspageaccess.User_Syscode,     
               rmspageaccess.CM_Syscode,     
               rmspageaccess.PrivateIpAddress,     
               rmspageaccess.PublicIpAddress)    
               VALUES (    
                  v_id,     
                  p_um_syscode,     
                  p_cm_syscode,     
                  p_privateip,     
                  p_publicip);    
        -- SQLINES LICENSE FOR EVALUATION USE ONLY
        SELECT 1;    
    
Else    
-- SQLINES LICENSE FOR EVALUATION USE ONLY
select 0;    
End if;    
    
   END//
DELIMITER ;

-- Dumping structure for table cargotracker_uat.orderbrandcontainer
DROP TABLE IF EXISTS `orderbrandcontainer`;
CREATE TABLE IF NOT EXISTS `orderbrandcontainer` (
  `OrderBrandContainerID` int(11) NOT NULL AUTO_INCREMENT,
  `OrderContainerID` int(11) NOT NULL,
  `OrderId` int(11) NOT NULL,
  `BrandID` int(11) NOT NULL,
  `Varietyid` int(11) NOT NULL,
  `bagscount` int(11) NOT NULL,
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  PRIMARY KEY (`OrderBrandContainerID`),
  KEY `OrderContainerID` (`OrderContainerID`),
  KEY `OrderId` (`OrderId`),
  KEY `BrandID` (`BrandID`),
  KEY `Varietyid` (`Varietyid`),
  CONSTRAINT `orderbrandcontainer_ibfk_1` FOREIGN KEY (`OrderContainerID`) REFERENCES `ordercontainer` (`OrderContainerID`),
  CONSTRAINT `orderbrandcontainer_ibfk_2` FOREIGN KEY (`OrderId`) REFERENCES `orders` (`orderId`),
  CONSTRAINT `orderbrandcontainer_ibfk_3` FOREIGN KEY (`BrandID`) REFERENCES `brand` (`BrandId`),
  CONSTRAINT `orderbrandcontainer_ibfk_4` FOREIGN KEY (`Varietyid`) REFERENCES `varieties` (`VarietyId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.orderbrands
DROP TABLE IF EXISTS `orderbrands`;
CREATE TABLE IF NOT EXISTS `orderbrands` (
  `OrderBrandsId` int(11) NOT NULL AUTO_INCREMENT,
  `orderId` int(11) NOT NULL,
  `BrandID` int(11) NOT NULL,
  `Varietyid` int(11) NOT NULL,
  `OrderQty` decimal(6,2) NOT NULL,
  `perBagQty` decimal(6,2) DEFAULT NULL,
  `ContainerCount` int(11) NOT NULL,
  `AllocatedQty` int(11) DEFAULT NULL,
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  PRIMARY KEY (`OrderBrandsId`),
  KEY `orderId` (`orderId`),
  KEY `BrandID` (`BrandID`),
  KEY `Varietyid` (`Varietyid`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.ordercontainer
DROP TABLE IF EXISTS `ordercontainer`;
CREATE TABLE IF NOT EXISTS `ordercontainer` (
  `OrderContainerID` int(11) NOT NULL AUTO_INCREMENT,
  `orderId` int(11) NOT NULL,
  `BrandID` int(11) DEFAULT NULL,
  `Varietyid` int(11) DEFAULT NULL,
  `ContainerNumber` varchar(20) NOT NULL,
  `Date` datetime DEFAULT NULL,
  `LinerSeal` varchar(10) DEFAULT NULL,
  `CustomSeal` varchar(10) DEFAULT NULL,
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime DEFAULT NULL,
  `ModifiedBy` int(11) DEFAULT NULL,
  `ModifiedDate` datetime DEFAULT NULL,
  PRIMARY KEY (`OrderContainerID`),
  KEY `ordercontainer_ibfk_1` (`orderId`),
  KEY `ordercontainer_ibfk_2` (`BrandID`),
  KEY `ordercontainer_ibfk_3` (`Varietyid`),
  CONSTRAINT `ordercontainer_ibfk_1` FOREIGN KEY (`orderId`) REFERENCES `orders` (`orderId`),
  CONSTRAINT `ordercontainer_ibfk_2` FOREIGN KEY (`BrandID`) REFERENCES `brand` (`BrandId`),
  CONSTRAINT `ordercontainer_ibfk_3` FOREIGN KEY (`Varietyid`) REFERENCES `varieties` (`VarietyId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.orders
DROP TABLE IF EXISTS `orders`;
CREATE TABLE IF NOT EXISTS `orders` (
  `orderId` int(11) NOT NULL AUTO_INCREMENT,
  `ShipperInvoiceNo` varchar(30) DEFAULT NULL,
  `ShipperInvoice` datetime DEFAULT NULL,
  `shipperName` int(11) NOT NULL,
  `FumigationCompany` int(11) DEFAULT NULL,
  `Fumigationtype` varchar(30) DEFAULT NULL,
  `Gelsupplier` int(11) DEFAULT NULL,
  `GelPackets` int(11) DEFAULT NULL,
  `Surveyor` int(11) DEFAULT NULL,
  `ShippingBillNo` varchar(30) DEFAULT NULL,
  `ShippingBill` datetime DEFAULT NULL,
  `BLNo` varchar(30) DEFAULT NULL,
  `POD` varchar(30) DEFAULT NULL,
  `Remarks` varchar(100) DEFAULT NULL,
  `InvoiceStatus` int(11) NOT NULL,
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  `taxInvNo` varchar(20) DEFAULT NULL,
  `taxInvDate` datetime DEFAULT NULL,
  `BillSuppNo` varchar(20) DEFAULT NULL,
  `BillSuppDate` datetime DEFAULT NULL,
  `PlanVesselDate` datetime DEFAULT NULL,
  PRIMARY KEY (`orderId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.origin
DROP TABLE IF EXISTS `origin`;
CREATE TABLE IF NOT EXISTS `origin` (
  `OriginId` int(11) NOT NULL AUTO_INCREMENT,
  `Originname` varchar(30) NOT NULL,
  `Active` bit(1) NOT NULL DEFAULT b'1',
  `createddate` datetime NOT NULL,
  `modifieddate` datetime NOT NULL,
  PRIMARY KEY (`OriginId`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for procedure cargotracker_uat.SearchAllocate
DROP PROCEDURE IF EXISTS `SearchAllocate`;
DELIMITER //
CREATE PROCEDURE `SearchAllocate`($ddlshipper int,$ddlbrand int,
$status int,$frmdate varchar(50),$todate varchar(50),$type varchar(20))
begin
if($frmdate is not null and $todate is not null)then
select sh.shipperid,sh.shipperName,b.brandid,b.brandname,
(SUM(cu.Nettwt) - ifnull((select SUM(AllocateQty) from cargoallocation WHERE brandid=b.brandid and shipperid=sh.shipperid ),0))as weight
from cargounloading cu 
inner join cargoarrival c on c.cargoarrivalId=cu.vehicleNo
inner join shipper sh on sh.shipperid=c.shipperid
inner join brand b on b.brandid=c.brandid
inner join orders o on o.shipperName=sh.shipperid
where date_format(o.shippingBill,'%d-%b-%Y') >= $frmdate and
date_format(o.shippingBill,'%d-%b-%Y') <= $todate and
 case when ($ddlshipper is not null)then
   sh.shipperid=$ddlshipper
   else true
   end
   and
   case when ($ddlbrand is not null)then
   b.brandid=$ddlbrand
   else true
   end
   and
   case when ($status is not null)then
  o.InvoiceStatus=$status 
   else true
   end;
else
select sh.shipperid,sh.shipperName,b.brandid,b.brandname,
(SUM(cu.Nettwt) - ifnull((select SUM(AllocateQty) from cargoallocation WHERE brandid=b.brandid and shipperid=sh.shipperid ),0))as weight
from cargounloading cu 
inner join cargoarrival c on c.cargoarrivalId=cu.vehicleNo
inner join shipper sh on sh.shipperid=c.shipperid
inner join brand b on b.brandid=c.brandid
inner join orders o on o.shipperName=sh.shipperid
where 
 case when ($ddlshipper is not null)then
   sh.shipperid=$ddlshipper
   else true
   end
   and
   case when ($ddlbrand is not null)then
   b.brandid=$ddlbrand
   else true
   end
   and
   case when ($status is not null)then
  o.InvoiceStatus=$status 
   else true
   end;
end if;

end//
DELIMITER ;

-- Dumping structure for table cargotracker_uat.shipper
DROP TABLE IF EXISTS `shipper`;
CREATE TABLE IF NOT EXISTS `shipper` (
  `ShipperId` int(11) NOT NULL AUTO_INCREMENT,
  `ShipperCode` varchar(10) NOT NULL,
  `shipperName` varchar(30) DEFAULT NULL,
  `Address` varchar(100) NOT NULL,
  `CountryId` int(11) NOT NULL,
  `StateId` int(11) NOT NULL,
  `CityId` int(11) NOT NULL,
  `IEC` varchar(20) NOT NULL,
  `GST` varchar(20) NOT NULL,
  `Phonecode` varchar(5) NOT NULL,
  `Phone` varchar(10) NOT NULL,
  `Phonecode2` varchar(5) NOT NULL,
  `Phone2` varchar(10) DEFAULT NULL,
  `ReportingEmails` varchar(100) DEFAULT NULL,
  `Username` varchar(30) DEFAULT NULL,
  `Password` varchar(20) DEFAULT NULL,
  `Active` bit(1) NOT NULL DEFAULT b'1',
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  `lastsent` datetime DEFAULT NULL,
  `PhytoId` varchar(50) DEFAULT NULL,
  `PhytoPass` varchar(50) DEFAULT NULL,
  `shipPincode` varchar(10) DEFAULT NULL,
  `IsFirstlogin` bit(1) DEFAULT b'1',
  PRIMARY KEY (`ShipperId`),
  KEY `CountryId` (`CountryId`),
  KEY `StateId` (`StateId`),
  KEY `CityId` (`CityId`),
  CONSTRAINT `shipper_ibfk_1` FOREIGN KEY (`CountryId`) REFERENCES `country` (`CountryId`),
  CONSTRAINT `shipper_ibfk_2` FOREIGN KEY (`StateId`) REFERENCES `state` (`StateId`),
  CONSTRAINT `shipper_ibfk_3` FOREIGN KEY (`CityId`) REFERENCES `city` (`CityId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.shippingline
DROP TABLE IF EXISTS `shippingline`;
CREATE TABLE IF NOT EXISTS `shippingline` (
  `ShippingLineId` int(11) NOT NULL AUTO_INCREMENT,
  `ShippingLineName` varchar(30) DEFAULT NULL,
  `Description` varchar(50) DEFAULT NULL,
  `Active` bit(1) NOT NULL DEFAULT b'1',
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  PRIMARY KEY (`ShippingLineId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Data exporting was unselected.

-- Dumping structure for procedure cargotracker_uat.SP_Arrival_Excel
DROP PROCEDURE IF EXISTS `SP_Arrival_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_Arrival_Excel`($filter varchar(50),$type varchar(20),$Shipper varchar(20),$Brand varchar(20),$Status varchar(20))
begin
select date_format(C.CreateDate,'%d/%m/%Y') as ArrialDate ,C.VehicleNo,S.ShipperName,B.BrandName,UL.unloadinglocation,
C.DriverPhoneNo,C.BagsCount
from cargoarrival C
inner join shipper S On C.ShipperId = S.ShipperId
inner Join brand B On C.BrandId = B.BrandId
inner join unloadinglocations UL ON C.unloadinglocationId = UL.unloadinglocationId
where 
   case when ($Shipper is not null)then
   C.ShipperId = $Shipper
   else true
   end
   and
   case when ($Brand is not null)then
   C.BrandId = $Brand
   else true
   end
   and
   case when ($Status is not null)then
      CASE WHEN ($Status=1) -- yes
      THEN C.vehicleNo in (select vehicleno from cargoarrival)
      WHEN ($Status=2) -- no
      THEN C.Cargoarrivalid in (select cu.VehicleNo from cargounloading cu inner join cargoarrival c on cu.vehicleno = c.cargoarrivalid)
      WHEN ($Status=3) -- no
      THEN C.ShipperId in (select Shipperid from containerstuffing where shipperId =$Shipper and Brandid = $Brand)
       WHEN ($Status=4) -- no
      THEN C.Cargoarrivalid not in (select cu.VehicleNo from cargounloading cu inner join cargoarrival c on cu.vehicleno = c.cargoarrivalid)
      ELSE true
      END
   else true
   end
   and 
   case when ($filter is not null)then
   ( C.VehicleNo like concat('%',$filter,'%') or S.ShipperName like concat('%',$filter,'%') 
or B.BrandName like concat('%',$filter,'%') or UL.unloadinglocation like concat('%',$filter,'%') or
C.DriverPhoneNo like concat('%',$filter,'%') or C.BagsCount like concat('%',$filter,'%'))
   else true
   end
   order by  C.createdate  desc;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.Sp_CreateErrorEntry
DROP PROCEDURE IF EXISTS `Sp_CreateErrorEntry`;
DELIMITER //
CREATE PROCEDURE `Sp_CreateErrorEntry`(
  $Session_Id VARCHAR(200),
  $IsCookieless Tinyint(1),
  $IsNewSession Tinyint(1),
  $Source VARCHAR(200),
  $StackTrace VARCHAR(2000),
  $Message text,
  $TargetSite VARCHAR(100),
  $ActionMethod VARCHAR(50),
  $Controller VARCHAR(50),
  $User_Id INT
 
)
BEGIN
  INSERT INTO errorlog(Session_Id, IsCookieless, IsNewSession, Source, StackTrace,Message ,TargetSite ,ActionMethod ,Controller ,UserId,Createddate)
  VALUES($Session_Id ,$IsCookieless ,$IsNewSession ,$Source ,$StackTrace ,$Message ,$TargetSite ,$ActionMethod ,$Controller ,$User_Id, sysdate());
END//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_DeleteAllocations
DROP PROCEDURE IF EXISTS `SP_DeleteAllocations`;
DELIMITER //
CREATE PROCEDURE `SP_DeleteAllocations`($allocationId int)
begin
if exists(select allocationId from cargoallocation where allocationid=$allocationId)then
delete from cargoallocation where allocationid=$allocationId;
select '1';
else
select '0';
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_DeleteOpertionOrders
DROP PROCEDURE IF EXISTS `SP_DeleteOpertionOrders`;
DELIMITER //
CREATE PROCEDURE `SP_DeleteOpertionOrders`($OrderBrandsId int,$type varchar(10))
begin
if($type='brand')then
if exists(select OrderBrandsId from orderbrands where OrderBrandsId=$OrderBrandsId)then
delete from orderbrands WHERE OrderBrandsId =$OrderBrandsId;
select '1';
else
select '0';
end if;
else
if exists(select orderContainerId from ordercontainer where orderContainerId=$OrderBrandsId)then
delete from orderbrandcontainer WHERE orderContainerId = $OrderBrandsId;
delete from ordercontainer WHERE orderContainerId =$OrderBrandsId;
select '1';
else
select '0';
end if;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetAdminArrivalAndShipperList
DROP PROCEDURE IF EXISTS `SP_GetAdminArrivalAndShipperList`;
DELIMITER //
CREATE PROCEDURE `SP_GetAdminArrivalAndShipperList`($CargoArrivalId INT)
BEGIN
   CALL SP_GetAdminCargoArrivalList($CargoArrivalId);
   CALL SP_GetShipperwiseDetail();
END//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetAdminArrival_Excel
DROP PROCEDURE IF EXISTS `SP_GetAdminArrival_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_GetAdminArrival_Excel`($filter varchar(50),$type varchar(20))
begin
if($type='ShipperWise')then
select distinct B.BrandName as Brand,S.ShipperName as Shipper,
(select count(vehicleno) as NoOfTrucks_Arrived from cargoarrival cd where brandid=C.BrandId and shipperid=C.ShipperId)as NoOfTrucks_Arrived,
(select count(cu.vehicleno) from cargounloading cu 
inner join cargoarrival cx on cx.CargoArrivalId = cu.vehicleNo 
where  cx.BrandId =C.BrandId and cx.ShipperId =C.ShipperId) as TruckUnloaded,
(
(select count(vehicleno) as NoOfTrucks_Arrived from cargoarrival cd where brandid=C.BrandId and shipperid=C.ShipperId) -
(select count(cu.vehicleno) from cargounloading cu inner join cargoarrival cx on cx.CargoArrivalId = cu.vehicleNo where  cx.BrandId =C.BrandId and cx.ShipperId =C.ShipperId)
) as TruckPendingUnloaded,
(select sum(BagSize*BagsCount) from cargoarrival where ShipperId = C.ShipperId and BrandId = C.BrandId) as QtyArrived,
(select ifnull(sum(BagSize*BagsCount),0) from cargoarrival where ShipperId =C.ShipperId and BrandId =C.BrandId
and cargoarrivalid not in(select vehicleno from cargounloading
where vehicleno in (select cargoarrivalid from cargoarrival where ShipperId =C.ShipperId and BrandId =C.BrandId) ))as QtyPending
-- ,date_format(CU.CreateDate,'%d-%b-%Y') as CargoUnloadingDate,v.VarietyName as TypeName
from cargoarrival C
-- inner join cargounloading CU on C.CargoArrivalId = CU.vehicleNo
inner join brand B on C.BrandId = B.BrandId
-- inner join varieties v on v.VarietyId = B.VarietyId -- added by akhilesh pal
inner join shipper S on C.ShipperId = S.ShipperId
-- inner join cargounloading cu on C.cargoarrivalid = cu.vehicleNo
where B.BrandName like concat('%',$filter,'%') or S.ShipperName like concat('%',$filter,'%') ;
-- or  vehicleno like concat('%',$filter,'%') or vehicleno like concat('%',$filter,'%') or BagSize*BagsCount like concat('%',$filter,'%')
-- or BagSize*BagsCount like concat('%',$filter,'%');
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetAdminCargoArrivalList
DROP PROCEDURE IF EXISTS `SP_GetAdminCargoArrivalList`;
DELIMITER //
CREATE PROCEDURE `SP_GetAdminCargoArrivalList`($CargoArrivalId int)
begin
if($CargoArrivalId!=0)then
select CargoArrivalId,ShipperId,BrandId,SupplierInvoiceNo,VehicleNo,Supplier,UnloadingLocationId,DriverPhoneNo,
BagsCount,BagSize,OriginId,Collections,ImgSrc from cargoarrival
where CargoArrivalId=$CargoArrivalId
ORDER BY CreateDate desc;
else
CREATE TEMPORARY TABLE tmp1 (BrandId INT, ShipperId INT, BrandName VARCHAR(200), ShipperName VARCHAR(200), cargoarrivalid VARCHAR(20),CreateDate datetime);

INSERT INTO tmp1

select C.BrandId,C.ShipperId,B.BrandName,S.ShipperName, C.cargoarrivalid,date_format(C.CreateDate,'%d-%b-%Y') as CreateDate
from cargoarrival C
inner join brand B on C.BrandId = B.BrandId
inner join orderbrands OB on OB.BrandId = B.BrandId
inner join orders o on o.orderid = OB.orderid
inner join shipper S on C.ShipperId = S.ShipperId
where C.ShipperId = S.ShipperId and C.BrandId =B.BrandId and o.invoicestatus in (1)
 AND C.CreateDate = (SELECT MAX(CreateDate) FROM cargoarrival WHERE BrandId = C.BrandId AND ShipperId = C.ShipperId)
-- and C.BrandId not in (select distinct brandid from orderbrands where orderid  in (select orderid  from orders where  invoicestatus=3))
order by C.cargoarrivalid desc,C.CreateDate desc;

CREATE TEMPORARY TABLE tmp_qtyPending (BrandId INT NULL, ShipperId INT NULL, QtyPending DOUBLE);-- VARCHAR(65535));
INSERT INTO tmp_qtyPending
select t.BrandId, t.ShipperId, ifnull(sum(BagSize*BagsCount)/1000,0) from cargoarrival t  
where t.CreateDate = (SELECT MAX(CreateDate) FROM cargoarrival WHERE BrandId = t.BrandId AND ShipperId = t.ShipperId)
-- and t.brandid not in (select distinct brandid from orderbrands where orderid  in (select orderid  from orders where  invoicestatus=3))
GROUP BY t.BrandId, t.ShipperId
order by t.CreateDate desc;


SELECT c.CreateDate, t.BrandId,t.ShipperId,t.BrandName,t.ShipperName  , (SELECT COUNT(c.vehicleno) FROM cargoarrival c WHERE c.brandid=t.BrandId and c.shipperid=t.ShipperId) NoOfTrucks_Arrived,
(select count(cu.vehicleno) from cargounloading cu 
inner join cargoarrival cx on cx.CargoArrivalId = cu.vehicleNo 
where  cx.BrandId =t.BrandId and cx.ShipperId =t.ShipperId) as TruckUnloaded,
(select sum(BagSize*BagsCount)/1000 from cargoarrival where ShipperId = t.ShipperId and BrandId = t.BrandId) as QtyArrived,
IFNULL(q.QtyPending, 0) QtyPending
FROM tmp1 t
left join tmp_qtyPending q on q.ShipperId = t.ShipperId and q.BrandId = t.BrandId
 LEFT JOIN cargoarrival c ON c.brandid=t.BrandId and c.shipperid=t.ShipperId
where c.CreateDate = (SELECT MAX(CreateDate) FROM cargoarrival WHERE BrandId = t.BrandId AND ShipperId = t.ShipperId)
 GROUP BY  t.BrandId,t.ShipperId,t.BrandName,t.ShipperName, q.QtyPending
 ORDER BY t.CreateDate desc;


 DROP TEMPORARY TABLE tmp1;
 DROP TEMPORARY TABLE tmp_qtyPending;

end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetAdminCargoArrivalListCutomer
DROP PROCEDURE IF EXISTS `SP_GetAdminCargoArrivalListCutomer`;
DELIMITER //
CREATE PROCEDURE `SP_GetAdminCargoArrivalListCutomer`($shipperid int)
begin

CREATE TEMPORARY TABLE tmp1 (BrandId INT, ShipperId INT, BrandName VARCHAR(200), ShipperName VARCHAR(200), cargoarrivalid VARCHAR(20),CreateDate datetime);

INSERT INTO tmp1
select distinct C.BrandId,C.ShipperId,B.BrandName,S.ShipperName, C.cargoarrivalid,C.CreateDate
-- ,o.PlanVesselDate,o.taxInvno,o.taxInvDate,o.BillsuppNo,o.BillSuppDate, C.SupplierInvoiceNo,
from cargoarrival C
inner join brand B on C.BrandId = B.BrandId 
inner join orderbrands OB on OB.BrandId = B.BrandId
inner join orders o on o.orderid = OB.orderid
inner join shipper S on C.ShipperId = S.ShipperId
WHERE C.ShipperId=$shipperid and o.invoicestatus in (1);

CREATE TEMPORARY TABLE tmp_qtyPending (BrandId INT NULL, ShipperId INT NULL, QtyPending DOUBLE);-- VARCHAR(65535));
INSERT INTO tmp_qtyPending
select t.BrandId, t.ShipperId, ifnull(sum(BagSize*BagsCount)/1000,0) from cargoarrival t  where -- t.ShipperId =1 and t.BrandId =1
 t.cargoarrivalid not in (select vehicleno from cargounloading
where vehicleno in (select cargoarrivalid from cargoarrival where ShipperId = t.ShipperId and BrandId =t.BrandId) )
GROUP BY t.BrandId, t.ShipperId;




SELECT DISTINCT t.BrandId,t.ShipperId,t.BrandName,t.ShipperName  , (SELECT COUNT(c.vehicleno) FROM cargoarrival c WHERE c.brandid=t.BrandId and c.shipperid=t.ShipperId) NoOfTrucks_Arrived,t.CreateDate,
(select count(cu.vehicleno) from cargounloading cu 
inner join cargoarrival cx on cx.CargoArrivalId = cu.vehicleNo 
where  cx.BrandId =t.BrandId and cx.ShipperId =t.ShipperId) as TruckUnloaded,
(select sum(BagSize*BagsCount)/1000 from cargoarrival where ShipperId = t.ShipperId and BrandId = t.BrandId) as QtyArrived,
IFNULL(q.QtyPending, 0) QtyPending
FROM tmp1 t
left join tmp_qtyPending q on q.ShipperId = t.ShipperId and q.BrandId = t.BrandId

-- LEFT JOIN cargoarrival c ON c.brandid=t.BrandId and c.shipperid=t.ShipperId
-- ' LEFT JOIN cargoarrival c2 ON c2.brandid=t.BrandId and c2.shipperid=t.ShipperId AND c2.cargoarrivalid not in (', (SELECT vehicleno FROM tmp_cargounloading), ')',
 GROUP BY t.BrandId,t.ShipperId,t.BrandName,t.ShipperName, q.QtyPending
 order  by  t.CreateDate desc;


DROP TEMPORARY TABLE tmp1;
DROP TEMPORARY TABLE tmp_qtyPending;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetAdminContainerList
DROP PROCEDURE IF EXISTS `SP_GetAdminContainerList`;
DELIMITER //
CREATE PROCEDURE `SP_GetAdminContainerList`($BrandId int,$shipperid int,$type varchar(20))
begin
if($type='info')then
select distinct C.BrandId,C.ShipperId,B.BrandName,S.ShipperName,
(select count(vehicleno) from cargoarrival cd where brandid=C.BrandId and shipperid=C.ShipperId)as NoOfTrucks_Arrived,
(select count(cu.vehicleno) from cargounloading cu 
inner join cargoarrival cx on cx.CargoArrivalId = cu.vehicleNo 
where  cx.BrandId =C.BrandId and cx.ShipperId =C.ShipperId) as TruckUnloaded,
(select (ifnull(sum(BagSize*BagsCount),0)/1000) from cargoarrival where ShipperId = C.ShipperId and BrandId = C.BrandId) as QtyArrived,
(select (ifnull(sum(BagSize*BagsCount),0)/1000) from cargoarrival where ShipperId =C.ShipperId and BrandId =C.BrandId
and cargoarrivalid not in(select vehicleno from cargounloading
where vehicleno in (select cargoarrivalid from cargoarrival where ShipperId =C.ShipperId and BrandId =C.BrandId) ))as QtyPending
from cargoarrival C
inner join brand B on C.BrandId = B.BrandId
inner join shipper S on C.ShipperId = S.ShipperId
where C.BrandId = $BrandId and S.shipperid = $shipperid;
else
select cs.ContainerStuffingId,o.ShipperInvoiceNo, oc.ContainerNumber,oc.Date,obc.bagscount,oc.LinerSeal,oc.CustomSeal,cs.createdate
-- ,cs.LinerImgSrc,cs.CustomImgSrc,cs.FumigationImgSrc
from containerstuffing cs
inner join orders o on cs.orderId = o.orderId
inner join ordercontainer oc on oc.OrderContainerID = cs.OrderContainerID
inner join orderbrandcontainer obc on obc.OrderContainerID=cs.OrderContainerID
where cs.brandid=$BrandId and cs.shipperid=$shipperid;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetAdminTruckDetailsList
DROP PROCEDURE IF EXISTS `SP_GetAdminTruckDetailsList`;
DELIMITER //
CREATE PROCEDURE `SP_GetAdminTruckDetailsList`($BrandId int,$shipperid int)
begin
if($BrandId!=0)then
select c.CargoarrivalId, c.createDate,c.shipperId,s.ShipperName,c.BrandId,B.BrandName,c.Supplier,c.UnloadinglocationId,
UL.Unloadinglocation,c.SupplierInvoiceNo,c.originId,O.OriginName,c.BagSize,
c.BagsCount,c.DriverPhoneNo,c.VehicleNo
-- , c.ImgSrc
,

CU.Rate,
CU.GrossWT,
CU.TAREWT,
CU.RECDWT,
CU.NETTWT,
(c.BagsCount * c.BagSize)/1000  as MTS,
date_format(CU.CreateDate,'%d-%b-%Y') as CargoUnloadingDate,v.VarietyName as TypeName

from cargoarrival c
inner join cargounloading CU on c.CargoArrivalId = CU.vehicleNo
inner join shipper s on c.shipperId = s.ShipperId
inner join brand B on c.BrandId = B.BrandId
inner join varieties v on v.VarietyId = B.VarietyId -- added by akhilesh pal  
inner join unloadinglocations UL on c.UnloadingLocationId = UL.UnloadingLocationId
inner join origin O on c.OriginId = O.OriginId
where c.ShipperId = $shipperid and c.BrandId = $BrandId 
order by c.createDate desc;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetAllocate_Excel
DROP PROCEDURE IF EXISTS `SP_GetAllocate_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_GetAllocate_Excel`($filter varchar(50),$ddlshipper int,$ddlbrand int,
$status int,$frmdate varchar(50),$todate varchar(50))
begin
if($ddlshipper!='' && $ddlbrand!='' && $status!='')then
select sh.shipperName,b.brandname,
(SUM(cu.Nettwt) - ifnull((select SUM(AllocateQty) from cargoallocation WHERE brandid=b.brandid and shipperid=sh.shipperid ),0))as weight
from cargounloading cu 
inner join cargoarrival c on c.cargoarrivalId=cu.vehicleNo
inner join shipper sh on sh.shipperid=c.shipperid
inner join brand b on b.brandid=c.brandid
inner join orders o on o.shipperName=sh.shipperid
where sh.shipperid=$ddlshipper and b.brandid=$ddlbrand and o.InvoiceStatus=$status and date_format(o.shippingBill,'%d-%b-%Y') >= $frmdate and
date_format(o.shippingBill,'%d-%b-%Y') <= $todate and (sh.shipperName like concat('%',$filter,'%') or b.brandname like concat('%',$filter,'%') )
group by shipperName,brandname;
else
select sh.shipperName as Shipper,b.brandname as Brand,
(SUM(cu.Nettwt) - ifnull((select SUM(AllocateQty) from cargoallocation WHERE brandid=b.brandid and shipperid=sh.shipperid ),0))as `Available Qty(MTS)`
from cargounloading cu 
inner join cargoarrival c on c.cargoarrivalId=cu.vehicleNo
inner join shipper sh on sh.shipperid=c.shipperid
inner join brand b on b.brandid=c.brandid
where
sh.shipperName like concat('%',$filter,'%') or b.brandname like concat('%',$filter,'%') 
group by shipperName,brandname;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetAllocate_View_Excel
DROP PROCEDURE IF EXISTS `SP_GetAllocate_View_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_GetAllocate_View_Excel`($filter varchar(50) , $type varchar(50),$ddlshipper int,
$ddlbrand int,$status int,$frmdate varchar(50),$todate varchar(50),$source int)
begin
select * from (select  sh.shippername as Shipper,b.brandname as Brand,
(select ifnull(SUM(OrderQty),0) from orderbrands where brandid=c.brandid and orderid in(select orderid from orders where shipperName=c.shipperid and  invoicestatus=1))as `Total Required(MTS)`,
ifnull((SELECT SUM(AllocateQty) FROM cargoallocation WHERE ShipperId = sh.ShipperId AND brandId = b.brandid),0)as `Allocated(MTS)`,
-- ifnull(sum(ca.balanceQty),0)as balanceQty,
((select ifnull(SUM(OrderQty),0) from orderbrands where brandid=c.brandid and orderid in(select orderid from orders where shipperName=c.shipperid and  invoicestatus=1))-(ifnull((SELECT SUM(AllocateQty) FROM cargoallocation WHERE ShipperId = sh.ShipperId AND brandId = b.brandid),0)))as `Pending(MTS)`,
(sum(cu.Nettwt) - ifnull((select SUM(AllocateQty) from cargoallocation WHERE brandid=b.brandid and shipperid=sh.shipperid ),0))as AvlQty_MTS
from cargounloading cu 
inner join cargoarrival c on c.cargoarrivalId=cu.vehicleNo
inner join shipper sh on sh.shipperid=c.shipperid
inner join brand b on b.brandid=c.brandid 
left join cargoallocation ca on ca.shipperid=c.shipperid 
left join orders o on o.orderid=ca.orderid 
and ca.brandid = b.BrandId   
-- group by sh.shipperName,b.brandname 
-- order by cu.createdate desc)a where weight!=0;
where
CASE WHEN ($frmdate is not null ) THEN
o.shippingBill>= str_to_date($frmdate,'%d-%b-%Y')
ELSE true
END
and
CASE WHEN ( $todate is not null) THEN
o.shippingBill<= str_to_date($todate,'%d-%b-%Y')
ELSE true
END
and
case when ($ddlshipper is not null)then
   sh.shipperid=$ddlshipper
   else true
   end
   and
   case when ($ddlbrand is not null)then
   b.brandid=$ddlbrand
   else true
   end
   and
   case when ($status is not null and $status!=0)then
   o.InvoiceStatus=$status 
   else true
   end
     group by sh.shippername,b.brandname
    ) tbl 
    
     where  AvlQty_MTS!=0 and-- tbl.`Availble Qty(MTS)` !=0 and
   case when ($filter is not null)then
   (tbl.Shipper like concat('%',$filter,'%') or tbl.Brand like concat('%',$filter,'%')or tbl.`Total Required(MTS)` like concat('%',$filter,'%') or tbl.`Pending(MTS)` like concat('%',$filter,'%'))
   else true
   end
   and
    case when ($source is not null)then
      CASE WHEN ($source=2) -- no
      THEN  `Pending(MTS)`!= 0
      WHEN ($source=3) -- no
      THEN `Pending(MTS)` = 0
      ELSE true
      END
   else true
   end;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetArrivalList
DROP PROCEDURE IF EXISTS `SP_GetArrivalList`;
DELIMITER //
CREATE PROCEDURE `SP_GetArrivalList`($CargoArrivalId int,$Type varchar(50))
begin
if($Type='View')then
if($CargoArrivalId!=0)then
select C.CargoArrivalId,C.ShipperId,S.ShipperName,C.BrandId,B.BrandName,C.SupplierInvoiceNo,C.VehicleNo,C.Supplier,C.UnloadingLocationId,UL.unloadinglocation,C.DriverPhoneNo,
C.BagsCount,C.BagSize,C.OriginId,O.OriginName,C.Collections,C.ImgSrc,C.IsCam from cargoarrival C
inner join shipper S On C.ShipperId = S.ShipperId
inner Join brand B On C.BrandId = B.BrandId
inner join unloadinglocations UL ON C.unloadinglocationId = UL.unloadinglocationId
inner join origin O on C.originId = O.OriginId
where CargoArrivalId=$CargoArrivalId;

else
select date_format(C.CreateDate,'%d-%b-%Y') as CreateDate,C.CargoarrivalId,C.VehicleNo,C.ShipperId,S.ShipperName,C.BrandId,B.BrandName,C.unloadinglocationId,UL.unloadinglocation,
C.DriverPhoneNo,C.BagsCount
from cargoarrival C
inner join shipper S On C.ShipperId = S.ShipperId
inner Join brand B On C.BrandId = B.BrandId
inner join unloadinglocations UL ON C.unloadinglocationId = UL.unloadinglocationId
order by  C.CargoarrivalId desc ,C.CreateDate  desc;
end if;
else
select ifnull(Imgsrc,'')as Imgsrc from cargoarrival where CargoArrivalId=$CargoArrivalId;
end if;


end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetArrivalSearchData
DROP PROCEDURE IF EXISTS `SP_GetArrivalSearchData`;
DELIMITER //
CREATE PROCEDURE `SP_GetArrivalSearchData`($Shipper int,$Brand int,$Status int)
begin
select C.CargoarrivalId,C.VehicleNo,C.ShipperId,S.ShipperName,C.BrandId,B.BrandName,C.unloadinglocationId,UL.unloadinglocation,
C.DriverPhoneNo,C.BagsCount,C.ImgSrc,date_format(C.CreateDate,'%d-%b-%Y') as CreateDate
from cargoarrival C
inner join shipper S On C.ShipperId = S.ShipperId
inner Join brand B On C.BrandId = B.BrandId
inner join unloadinglocations UL ON C.unloadinglocationId = UL.unloadinglocationId
where 
   case when ($Shipper is not null)then
   C.ShipperId = $Shipper
   else true
   end
   and
   case when ($Brand is not null)then
   C.BrandId = $Brand
   else true
   end
   and
   case when ($Status is not null)then
      CASE WHEN ($Status=1) -- yes
      THEN C.vehicleNo in (select vehicleno from cargoarrival)
      WHEN ($Status=2) -- no
      THEN C.Cargoarrivalid in (select cu.VehicleNo from cargounloading cu inner join cargoarrival c on cu.vehicleno = c.cargoarrivalid)
      WHEN ($Status=3) -- no
      THEN C.ShipperId in (select Shipperid from containerstuffing where shipperId =$Shipper and Brandid = $Brand)
       WHEN ($Status=4) -- no
      THEN C.Cargoarrivalid not in (select cu.VehicleNo from cargounloading cu inner join cargoarrival c on cu.vehicleno = c.cargoarrivalid)
      ELSE true
      END
   else true
   end;

end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetBagsArrived
DROP PROCEDURE IF EXISTS `SP_GetBagsArrived`;
DELIMITER //
CREATE PROCEDURE `SP_GetBagsArrived`($CargoArrivalId int)
begin
select BagsCount from cargoarrival where CargoArrivalId=$CargoArrivalId;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetBrandsList
DROP PROCEDURE IF EXISTS `SP_GetBrandsList`;
DELIMITER //
CREATE PROCEDURE `SP_GetBrandsList`($brandid int)
begin
if($brandid!=0)then
select BrandId,VarietyId,BrandName,Description,Active from brand
where brandid=$brandid;
else
select vt.varietyName as varityType,b.BrandId,b.VarietyId,b.BrandName,b.Description,
case when b.Active=1 then 'Active' else 'Inactive' end as Active from brand b
inner join varieties vt on vt.varietyid=b.varietyid;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetCargoAllo
DROP PROCEDURE IF EXISTS `SP_GetCargoAllo`;
DELIMITER //
CREATE PROCEDURE `SP_GetCargoAllo`($orderid int,$type varchar(30),$shipperid int,$brandid int)
begin

if($type='pageload')then
select sh.shipperid,sh.shipperName,b.brandid,b.brandname
(SUM(cu.Nettwt) - ifnull((select SUM(AllocateQty) from cargoallocation WHERE brandid=b.brandid and shipperid=sh.shipperid ),0))as weight
from cargounloading cu 
inner join cargoarrival c on c.cargoarrivalId=cu.vehicleNo
inner join shipper sh on sh.shipperid=c.shipperid
inner join brand b on b.brandid=c.brandid group by shipperName,brandname
order by cu.createdate;


elseif($type='ddlinvoice')then
select o.orderid,o.shipperInvoiceNo from orders o
inner join orderbrands ob on ob.orderid=o.orderid
where o.Invoicestatus=1 and o.shipperName=$shipperid and ob.brandid=$brandid order by o.shipperInvoiceNo;
elseif($type='allocationview')then

select * from (select sh.shipperid,sh.shippername,b.brandid,b.brandname,
(select ifnull(SUM(OrderQty),0) from orderbrands where
brandid=c.brandid and orderid in(select orderid from orders where shipperName=c.shipperid and  invoicestatus=1))as ReqQty,

ifnull((SELECT SUM(AllocateQty) FROM cargoallocation inner  join orders o on o.orderId = cargoallocation.orderid WHERE ShipperId = sh.ShipperId AND brandId = b.brandid and o.invoicestatus=1 ),0)as allocateQty,
-- ifnull(sum(ca.balanceQty),0)as balanceQty,
(
(select ifnull(SUM(OrderQty),0) from orderbrands where brandid=c.brandid and 
orderid in(select orderid from orders where shipperName=c.shipperid and  invoicestatus=1))
-

(ifnull((SELECT SUM(AllocateQty) 
FROM cargoallocation inner  join orders o on o.orderId = cargoallocation.orderid  WHERE ShipperId = sh.ShipperId AND brandId = b.brandid  and invoicestatus=1 ),0))

)as balanceQty,
 -- (sum(cu.Nettwt) - ifnull((select SUM(AllocateQty) from cargoallocation WHERE brandid=b.brandid and shipperid=sh.shipperid ),0))as weight
--  (  
-- (select ifnull(SUM(OrderQty),0) from orderbrands where brandid=c.brandid and orderid in(select orderid from orders where shipperName=c.shipperid and  invoicestatus=1 ))
-- -
-- (ifnull((select SUM(AllocateQty) 
-- from cargoallocation inner  join orders o on o.orderId = cargoallocation.orderid WHERE brandid=b.brandid and shipperid=sh.shipperid  ),0)))as weight
-- (ifnull((select SUM(BalanceQty) from cargoallocation inner  join orders o on o.orderId = cargoallocation.orderid WHERE brandid=b.brandid and shipperid=sh.shipperid and  invoicestatus  in(1,2,3)  ),0)) as weight
-- (select ReqQty-allocateQty) as weight
((ifnull((select SUM(BalanceQty) 
 from cargoallocation inner  join orders o on o.orderId = cargoallocation.orderid 
 WHERE brandid=b.brandid and shipperid=sh.ShipperId and  invoicestatus  in(1,2,3)  ),0))
 +
ifnull((SELECT sum(orderQty) FROM orderbrands where brandid = b.brandid  and orderid in (  select oo.orderid from orders oo
inner join orderbrands ob on ob.orderid=oo.orderid
where oo.Invoicestatus=1 and oo.shipperName=sh.shipperid and ob.brandid=b.brandid and oo.orderid not in  (select orderid from  cargoallocation where shipperid=sh.shipperid )))
,0)
 )
as weight


from cargounloading cu 
inner join cargoarrival c on c.cargoarrivalId=cu.vehicleNo
inner join shipper sh on sh.shipperid=c.shipperid
inner join brand b on b.brandid=c.brandid 
left join cargoallocation ca on ca.shipperid=c.shipperid 
left join orders o on o.orderid=ca.orderid 
and ifnull(ca.brandid,0) = b.BrandId  -- where o.Invoicestatus=1
group by shipperName,brandname 
order by cu.createdate desc)aaaa;  -- where weight!=0;

elseif($type='geteditdata')then
select o.orderid,o.shipperInvoiceNo from orders o
inner join orderbrands ob on ob.orderid=o.orderid
where o.Invoicestatus=1 and o.shipperName=$shipperid and ob.brandid=$brandid order by o.shipperInvoiceNo;

if exists(select * from cargoallocation c LEFT join orders o on o.orderid=c.orderid where shipperid=$shipperid and brandid=$brandid and o.Invoicestatus=1)then
select distinct c.allocationid,o.shipperinvoiceNo,c.ReqQty,c.allocateQty,
c.balanceQty,c.orderid,c.BLNO,c.POD 
-- (SUM(cu.Nettwt) - ifnull((select SUM(AllocateQty) from cargoallocation WHERE brandid=c.BrandId and shipperid=sh.shipperid),0))as weight
from cargoallocation c
LEFT join orders o on o.orderid=c.orderid
LEFT join shipper sh on sh.shipperid=c.shipperid
LEFT join cargoarrival cx on c.brandid = cx.BrandId
LEFT join cargounloading cu on cx.CargoArrivalId = cu.VehicleNo
where c.shipperid=$shipperid and c.brandid=$brandid and o.Invoicestatus=1;
else
select '0';
end if;
else
select o.BLNo,o.POD,sum(ob.OrderQty)as OrderQty from orders o
inner join orderbrands ob on ob.orderid=o.orderid
where o.orderid=$orderid and ob.brandid=$brandid group by BLNo, POD;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetContainerImg
DROP PROCEDURE IF EXISTS `SP_GetContainerImg`;
DELIMITER //
CREATE PROCEDURE `SP_GetContainerImg`($ContainerStuffingId int,$Type varchar(50))
begin
if($Type='container')then
select ifnull(CustomImgSrc,'')as Imgsrc from containerstuffing where ContainerStuffingId=$ContainerStuffingId;
elseif($Type='liner')then
select ifnull(LinerImgSrc,'')as Imgsrc from containerstuffing where ContainerStuffingId=$ContainerStuffingId;
else
select ifnull(FumigationImgSrc,'')as Imgsrc from containerstuffing where ContainerStuffingId=$ContainerStuffingId;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetContainerListInfo
DROP PROCEDURE IF EXISTS `SP_GetContainerListInfo`;
DELIMITER //
CREATE PROCEDURE `SP_GetContainerListInfo`($BrandId int,$shipperid int)
begin
if($BrandId!=0 and $shipperid!=0)then
select oc.ContainerNumber,obc.bagscount,oc.LinerSeal,oc.CustomSeal,cs.createdate,cs.LinerImgSrc,cs.CustomImgSrc from containerstuffing cs
inner join ordercontainer oc on oc.OrderContainerID = cs.OrderContainerID
inner join orderbrandcontainer obc on obc.OrderContainerID=cs.OrderContainerID
where cs.brandid=$BrandId and cs.shipperid=$shipperid;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetContainerStatus_Excel
DROP PROCEDURE IF EXISTS `SP_GetContainerStatus_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_GetContainerStatus_Excel`($filter varchar(50),$type varchar(20),$BrandId int,$shipperid int)
begin
select o.ShipperInvoiceNo, oc.ContainerNumber,oc.Date,obc.bagscount,oc.LinerSeal,oc.CustomSeal,cs.createdate as DateofStuffing 
from containerstuffing cs
inner join ordercontainer oc on oc.OrderContainerID = cs.OrderContainerID
inner join orderbrandcontainer obc on obc.OrderContainerID=cs.OrderContainerID
inner join orders o on cs.orderid = o.orderid
where
case when($BrandId is not null)then
cs.brandid=$BrandId
else true
end
and
case when($shipperid is not null)then
cs.shipperid=$shipperid
else true
end
and
case when($filter is not null)then
 o.OrderId = CAST($filter as unsigned)
 -- (o.ShipperInvoiceNo like concat('%',$filter,'%') or oc.ContainerNumber like concat('%',$filter,'%') or oc.Date like concat('%',$filter,'%') or obc.bagscount like concat('%',$filter,'%') or oc.LinerSeal like concat('%',$filter,'%')
-- or oc.CustomSeal like concat('%',$filter,'%'))
else true
end;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetCountry_state_city
DROP PROCEDURE IF EXISTS `SP_GetCountry_state_city`;
DELIMITER //
CREATE PROCEDURE `SP_GetCountry_state_city`($type varchar(50))
begin
if($type='country')then
select * from country;
elseif($type='state')then
select * from state;
else
select * from city;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetCustomerArrivalList
DROP PROCEDURE IF EXISTS `SP_GetCustomerArrivalList`;
DELIMITER //
CREATE PROCEDURE `SP_GetCustomerArrivalList`($UserId int)
begin
set @shipperid=(select shipperid from shipper where ShipperId=$UserId);
CREATE TEMPORARY TABLE tmpcus
(
select b.brandname as BrandName,o.ShipperInvoiceNo as `InvoiceNo`,ifnull(date_format(o.PlanVesselDate,'%d-%b-%Y'),null) as `PlannedVesselDate`,SUM(ob.ContainerCount)as `ContainersRequired`,
 SUM((select count(orderbrandcontainerid) from orderbrandcontainer where brandid=ob.brandid and orderid=ob.orderid))as `Containerspicked`,
 SUM((select count(containerstuffingid) from containerstuffing where orderid=ob.orderid and brandid=ob.brandid))as `Stuffingcompleted`,
 SUM(ob.OrderQty)as `OrderQuantity`,
 SUM(ifnull((select SUM((bagscount*bagsize)/1000) from cargoarrival where brandid=ob.brandid and
 shipperid in(select shippername from orders where orderid=ob.orderid)),0)) as `StockArrived`,
 ((SUM(ob.OrderQty))-(SUM(ifnull((select SUM((bagscount*bagsize)/1000) from cargoarrival where brandid=ob.brandid and
 shipperid in(select shippername from orders where orderid=ob.orderid)),0))))as `Orderpending`,
 (case when(o.Invoicestatus=1)then 'Open'  when o.Invoicestatus=2 THEN 'Closed' else 'Disabled' end)as Status
from orderbrands ob
inner join brand b on b.brandid=ob.brandid
inner join orders o on o.orderid=ob.orderid
where ob.orderid in(select orderid from orders where shippername=@shipperid) and o.InvoiceStatus=1
GROUP BY ob.BrandId,o.ShipperInvoiceNo WITH ROLLUP
);
UPDATE tmpcus
SET BrandName = 'Total',`PlannedVesselDate`=' '
WHERE `InvoiceNo` IS NULL;

SELECT * FROM tmpcus;
drop  TEMPORARY TABLE tmpcus;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetCustomerContainerList
DROP PROCEDURE IF EXISTS `SP_GetCustomerContainerList`;
DELIMITER //
CREATE PROCEDURE `SP_GetCustomerContainerList`($BrandId int,$OrderId int,$type varchar(20))
begin
if($type='info')then

select o.ShipperInvoiceNo,ob.BrandId,o.orderId,
(select count(vehicleno) from cargoarrival cd where shipperid=o.ShipperName and Brandid = ob.Brandid)as NoOfTrucks_Arrived,
(select count(cu.vehicleno) from cargounloading cu 
inner join cargoarrival cx on cx.CargoArrivalId = cu.vehicleNo 
where cx.shipperid=o.ShipperName and cx.Brandid = ob.Brandid) as TruckUnloaded,
ob.AllocatedQty as Bags,ob.OrderQty as MTS,
(case when(o.Invoicestatus=1)then 'Open'  when o.Invoicestatus=2 THEN 'Closed' else 'Disabled' end)as Status
from orders o
inner join orderbrands ob on o.orderId = ob.orderid
where o.orderid = $OrderId and ob.brandId = $BrandId;
else
select cs.orderid,oc.ContainerNumber,oc.LinerSeal,oc.CustomSeal,cs.CreateDate,cs.LinerImgSrc,cs.CustomImgSrc
from ordercontainer oc
inner join containerstuffing cs on oc.OrderContainerID = cs.ordercontainerId
where cs.orderid = $OrderId and cs.brandid = $BrandId;

end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetCustomerTruckDetailsList
DROP PROCEDURE IF EXISTS `SP_GetCustomerTruckDetailsList`;
DELIMITER //
CREATE PROCEDURE `SP_GetCustomerTruckDetailsList`($BrandId int,$OrderId int)
begin
if($BrandId!=0)then
select c.Createdate,c.VehicleNo,c.supplier,c.BagsCount,c.DriverPhoneNo,o.orderId,
(case when(o.Invoicestatus=1)then 'Open'  when o.Invoicestatus=2 THEN 'Closed' else 'Disabled' end)as Status,
o.Remarks,c.ImgSrc,

CU.Rate,
CU.GrossWT,
CU.TAREWT,
CU.RECDWT,
CU.NETTWT,
(c.BagsCount * c.BagSize)/1000  as MTS,
date_format(CU.CreateDate,'%d-%b-%Y') as CargoUnloadingDate,v.VarietyName as TypeName


from cargoarrival c
inner join orders o on o.shipperName = c.shipperId
inner join cargounloading CU on c.CargoArrivalId = CU.vehicleNo
inner join shipper s on c.ShipperId = s.ShipperId
inner join brand b on c.BrandId = b.BrandId
 inner join varieties v on v.VarietyId = b.VarietyId -- added by akhilesh pal  
where o.orderid = $OrderId and c.BrandId = $BrandId;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetDataToSend
DROP PROCEDURE IF EXISTS `SP_GetDataToSend`;
DELIMITER //
CREATE PROCEDURE `SP_GetDataToSend`($shipperid int,$type varchar(20))
begin
if($type='order')then
select o.ShipperInvoiceNo as `Invoice No.`,DATE_FORMAT(o.ShipperInvoice,'%d-%b-%Y') as `Invoice Date`,
v.vendorName as Fumigation,ft.FumigationName as `Fumigation Type`,o.Gelpackets as `Gel packets`,vs.vendorName as Surveyor,o.shippingBillNo as `shipping Bill No.`,date_format(o.shippingbill,'%d-%b-%Y') as `Bill Date`,
(case when(o.Invoicestatus=1)then 'Open'  when o.Invoicestatus=2 THEN 'Closed' else 'Disabled' end)as Status
-- o.BLNo,(select sum(containercount) from orderbrands where orderId=o.orderId) as containercount -- ,ob.containercount
from orders o
inner join shipper sh on sh.shipperId=o.shipperName
inner join vendor v on v.vendorid=o.fumigationCompany
inner join fumigationtype ft on ft.fumigationTypeId=o.fumigationtype
inner join vendor vs on vs.vendorid=o.Surveyor and o.shipperName=$shipperid;
select shipperName from shipper where shipperid=$shipperid;
elseif($type='container')then
select distinct(oc.ContainerNumber)as `Container No.`,obc.bagscount as `Bags Count`,oc.LinerSeal as `Liner Seal`,oc.CustomSeal as `Custom Seal`,DATE_FORMAT(cs.createdate,'%d-%b-%Y') as `Stuffing Date` from containerstuffing cs
inner join ordercontainer oc on oc.OrderContainerID = cs.OrderContainerID
inner join orderbrandcontainer obc on obc.OrderContainerID=cs.OrderContainerID
where cs.shipperid=$shipperid;
select shipperName from shipper where shipperid=$shipperid;
elseif($type='truck')then
select distinct B.BrandName as `Brand`,
UL.Unloadinglocation as `Unloading Location`,c.SupplierInvoiceNo as `Supplier Inv.No.`,O.OriginName as `Origin`,c.BagSize as `Bag Size(Kgs)`,
c.BagsCount as `Bags Count`,c.DriverPhoneNo as `Driver Phone`,c.VehicleNo as `Vehicle No.`
from cargoarrival c
inner join shipper s on c.shipperId = s.ShipperId
inner join brand B on c.BrandId = B.BrandId
inner join unloadinglocations UL on c.UnloadingLocationId = UL.UnloadingLocationId
inner join origin O on c.OriginId = O.OriginId
where c.ShipperId =$shipperid;
select shipperName from shipper where shipperid=$shipperid;
else
select '0';
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetInvoiceList
DROP PROCEDURE IF EXISTS `SP_GetInvoiceList`;
DELIMITER //
CREATE PROCEDURE `SP_GetInvoiceList`($BrandId int)
begin
select distinct o.orderId, ShipperInvoiceNo from orders o
inner join  orderbrands ob on ob.orderId = o.orderId
where ob.brandid = $BrandId;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetLinearCustomByContainer
DROP PROCEDURE IF EXISTS `SP_GetLinearCustomByContainer`;
DELIMITER //
CREATE PROCEDURE `SP_GetLinearCustomByContainer`($orderContainerID int)
begin
if($orderContainerID!=0)then
if exists(select orderContainerID from  orderbrandcontainer where orderContainerID = $orderContainerID) then
      begin
        select oc.LinerSeal,oc.CustomSeal,o.Fumigationtype,o.GelPackets from ordercontainer oc
        inner join orders o on oc.orderid = o.orderid
        where orderContainerID = $orderContainerID;
      end;
else
    begin
        select '0';
    end;
end if;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetOrderList
DROP PROCEDURE IF EXISTS `SP_GetOrderList`;
DELIMITER //
CREATE PROCEDURE `SP_GetOrderList`($orderId int)
begin
if($orderId!=0)then
select o.orderId,o.ShipperInvoiceNo,ifnull(date_format(o.ShipperInvoice,'%d-%b-%Y'),null) as ShipperInvoice,
o.shipperName,o.FumigationCompany,o.Fumigationtype ,o.Gelsupplier,o.GelPackets,o.Surveyor,o.ShippingBillNo,
ifnull(date_format(o.ShippingBill,'%d-%b-%Y'),null) as ShippingBill,o.BLNo,o.POD,o.Remarks,o.InvoiceStatus,
o.taxInvNo,ifnull(date_format(o.taxInvDate,'%d-%b-%Y'),null)as taxInvDate,o.BillSuppNo,ifnull(date_format(o.BillSuppDate,'%d-%b-%Y'),null)as BillSuppDate,
ifnull(date_format(o.PlanVesselDate,'%d-%b-%Y'),null)as PlanVesselDate,
sh.shipperName ShipName from orders o
inner join shipper sh on sh.shipperid=o.shipperName
where orderId=$orderId;



select o.orderid,o.shippername, b.BrandName,v.VarietyName,ob.OrderBrandsId,ob.PerBagQty,ob.OrderQty,ob.AllocatedQty,ob.ContainerCount from orderbrands ob
inner join brand b on b.BrandId=ob.BrandID
inner join orders o on o.orderId=ob.orderId
inner join varieties v ON v.VarietyId = ob.VarietyId
where ob.orderId=$orderId;

select sum(ContainerCount) from orderbrands where orderId=$orderId;

-- inner join orderbrands ob on ob.orderId=o.orderId where o.orderId=$orderId;
else
select o.orderId ,ifnull((select GROUP_CONCAT(b.brandname) from orderbrands ob
inner join brand b on b.brandid=ob.brandid
where orderid=o.orderId group by orderid),'') as Brandname
,o.ShipperInvoiceNo,date_format(o.ShipperInvoice,'%d-%b-%Y') as ShipperInvoice,sh.shipperCode,sh.shipperName,
v.vendorName as FumigationCompany,o.fumigationtype,o.gelpackets,vs.vendorName as Surveyor,o.shippingBillNo,date_format(o.shippingbill,'%d-%b-%Y') as shippingbill,
o.BLNo,(select sum(containercount) from orderbrands where orderId=o.orderId) as containercount -- ,ob.containercount
,case when o.InvoiceStatus=1 then 'Open' when o.InvoiceStatus=2 then 'Closed' when o.InvoiceStatus=3 then 'Disabled' end as Status
from orders o
inner join shipper sh on sh.shipperId=o.shipperName
inner join vendor v on v.vendorid=o.fumigationCompany
-- right join orderbrands ob on ob.orderid=o.orderId
-- inner join fumigationtype ft on ft.fumigationTypeId=o.fumigationtype
inner join vendor vs on vs.vendorid=o.Surveyor;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetOrderList_test
DROP PROCEDURE IF EXISTS `SP_GetOrderList_test`;
DELIMITER //
CREATE PROCEDURE `SP_GetOrderList_test`($orderId int)
begin
if($orderId!=0)then
select o.orderId,o.ShipperInvoiceNo,ifnull(date_format(o.ShipperInvoice,'%d-%b-%Y'),null) as ShipperInvoice,
o.shipperName,o.FumigationCompany,o.Fumigationtype ,o.Gelsupplier,o.GelPackets,o.Surveyor,o.ShippingBillNo,
ifnull(date_format(o.ShippingBill,'%d-%b-%Y'),null) as ShippingBill,o.BLNo,o.POD,o.Remarks,o.InvoiceStatus,
o.taxInvNo,ifnull(date_format(o.taxInvDate,'%d-%b-%Y'),null)as taxInvDate,o.BillSuppNo,ifnull(date_format(o.BillSuppDate,'%d-%b-%Y'),null)as BillSuppDate,
ifnull(date_format(o.PlanVesselDate,'%d-%b-%Y'),null)as PlanVesselDate,
sh.shipperName ShipName from orders o
inner join shipper sh on sh.shipperid=o.shipperName
where orderId=$orderId;



select o.orderid,o.shippername, b.BrandName,v.VarietyName,ob.OrderBrandsId,ob.PerBagQty,ob.OrderQty,ob.AllocatedQty,ob.ContainerCount from orderbrands ob
inner join brand b on b.BrandId=ob.BrandID
inner join orders o on o.orderId=ob.orderId
inner join varieties v ON v.VarietyId = ob.VarietyId
where ob.orderId=$orderId;

select sum(ContainerCount) from orderbrands where orderId=$orderId;

-- inner join orderbrands ob on ob.orderId=o.orderId where o.orderId=$orderId;
else
select o.orderId ,ifnull((select GROUP_CONCAT(b.brandname) from orderbrands ob
inner join brand b on b.brandid=ob.brandid
where orderid=o.orderId group by orderid),'') as Brandname
,o.ShipperInvoiceNo,date_format(o.ShipperInvoice,'%d-%b-%Y') as ShipperInvoice,sh.shipperCode,sh.shipperName,
v.vendorName as FumigationCompany,o.fumigationtype,o.gelpackets,vs.vendorName as Surveyor,o.shippingBillNo,date_format(o.shippingbill,'%d-%b-%Y') as shippingbill,
o.BLNo,(select sum(containercount) from orderbrands where orderId=o.orderId) as containercount -- ,ob.containercount
from orders o
inner join shipper sh on sh.shipperId=o.shipperName
inner join vendor v on v.vendorid=o.fumigationCompany
-- right join orderbrands ob on ob.orderid=o.orderId
-- inner join fumigationtype ft on ft.fumigationTypeId=o.fumigationtype
inner join vendor vs on vs.vendorid=o.Surveyor;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetOrderSearchData
DROP PROCEDURE IF EXISTS `SP_GetOrderSearchData`;
DELIMITER //
CREATE PROCEDURE `SP_GetOrderSearchData`($FromDate varchar(20),$ToDate varchar(20),$BillFrmDt varchar(20),$BillToDt varchar(20),$Status varchar(20))
begin
select o.orderId,ifnull((select GROUP_CONCAT(b.brandname) from orderbrands ob
inner join brand b on b.brandid=ob.brandid
where orderid=o.orderId group by orderid),'') as Brandname,o.ShipperInvoiceNo,
ifnull(date_format(o.ShipperInvoice,'%d-%b-%Y'),null) as ShipperInvoice,
sh.shipperCode,sh.shipperName,
v.vendorName as FumigationCompany,o.fumigationtype,o.gelpackets,vs.vendorName as Surveyor,o.shippingBillNo,
ifnull(date_format(o.shippingbill,'%d-%b-%Y'),null) as shippingbill,
o.BLNo,(select sum(containercount) from orderbrands where orderId=o.orderId) as containercount,o.InvoiceStatus -- ,ob.containercount
from orders o
inner join shipper sh on sh.shipperId=o.shipperName
inner join vendor v on v.vendorid=o.fumigationCompany
-- inner join fumigationtype ft on ft.fumigationTypeId=o.fumigationtype
inner join vendor vs on vs.vendorid=o.Surveyor
where
case when ($FromDate is not null)then
o.ShipperInvoice >= str_to_date($FromDate,'%d-%b-%Y')
   else true
   end
   and
 case when($ToDate is not null)then
o.ShipperInvoice<= str_to_date($ToDate,'%d-%b-%Y')
else true
end
and
 case when($BillFrmDt is not null)then
o.ShippingBill>= str_to_date($BillFrmDt,'%d-%b-%Y')
else true
end
and
 case when($BillToDt is not null)then
o.ShippingBill <= str_to_date($BillToDt,'%d-%b-%Y')
else true
end
and
 case when($Status is not null)then
o.InvoiceStatus=$Status
else true
end;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetOrderStatus_Excel
DROP PROCEDURE IF EXISTS `SP_GetOrderStatus_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_GetOrderStatus_Excel`($filter varchar(50),$type varchar(20))
begin
if($type='OrderStatus')then
select b.brandname as BrandName,o.ShipperInvoiceNo as `InvoiceNo`,ifnull(date_format(o.PlanVesselDate,'%d-%b-%Y'),null) as `PlannedVesselDate`,SUM(ob.ContainerCount)as `ContainersRequired`,
 SUM((select count(orderbrandcontainerid) from orderbrandcontainer where brandid=ob.brandid and orderid=ob.orderid))as `Containerspicked`,
 SUM((select count(containerstuffingid) from containerstuffing where orderid=ob.orderid and brandid=ob.brandid))as `Stuffingcompleted`,
 SUM(ob.OrderQty)as `Order Required`,
 SUM(ifnull((select SUM((bagscount*bagsize)/1000) from cargoarrival where brandid=ob.brandid and
 shipperid in(select shippername from orders where orderid=ob.orderid)),0)) as `StockArrived`,
 ((SUM(ob.OrderQty))-(SUM(ifnull((select SUM((bagscount*bagsize)/1000) from cargoarrival where brandid=ob.brandid and
 shipperid in(select shippername from orders where orderid=ob.orderid)),0))))as `Order Pending`,
 (case when(o.Invoicestatus=1)then 'Open'  when o.Invoicestatus=2 THEN 'Closed' else 'Disabled' end)as Status
from orderbrands ob
inner join brand b on b.brandid=ob.brandid
inner join orders o on o.orderid=ob.orderid
where ob.orderid in(select orderid from orders where shippername=@shipperid) and o.InvoiceStatus=1
GROUP BY ob.BrandId,o.ShipperInvoiceNo WITH ROLLUP;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetOrders_Excel
DROP PROCEDURE IF EXISTS `SP_GetOrders_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_GetOrders_Excel`($filter varchar(50),$type varchar(20),$FromDate varchar(20),$ToDate varchar(20),$BillFrmDt varchar(20),$BillToDt varchar(20),$Status varchar(20))
begin
select o.orderId as `Ref#`,ifnull((select GROUP_CONCAT(b.brandname) from orderbrands ob
inner join brand b on b.brandid=ob.brandid
where orderid=o.orderId group by orderid),'') as BrandName,o.ShipperInvoiceNo as `Shipper Invoice No.`,o.ShipperInvoice as `Shipper Invoice Date`,
sh.shipperCode as `Shipper Code`,sh.shipperName as `Shipper Name` ,
v.vendorName as `Fumigation Company`,o.fumigationtype as`Fumigation`,o.gelpackets as `Gel Packets`,vs.vendorName as Surveyor,
(select sum(containercount) from orderbrands where orderId=o.orderId) as `No.of Containers`,o.shippingBillNo as `Shipping Bill No`,
o.shippingbill as `Shipping Bill Date`,
o.BLNo as `BLNO` -- ,ob.containercount
from orders o
inner join shipper sh on sh.shipperId=o.shipperName
inner join vendor v on v.vendorid=o.fumigationCompany
-- inner join fumigationtype ft on ft.fumigationTypeId=o.fumigationtype
inner join vendor vs on vs.vendorid=o.Surveyor
where
case when ($FromDate is not null)then
o.ShipperInvoice >= str_to_date($FromDate,'%d-%b-%Y')
   else true
   end
   and
 case when($ToDate is not null)then
o.ShipperInvoice<= str_to_date($ToDate,'%d-%b-%Y')
else true
end
and
 case when($BillFrmDt is not null)then
o.ShippingBill>= str_to_date($BillFrmDt,'%d-%b-%Y')
else true
end
and
 case when($BillToDt is not null)then
o.ShippingBill <= str_to_date($BillToDt,'%d-%b-%Y')
else true
end
and
 case when($Status is not null)then
o.InvoiceStatus=$Status
else true
end
and
 case when($filter is not null)then
 (o.ShipperInvoiceNo like concat('%',$filter,'%') or o.ShipperInvoice like concat('%',$filter,'%') or sh.shipperCode like concat('%',$filter,'%')
or sh.shipperName like concat('%',$filter,'%') or v.vendorName like concat('%',$filter,'%') or o.fumigationtype like concat('%',$filter,'%') or vs.vendorName like concat('%',$filter,'%'))
else true
end;

end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetRemotecargoarrivalList
DROP PROCEDURE IF EXISTS `SP_GetRemotecargoarrivalList`;
DELIMITER //
CREATE PROCEDURE `SP_GetRemotecargoarrivalList`($CargoArrivalId int,$User_id int)
begin
if($CargoArrivalId!=0)then
select CargoArrivalId,ShipperId,BrandId,SupplierInvoiceNo,VehicleNo,Supplier,UnloadingLocationId,DriverPhoneNo,
BagsCount,BagSize,OriginId,Collections,ImgSrc from cargoarrival
where CargoArrivalId=$CargoArrivalId;
else

select distinct C.CargoArrivalId,C.ShipperId,C.BrandId,C.SupplierInvoiceNo,B.BrandName,S.ShipperName,C.VehicleNo,C.createDate as ArrivalDate,
 cu.CreateDate as UnloadingDate,o.invoicestatus
from cargoarrival C
inner join brand B on C.BrandId = B.BrandId
inner join shipper S on C.ShipperId = S.ShipperId
inner join orders o on C.ShipperId = o.shipperName
inner join orderbrands ob on ob.BrandId = B.BrandId and ob.orderid=o.orderid
left join cargounloading cu on C.CargoArrivalId = cu.VehicleNo
where o.InvoiceStatus = 1  order by C.CargoArrivalId desc;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetRemoteCargoUnloadingList
DROP PROCEDURE IF EXISTS `SP_GetRemoteCargoUnloadingList`;
DELIMITER //
CREATE PROCEDURE `SP_GetRemoteCargoUnloadingList`($CargoUnloadingId int,$User_id int)
begin
if($CargoUnloadingId!=0)then
select CargoUnloadingId,VehicleNo,GROSSWT,TAREWT,BAGWT,RECDWT,NETTWT,Vech_ImgSrc,
Supplier_ImgSrc , WeighmentSlip_ImgSrc,No_ofBagsRecevied,Rate,Remark,unloadinglocationId,ShipperId,BrandId,
(select bagscount from cargoarrival where CargoArrivalId=(select VehicleNo from cargounloading 
where CargoUnloadingId=$CargoUnloadingId )) as BagsCount from cargounloading
where CargoUnloadingId=$CargoUnloadingId;
else
select C.CargoUnloadingId,C.VehicleNo as Cargoarrival,A.VehicleNo as vehicleNo,A.BagsCount,A.ShipperId,S.ShipperName,A.BrandId,B.BrandName,
A.CreateDate as ArrivalDate,C.CreateDate as UnloadingDate,C.No_ofBagsRecevied,C.Rate,C.Remark
from cargounloading C
inner join cargoarrival A on C.VehicleNo = A.CargoArrivalId
inner join shipper S on A.ShipperId = S.ShipperId
inner join brand B on A.BrandId = B.BrandId
where EXISTS(SELECT 1 FROM orders WHERE ShipperName =A.shipperid AND InvoiceStatus = 1) 
order by C.CargoUnloadingId desc;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetRemoteContainerStuffingList
DROP PROCEDURE IF EXISTS `SP_GetRemoteContainerStuffingList`;
DELIMITER //
CREATE PROCEDURE `SP_GetRemoteContainerStuffingList`($ContainerStuffingId int,$User_id int)
begin
if($ContainerStuffingId!=0)then
select ContainerStuffingId,shipperId,BrandId,orderId,OrderContainerID,LinerSeal,CustomSeal,LinerImgSrc,
CustomImgSrc,Remark,FumigationImgSrc,fumigationtype,GelPackets from containerstuffing
where ContainerStuffingId = $ContainerStuffingId;
else
select A.ContainerStuffingId, A.shipperId,B.ShipperName,A.BrandId,C.BrandName,A.orderId,D.ShipperInvoiceNo,A.OrderContainerID,E.ContainerNumber,
A.LinerSeal,A.CustomSeal from containerstuffing A
inner join shipper B on A.shipperId = B.shipperId
inner join brand  C on A.BrandId = C.BrandId
inner join orders  D on A.OrderId = D.orderId
inner join ordercontainer E on A.OrderContainerID = E.OrderContainerID
order by A.ContainerStuffingId desc;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetSearchDataByDate
DROP PROCEDURE IF EXISTS `SP_GetSearchDataByDate`;
DELIMITER //
CREATE PROCEDURE `SP_GetSearchDataByDate`($FromDate varchar(20),$ToDate varchar(20),$shipperId int,$BrandId int)
begin
select  c.ShipperId,c.BrandId,s.shipperName,b.BrandName, date_format(c.CreateDate,'%d-%b-%Y') as CreateDate,c.Supplier,c.SupplierInvoiceNo,c.BagsCount,c.VehicleNo,CU.Rate,CU.GrossWT,CU.TAREWT,
CU.RECDWT,c.BagSize,CU.NETTWT,c.ShipperId,c.BrandId,
(select (c.BagsCount * c.BagSize)/1000)  as MTS
from cargoarrival c
inner join cargounloading CU on c.CargoArrivalId = CU.vehicleNo
inner join shipper s on c.ShipperId = s.ShipperId
inner join brand b on c.BrandId = b.BrandId
where
case when($FromDate is not null)then
c.CreateDate>= str_to_date($FromDate,'%d-%b-%Y')
else true
end
and
case when( $ToDate is not null)then
c.CreateDate<= str_to_date($ToDate,'%d-%b-%Y')
else true
end
and
case when( $shipperId is not null)then
c.ShipperId = $shipperId
else true
end
and
case when( $BrandId is not null)then
c.BrandId = $BrandId
else true
end;

end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetSearchDataByInvoice
DROP PROCEDURE IF EXISTS `SP_GetSearchDataByInvoice`;
DELIMITER //
CREATE PROCEDURE `SP_GetSearchDataByInvoice`($Invoice int,$Shipper int,$Brand int)
begin
select o.ShipperInvoiceNo, oc.ContainerNumber,oc.Date,obc.bagscount,oc.LinerSeal,oc.CustomSeal,cs.createdate,cs.LinerImgSrc,cs.CustomImgSrc,cs.FumigationImgSrc 
from containerstuffing cs
inner join ordercontainer oc on oc.OrderContainerID = cs.OrderContainerID
inner join orderbrandcontainer obc on obc.OrderContainerID=cs.OrderContainerID
inner join orders o on cs.orderid = o.orderid
where o.orderId = $Invoice and cs.shipperId = $Shipper and cs.brandid = $Brand
;
-- case when($Invoice is not null)then
-- o.ShipperInvoiceNo = $Invoice
-- else true
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetShipperInfoToSend
DROP PROCEDURE IF EXISTS `SP_GetShipperInfoToSend`;
DELIMITER //
CREATE PROCEDURE `SP_GetShipperInfoToSend`($type varchar(20),$shipperid int)
begin
if($type='info')then
select shipperId,ShipperName,ifnull(date_format(lastsent,'%d-%b-%Y %h-%i %p'),'') as SentDate from shipper;
elseif($type='updatetime')then
update shipper set  lastsent=now() where shipperId=$shipperid;
select date_format(lastsent,'%d-%b-%Y %h-%i %p')as lastsent from shipper where shipperId=$shipperid;
else
select ReportingEmails from shipper where shipperId=$shipperid;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetShipperList
DROP PROCEDURE IF EXISTS `SP_GetShipperList`;
DELIMITER //
CREATE PROCEDURE `SP_GetShipperList`($shipperid int)
begin
if($shipperid!=0)then
select sh.ShipperId,sh.ShipperCode,sh.ShipperName,sh.Address,sh.CityId,sh.StateId,sh.CountryId,ci.Name as City,s.Name as State,c.Name as Country,
sh.IEC,sh.GST,sh.Phonecode,sh.Phone,sh.Phonecode2,sh.Phone2,sh.ReportingEmails,sh.Username,sh.Password,sh.Active,sh.PhytoId,sh.PhytoPass,sh.shipPincode from shipper sh
inner join city ci on ci.CityId=sh.CityId
inner join state s on s.StateId=sh.StateId
inner join country c on c.CountryId=sh.CountryId where shipperId=$shipperid ;
else
select sh.ShipperId,sh.ShipperCode,sh.ShipperName,sh.Address,ci.Name as City,s.Name as State,c.Name as Country,
sh.IEC,sh.GST,sh.Phone,sh.Phone2,sh.ReportingEmails,sh.Username,sh.Password,sh.PhytoId,sh.PhytoPass,sh.shipPincode from shipper sh
inner join city ci on ci.CityId=sh.CityId
inner join state s on s.StateId=sh.StateId
inner join country c on c.CountryId=sh.CountryId;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetShipperwiseDetail
DROP PROCEDURE IF EXISTS `SP_GetShipperwiseDetail`;
DELIMITER //
CREATE PROCEDURE `SP_GetShipperwiseDetail`()
begin
select c.ShipperId,c.BrandId,s.shipperName,b.BrandName, date_format(c.CreateDate,'%d-%b-%Y') as CreateDate,c.Supplier,c.SupplierInvoiceNo,c.BagsCount,c.VehicleNo,
ifnull(CU.Rate,0)Rate,ifnull(CU.GrossWT,0)GrossWT,ifnull(CU.TAREWT,0)TAREWT,
ifnull(CU.RECDWT,0)RECDWT,c.BagSize,ifnull(CU.NETTWT,0)NETTWT,
(c.BagsCount * c.BagSize)/1000  as MTS,
ifnull(CU.Remark,'')Remark,ifnull(date_format(CU.CreateDate,'%d-%b-%Y'),'') as CargoUnloadingDate,v.VarietyName as TypeName
from cargoarrival c
inner join brand b on c.BrandId = b.BrandId
inner join shipper s on c.ShipperId = s.ShipperId
inner join orders o on c.ShipperId = o.shipperName
inner join orderbrands ob on ob.BrandId = b.BrandId and ob.orderid=o.orderid
left join cargounloading CU on c.CargoArrivalId = CU.VehicleNo
inner join varieties v on v.VarietyId = b.VarietyId 
where o.InvoiceStatus = 1  order by c.CreateDate desc;


-- inner join cargounloading CU on c.CargoArrivalId = CU.vehicleNo
-- inner join shipper s on c.ShipperId = s.ShipperId
-- inner join brand b on c.BrandId = b.BrandId
 -- GROUP BY  c.BrandId,c.ShipperId,b.BrandName,s.ShipperName
 -- inner join varieties v on v.VarietyId = b.VarietyId -- added by akhilesh pal  
-- order by c.CreateDate desc;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetShipperWise_Excel
DROP PROCEDURE IF EXISTS `SP_GetShipperWise_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_GetShipperWise_Excel`($filter varchar(50),$type varchar(20),$FromDate varchar(20),$ToDate varchar(20),$shipperId int,$BrandId int)
begin
select  date_format(c.CreateDate,'%d-%b-%Y') as ArrivalDate,date_format(CU.CreateDate,'%d-%b-%Y') as CargoUnloadingDate,s.shipperName,b.BrandName,v.VarietyName as TypeName,c.Supplier as SupplierName,c.SupplierInvoiceNo as Invoice,
c.BagsCount as `No.Of Bags`,(select (c.BagsCount * c.BagSize)/1000)  as MTS,CU.Rate as Rate,
c.VehicleNo as `Lorry No.`,CU.GrossWT as `Gross WT.`,CU.TAREWT as `TARE WT.`,
CU.RECDWT as `RECD WT.`,c.BagSize as `BAG WT.`,CU.NETTWT as `NETT WT.`
,CU.Remark

from cargoarrival c
inner join cargounloading CU on c.CargoArrivalId = CU.vehicleNo
inner join shipper s on c.ShipperId = s.ShipperId
inner join brand b on c.BrandId = b.BrandId
inner join varieties v on v.VarietyId = b.VarietyId -- added by akhilesh pal  
where
case when($FromDate is not null)then
c.CreateDate>= str_to_date($FromDate,'%d-%b-%Y')
else true
end
and
case when( $ToDate is not null)then
c.CreateDate<= str_to_date($ToDate,'%d-%b-%Y')
else true
end
and
case when( $shipperId is not null)then
c.ShipperId = $shipperId
else true
end
and
case when( $BrandId is not null)then
c.BrandId = $BrandId
else true
end
and
case when( $filter is not null)then
(c.Supplier like concat('%',$filter,'%') or c.SupplierInvoiceNo like concat('%',$filter,'%') or c.BagsCount like concat('%',$filter,'%')
or CU.Rate like concat('%',$filter,'%') or  c.VehicleNo like concat('%',$filter,'%')or s.shipperName like concat('%',$filter,'%')or  b.BrandName like concat('%',$filter,'%'))
else true
end;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetShippingList
DROP PROCEDURE IF EXISTS `SP_GetShippingList`;
DELIMITER //
CREATE PROCEDURE `SP_GetShippingList`($ShippingLineId int)
begin
if($ShippingLineId!=0)then
select ShippingLineId,ShippingLineName,Description,Active from shippingline where ShippingLineId=$ShippingLineId ;
else
select ShippingLineId,ShippingLineName,Description,case when Active=1 then 'Active' else 'Inactive' end as Active from shippingline;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetTruckDetail_Excel
DROP PROCEDURE IF EXISTS `SP_GetTruckDetail_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_GetTruckDetail_Excel`($filter varchar(50),$type varchar(20),$BrandId int,$shipperid int)
begin
 if($type = 'Truck_Details')then
select date_format(CU.CreateDate,'%d-%b-%Y') as CargoUnloadingDate,date_format(c.createDate,'%d-%b-%Y') as Date,s.ShipperName,B.BrandName,
v.VarietyName as TypeName,c.Supplier,
UL.Unloadinglocation,c.SupplierInvoiceNo,O.OriginName,c.BagSize,
c.BagsCount,
(c.BagsCount * c.BagSize)/1000  as MTS,
CU.Rate,
CU.GrossWT,
CU.TAREWT,
CU.RECDWT,
CU.NETTWT,
c.DriverPhoneNo,
c.VehicleNo

from cargoarrival c
inner join cargounloading CU on c.CargoArrivalId = CU.vehicleNo
inner join shipper s on c.shipperId = s.ShipperId
inner join brand B on c.BrandId = B.BrandId
inner join varieties v on v.VarietyId = B.VarietyId -- added by akhilesh pal  
inner join unloadinglocations UL on c.UnloadingLocationId = UL.UnloadingLocationId
inner join origin O on c.OriginId = O.OriginId
where
 case when($BrandId is not null)then
 c.BrandId = $BrandId
 else true
 end
 and
 case when( $shipperid is not null)then
 c.ShipperId = $shipperid
 else true
 end
 and
case when( $filter is not null)then
(s.ShipperName like concat('%',$filter,'%') or B.BrandName like concat('%',$filter,'%') or c.Supplier like concat('%',$filter,'%')
or UL.Unloadinglocation like concat('%',$filter,'%') or  c.SupplierInvoiceNo like concat('%',$filter,'%') or O.OriginName like concat('%',$filter,'%')
or c.BagSize like concat('%',$filter,'%') or c.BagsCount like concat('%',$filter,'%') or c.VehicleNo like concat('%',$filter,'%'))
else true
end;

end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetUnloadingLocationList
DROP PROCEDURE IF EXISTS `SP_GetUnloadingLocationList`;
DELIMITER //
CREATE PROCEDURE `SP_GetUnloadingLocationList`($CargoUnloadingId int)
begin
if($CargoUnloadingId!=0)then
select distinct unloadinglocationid,unloadingLocation from unloadinglocations ;
else
select distinct c.unloadinglocationid,unloadingLocation from cargoarrival c
inner join unloadinglocations un on c.UnloadingLocationId = un.UnloadingLocationId
where c.cargoarrivalid not in (select vehicleno from cargounloading) order by c.vehicleno;

end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetUnLocationList
DROP PROCEDURE IF EXISTS `SP_GetUnLocationList`;
DELIMITER //
CREATE PROCEDURE `SP_GetUnLocationList`($UNL_Id int)
begin
if($UNL_Id!=0)then
select UnloadingLocationId,UnloadingLocation,Description,Active from unloadinglocations where UnloadingLocationId=$UNL_Id ;
else
select UnloadingLocationId,UnloadingLocation,Description,case when Active=1 then 'Active' else 'Inactive' end as Active from unloadinglocations;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetUserList
DROP PROCEDURE IF EXISTS `SP_GetUserList`;
DELIMITER //
CREATE PROCEDURE `SP_GetUserList`($userid int)
begin
if($userid!=0)then
select * from users where userid=$userid;
else
select Userid,Name,MobileNumber,EmailId,case when Active=1 then 'Active' else 'Inactive' end as Active  from users;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetvarietiesType
DROP PROCEDURE IF EXISTS `SP_GetvarietiesType`;
DELIMITER //
CREATE PROCEDURE `SP_GetvarietiesType`()
begin
select varietyId,varietyName from varieties where Active=1 order by varietyName;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetVarityList
DROP PROCEDURE IF EXISTS `SP_GetVarityList`;
DELIMITER //
CREATE PROCEDURE `SP_GetVarityList`($varietyid int)
begin
if($varietyid!=0)then
select varietyId,varietyName,Description,Active from varieties where varietyId=$varietyid ;
else
select varietyId,varietyName,Description,case when Active=1 then 'Active' else 'Inactive' end as Active from varieties;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetVarityList_Excel
DROP PROCEDURE IF EXISTS `SP_GetVarityList_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_GetVarityList_Excel`($filter varchar(50),$type varchar(20))
begin
if($type='variety')then
select varietyName as Variety,Description,case when Active=1 then 'Active' else 'Inactive' end as Status from varieties
where VarietyName like concat('%',$filter,'%') or Description like concat('%',$filter,'%');
elseif($type='brand')then
select vt.varietyName as Variety,b.BrandName as Brand,b.Description,case when b.Active=1 then 'Active' else 'Inactive' end as Status from brand b
inner join varieties vt on vt.varietyid=b.varietyid where
vt.varietyName like concat('%',$filter,'%') or b.BrandName like concat('%',$filter,'%') 
or b.Description like concat('%',$filter,'%');
elseif($type='shipline')then
select ShippingLineName as `Shipping Line`,Description,case when Active=1 then 'Active' else 'Inactive' end as Status from shippingline
where ShippingLineName like concat('%',$filter,'%') or Description like concat('%',$filter,'%')  ;
elseif($type='UNL')then
select UnloadingLocation,Description,case when Active=1 then 'Active' else 'Inactive' end as Status from unloadinglocations
where UnloadingLocation like concat('%',$filter,'%') or Description like concat('%',$filter,'%') ;
elseif($type='vendor')then
select vt.VendorName as vendorType,v.vendorName as `Vendor Name`,v.vendorAddress as Address,v.phone as Phone,v.email as Email,
case when v.active=1 then 'Active' else 'Inactive' end as Status from vendor v
inner join vendortype vt on vt.VendorTypeID=v.vendorTypeid where vt.VendorName like concat('%',$filter,'%') or
v.vendorName like concat('%',$filter,'%') or v.vendorAddress like concat('%',$filter,'%') 
or v.phone like concat('%',$filter,'%') or v.email like concat('%',$filter,'%');
elseif($type='shipper')then
select sh.ShipperCode,sh.ShipperName,sh.Address,ci.Name as City,s.Name as State,c.Name as Country,
sh.IEC,sh.GST,sh.Phone,sh.Phone2,sh.ReportingEmails,sh.Username,sh.Password from shipper sh
inner join city ci on ci.CityId=sh.CityId
inner join state s on s.StateId=sh.StateId
inner join country c on c.CountryId=sh.CountryId
where sh.ShipperCode like concat('%',$filter,'%') or sh.ShipperName like concat('%',$filter,'%') or sh.Address like concat('%',$filter,'%') or ci.Name like concat('%',$filter,'%') or
s.Name like concat('%',$filter,'%') or c.Name like concat('%',$filter,'%') or sh.IEC like concat('%',$filter,'%') or sh.GST like concat('%',$filter,'%') or
sh.Phone like concat('%',$filter,'%') or sh.Phone2 like concat('%',$filter,'%') or sh.ReportingEmails like concat('%',$filter,'%') or sh.Username like concat('%',$filter,'%');
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetVehicleList
DROP PROCEDURE IF EXISTS `SP_GetVehicleList`;
DELIMITER //
CREATE PROCEDURE `SP_GetVehicleList`($shipperId int,$BrandId int,$UnloadingId int,$CargoArrivalId int)
begin
if($shipperId!=0 && $BrandId!=0 && $UnloadingId!= 0)then
select distinct c.CargoArrivalId, c.VehicleNo from cargoarrival c
inner join shipper s on c.ShipperId = s.ShipperId
inner join brand b on c.BrandId = b.brandid
inner join unloadinglocations u on c.UnloadingLocationId = u.UnloadingLocationId
where c.cargoarrivalid not in (select vehicleno from cargounloading) and s.shipperid = $shipperId and b.BrandId=$BrandId and u.UnloadingLocationId =$UnloadingId
order by c.vehicleno;
-- select distinct c.CargoArrivalId, c.VehicleNo from cargoarrival c;
else
select distinct c.CargoArrivalId, c.VehicleNo from cargoarrival c;

-- select distinct c.CargoArrivalId, c.VehicleNo from cargoarrival c
-- where c.cargoarrivalid not in (select vehicleno from cargounloading) order by c.vehicleno;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetVendorsList
DROP PROCEDURE IF EXISTS `SP_GetVendorsList`;
DELIMITER //
CREATE PROCEDURE `SP_GetVendorsList`($vendorid int)
begin
if($vendorid!=0)then
select vendorid,VendorTypeID,vendorName,vendorAddress,phonecode,phone,email,Active from vendor
where vendorid=$vendorid;
else
select vt.VendorName as vendorType,v.vendorid,v.vendorName,v.vendorAddress,v.phonecode,v.phone,v.email,
case when v.Active=1 then 'Active' else 'Inactive' end as Active from vendor v
inner join vendortype vt on vt.VendorTypeID=v.vendorTypeid;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_GetVendorType
DROP PROCEDURE IF EXISTS `SP_GetVendorType`;
DELIMITER //
CREATE PROCEDURE `SP_GetVendorType`()
begin
select VendorTypeID,VendorName from vendortype where Active=1 order by VendorName ;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.Sp_InserUpdateUser
DROP PROCEDURE IF EXISTS `Sp_InserUpdateUser`;
DELIMITER //
CREATE PROCEDURE `Sp_InserUpdateUser`(
$UName varchar(50),
$UEmailId varchar(50),
$UmobileNo varchar(10),
$Upassword varchar(50),
$chkUActive int,
$office_Cargo_arrival int,
$office_Cargo_Unloading int,
$office_Manage_Master int,
$office_Manage_User int,
$remote_arrivalport int,
$remote_unloadingport int,
$remote_contstuffing int,
$mode varchar(10),
$ddlPhonecode int,
$UserId int,
$sessionUserId int,
$Usertype varchar(20)
)
begin
if($mode='I')then

if not exists(select EmailId from users where EmailId=$UEmailId)then
if not exists(select MobileNumber from users where MobileNumber=$UmobileNo)then
INSERT INTO users(
   Name,EmailId,PhoneCode,MobileNumber,Password,Active,Arrival ,Allocation,ManageMasters,
   ManageUsers,CargoArrivalPort,CargoUnloadingPort,ContainerStuffingPort,
   Createdby,CreateDate,ModifiedBy,ModifiedDate,Usertype) VALUES (
   $UName,$UEmailId,$ddlPhonecode,$UmobileNo,$Upassword,$chkUActive,$office_Cargo_arrival,$office_Cargo_Unloading,$office_Manage_Master,
   $office_Manage_User,$remote_arrivalport,$remote_unloadingport,$remote_contstuffing,
   $sessionUserId,curdate(),$sessionUserId,curdate(),$Usertype);
   select '1';
   else
   select 'duplicate_mobile';
   end if;
   else
   select 'duplicate_email';
   end if;

else
if exists(select UserId from users  where UserId=$UserId)then
if not exists(select EmailId from users where EmailId=$UEmailId and UserId!=$UserId)then
if not exists(select MobileNumber from users where MobileNumber=$UmobileNo and UserId!=$UserId)then
update users set Name=$UName,EmailId=$UEmailId,PhoneCode=$ddlPhonecode,MobileNumber=$UmobileNo,
Password=$Upassword,Active=$chkUActive,Arrival=$office_Cargo_arrival ,Allocation=$office_Cargo_Unloading,ManageMasters=$office_Manage_Master,
   ManageUsers=$office_Manage_User,CargoArrivalPort=$remote_arrivalport,CargoUnloadingPort=$remote_unloadingport,
   ContainerStuffingPort=$remote_contstuffing,ModifiedBy=$sessionUserId,ModifiedDate=curdate() where UserId=$UserId;
select '2' ;
else
select 'duplicate_mobile';
end if;
else
select 'duplicate_email';
end if;
else
select '0';
end if;
end if;


end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_LoginCargo
DROP PROCEDURE IF EXISTS `SP_LoginCargo`;
DELIMITER //
CREATE PROCEDURE `SP_LoginCargo`($username varchar(50),$upass varchar(10))
begin
SET @count = (SELECT COUNT(userid) FROM users WHERE Active=1 and EmailId =$username AND Password =$upass);
SET @count2 = (SELECT COUNT(shipperid) FROM shipper WHERE Active=1 and username =$username AND Password =$upass);
 IF(@count = 1) THEN
 select 'success',users.* from users where EmailId =$username AND Password =$upass;
 elseif(@count2 = 1) THEN
  select 'success',shipperid as UserId,Username,shippername as Name,'Customer' as Usertype, Reportingemails, IsFirstlogin from shipper where username =$username AND Password =$upass;
  
 else
   SELECT 'failure';
 end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_PROC_Changepass
DROP PROCEDURE IF EXISTS `SP_PROC_Changepass`;
DELIMITER //
CREATE PROCEDURE `SP_PROC_Changepass`($newpass nvarchar(20),$email nvarchar(50))
BEGIN
IF exists (select EmailId from users where EmailId=$email)
then
 update users set password=$newpass where  EmailId=$email;
 select '1';
 select * from users where EmailId=$email;
 elseif EXISTS (select Username from shipper where Username=$email and active=1) THEN
 update shipper set password=$newpass where  Username=$email;
  update shipper set IsFirstlogin=0 where  Username=$email;
 select '1';
   select shipperid as UserId,shippername as Name,'Customer' as Usertype, $email as EmailId from shipper where Username=$email and active=1;
 else
 select '0';
    END IF;
    end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_PROC_Chkemail
DROP PROCEDURE IF EXISTS `SP_PROC_Chkemail`;
DELIMITER //
CREATE PROCEDURE `SP_PROC_Chkemail`($email nvarchar(50))
BEGIN
    IF EXISTS (select EmailId from users where EmailId=$email and active=1) THEN
        SELECT '1';
        select * from users where EmailId=$email and active=1;
        elseif EXISTS (select reportingemails from shipper where reportingemails like concat('%',$email,'%') and active=1) THEN
        SELECT '1';
        select shipperid as UserId,shippername as Name,'Customer' as Usertype, $email as EmailId from shipper where reportingemails like concat('%',$email,'%') and active=1;
        else
        select '0';
    END IF;
END//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveAllocation
DROP PROCEDURE IF EXISTS `SP_SaveAllocation`;
DELIMITER //
CREATE PROCEDURE `SP_SaveAllocation`($orderid int,$AllocateQty decimal(6,2),$BalanceQty decimal(6,2),
$shipperid int,$brandid int,$AvailbleQty decimal(6,2),$User_Id int,
$mode varchar(10) )
begin
set @BLNO=(select case when BLNO='' then '0' else BLNO end as BLNO from orders where orderId=$orderid);
set @POD=(select POD from orders where orderId=$orderid);
set @ReqQty  =(select sum(OrderQty)as OrderQty from orderbrands where  orderId=$orderid and BrandID=$brandid);
if($mode='I')then
INSERT INTO cargoallocation(shipperid,brandid,AvailbleQty,orderid,BLNO,POD,ReqQty,AllocateQty,BalanceQty,
CreatedBy,CreatedDate,ModifiedBy,ModifiedDate)
VALUES ($shipperid,$brandid,$AvailbleQty,$orderid,@BLNO,@POD,@ReqQty,$AllocateQty,$BalanceQty,
$User_Id,curdate(),$User_Id,curdate());
select '1' as res;

select sum(allocateqty) as allocateqty,sum(balanceqty)as balanceqty,(sum(availbleqty)-sum(allocateqty))as availbleqty
from cargoallocation where shipperid=$shipperid and brandid=$brandid;

else
 -- if exists(select allocationid from cargoallocation where orderid=$orderid and shipperid=$shipperid and brandid=$brandid)then
-- set @AvilQty=(select distinct AvailbleQty from cargoallocation where  shipperid=$shipperid and brandid=$brandid);
if exists(select orderid from cargoallocation where orderid=$orderid and shipperid=$shipperid and brandid=$brandid)then
update  cargoallocation set shipperid=$shipperid,brandid=$brandid,
orderid=$orderid,BLNO=@BLNO,POD=@POD,ReqQty=@ReqQty,AllocateQty=$AllocateQty,BalanceQty=$BalanceQty,
ModifiedBy=$User_Id,ModifiedDate=curdate() where orderid=$orderid;
select '2' as res;

select sum(allocateqty) as allocateqty,sum(balanceqty)as balanceqty,(sum(availbleqty)-sum(allocateqty))as availbleqty
from cargoallocation where shipperid=$shipperid and brandid=$brandid;

else 
INSERT INTO cargoallocation(shipperid,brandid,AvailbleQty,orderid,BLNO,POD,ReqQty,AllocateQty,BalanceQty,
CreatedBy,CreatedDate,ModifiedBy,ModifiedDate)
VALUES ($shipperid,$brandid, $AvailbleQty,$orderid,@BLNO,@POD,@ReqQty,$AllocateQty,$BalanceQty,
$User_Id,curdate(),$User_Id,curdate());
select '1' as res;

select sum(allocateqty) as allocateqty,sum(balanceqty)as balanceqty,cast((sum(availbleqty)-sum(allocateqty))as decimal(6,2))as availbleqty
from cargoallocation where shipperid=$shipperid and brandid=$brandid;

end if;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveBrandInfo
DROP PROCEDURE IF EXISTS `SP_SaveBrandInfo`;
DELIMITER //
CREATE PROCEDURE `SP_SaveBrandInfo`($varityType int,$BrandName varchar(50),$BrandDecp varchar(100),
$chkactive int,$brandId int,$mode varchar(10),$User_Id int)
begin
if($mode='I')then
if not exists(select BrandName from brand where BrandName=$BrandName and VarietyId=$varityType)then
INSERT INTO brand(VarietyId,BrandName,Description,Active,Createdby,CreateDate,ModifiedBy,ModifiedDate) 
VALUES ($varityType,$BrandName,$BrandDecp,$chkactive,$User_Id,curdate(),$User_Id,curdate());
select '1';
else
select '0';
end if;
else
if exists(select BrandId from brand where BrandId=$brandId)then
update brand set VarietyId=$varityType,BrandName=$BrandName,Description=$BrandDecp,Active=$chkactive,
modifiedby=$User_Id,modifieddate=curdate()
where BrandId=$brandId;
select '2';
else
select '0';
end if;

end if;



end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SavebrandwiseContainer
DROP PROCEDURE IF EXISTS `SP_SavebrandwiseContainer`;
DELIMITER //
CREATE PROCEDURE `SP_SavebrandwiseContainer`($contName varchar(50),$bagscount int,
$varietyid int,$brandid int,
$User_id int,$mode varchar(10),$orderid int,$orderbrandcontainerId int, $checked int)
begin
set @OrderContainerID=(select orderContainerId from ordercontainer where ContainerNumber=$contName and  orderid=$orderid);
if($checked = 0) THEN
 DELETE FROM orderbrandcontainer
 WHERE OrderContainerID=@OrderContainerID AND OrderId=$orderid AND BrandID = $brandid AND Varietyid=$varietyid;
 
update ordercontainer set BrandID=null,varietyid=null where OrderContainerID=@OrderContainerID;

select '1';
elseif ($mode='I')then
INSERT INTO orderbrandcontainer(OrderContainerID,OrderId,BrandID,Varietyid,bagscount,
Createdby,CreateDate,ModifiedBy,ModifiedDate) VALUES (@OrderContainerID,$orderid,$brandid,$varietyid,$bagscount,
$User_id,curdate(),$User_id,curdate());

update ordercontainer set BrandID=$brandid,varietyid=$varietyid where OrderContainerID=@OrderContainerID;

select '1';
else
if exists(select OrderContainerID from  orderbrandcontainer where 
OrderContainerID=@OrderContainerID and BrandID=$brandid and Varietyid=$varietyid  )then
update orderbrandcontainer set bagscount=$bagscount where OrderContainerID=@OrderContainerID;
select '2';
else
INSERT INTO orderbrandcontainer(OrderContainerID,OrderId,BrandID,Varietyid,bagscount,
Createdby,CreateDate,ModifiedBy,ModifiedDate) VALUES (@OrderContainerID,$orderid,$brandid,$varietyid,$bagscount,
$User_id,curdate(),$User_id,curdate());

update ordercontainer set BrandID=$brandid,varietyid=$varietyid where OrderContainerID=@OrderContainerID;
select '1';
end if;
end if;

end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveOrder
DROP PROCEDURE IF EXISTS `SP_SaveOrder`;
DELIMITER //
CREATE PROCEDURE `SP_SaveOrder`(
$orderId int,
$shipInvoiceNo varchar(50),
$shipInvoiceDate varchar(50),
$ddlshipper int,
$ddlfumicompany int,
$FumigType varchar(30),
$ddlgelvendor int,
$gelpacket int,
$ddlsurveyor int,
$shipBillNo varchar(50),
$shipBillDate varchar(50),
$BLNO varchar(30),
$POD varchar(30),
$orderRemark varchar(100),
$InvoiceStatus int,
$User_id int,
$mode varchar(10),
$taxinvNo varchar(20),
$taxInvDate varchar(50),
$BLsuppNo varchar(20),
$BOSDate varchar(50),
$PVDate varchar(50)
)
begin
if($mode='I')then
INSERT INTO orders(ShipperInvoiceNo,ShipperInvoice,shipperName,FumigationCompany,Fumigationtype,
Gelsupplier,GelPackets,Surveyor,ShippingBillNo,ShippingBill,BLNo,POD,Remarks,InvoiceStatus,taxInvNo,taxInvDate,
BillSuppNo,BillSuppDate,PlanVesselDate,Createdby,CreateDate,ModifiedBy,ModifiedDate)
VALUES ($shipInvoiceNo,STR_TO_DATE($shipInvoiceDate, '%e-%b-%Y'),$ddlshipper,$ddlfumicompany,$FumigType,
$ddlgelvendor,$gelpacket,$ddlsurveyor,$shipBillNo,STR_TO_DATE($shipBillDate, '%e-%b-%Y'),$BLNO,$POD,$orderRemark,$InvoiceStatus,$taxinvNo,STR_TO_DATE($taxInvDate, '%e-%b-%Y'),
$BLsuppNo,STR_TO_DATE($BOSDate, '%e-%b-%Y'),STR_TO_DATE($PVDate, '%e-%b-%Y'),$User_id,curdate(),$User_id,curdate());
SELECT LAST_INSERT_ID();
else
if exists(select orderId from orders  where orderId=$orderId)then
update orders set ShipperInvoiceNo=$shipInvoiceNo,ShipperInvoice=STR_TO_DATE($shipInvoiceDate, '%e-%b-%Y'),
shipperName=$ddlshipper,FumigationCompany=$ddlfumicompany,Fumigationtype=$FumigType,
Gelsupplier=$ddlgelvendor,GelPackets=$gelpacket,Surveyor=$ddlsurveyor,ShippingBillNo=$shipBillNo,
ShippingBill=STR_TO_DATE($shipBillDate, '%e-%b-%Y'),BLNo=$BLNO,POD=$POD,Remarks=$orderRemark,InvoiceStatus=$InvoiceStatus,
taxInvNo=$taxinvNo,taxInvDate=STR_TO_DATE($taxInvDate, '%e-%b-%Y'),BillSuppNo=$BLsuppNo,BillSuppDate=STR_TO_DATE($BOSDate, '%e-%b-%Y'),
PlanVesselDate=STR_TO_DATE($PVDate, '%e-%b-%Y'),ModifiedBy=$User_id,ModifiedDate=curdate() where orderId=$orderId;
select '2';
else
select '-1';
end if;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveOrderBrandDetails
DROP PROCEDURE IF EXISTS `SP_SaveOrderBrandDetails`;
DELIMITER //
CREATE PROCEDURE `SP_SaveOrderBrandDetails`(
$ddlvariety int,
$ddlbrand int,
$perbag decimal(6,2),
$orderqty decimal(6,2),
$containerCountT int,
$orderid int,$User_id int,$mode varchar(10),$Totalbags int,$OrderBrandsId int
)
begin
if($mode='I')then
INSERT INTO orderbrands(
orderId,BrandID,Varietyid,OrderQty,PerBagQty,ContainerCount,AllocatedQty,Createdby,CreateDate,ModifiedBy,ModifiedDate)
VALUES ($orderid,$ddlbrand,$ddlvariety,$orderqty,$perbag,$containerCountT,$Totalbags,$User_id,curdate(),$User_id,curdate());

select '1';

select ob.OrderBrandsId, b.BrandName,v.VarietyName,ob.PerBagQty,ob.OrderQty,ob.AllocatedQty,ob.ContainerCount from orderbrands ob
inner join brand b on b.BrandId=ob.BrandID
inner join varieties v ON v.VarietyId = ob.VarietyId
where orderId=$orderid;

else
update orderbrands set BrandID=$ddlbrand,Varietyid=$ddlvariety,OrderQty=$orderqty,PerBagQty=$perbag,
ContainerCount=$containerCountT,AllocatedQty=$Totalbags,ModifiedBy=$User_id,ModifiedDate=curdate()
where OrderBrandsId=$OrderBrandsId;

-- added by akhilesh pal 14-7-2021
set @OrderId =  (select  OrderId from orderbrands where orderbrandsid = $OrderBrandsId);
-- set @ReqQty1 = ( select ReqQty  from cargoallocation where orderid= $OrderId );
set @AllocateQty1 = ( select AllocateQty  from cargoallocation where orderid= $OrderId );
update cargoallocation

    set ReqQty  = $orderqty,
        BalanceQty = $orderqty - @AllocateQty1 

where orderid= @OrderId;
-- where 
-- select * from cargoallocation
 -- where orderid= 359
  

-- end

select '2';

select ob.OrderBrandsId, b.BrandName,v.VarietyName,ob.PerBagQty,ob.OrderQty,ob.AllocatedQty,ob.ContainerCount,
(select sum(ContainerCount) from orderbrands where orderId=$orderid)as TotalContainerCount from orderbrands ob
inner join brand b on b.BrandId=ob.BrandID
inner join varieties v ON v.VarietyId = ob.VarietyId
where OrderBrandsId=$OrderBrandsId;

end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveOrderContainer
DROP PROCEDURE IF EXISTS `SP_SaveOrderContainer`;
DELIMITER //
CREATE PROCEDURE `SP_SaveOrderContainer`($ContainerName varchar(100),$ContainerDetailsDate varchar(50),$LinerSeal varchar(100),
$CustomSeal varchar(100),$User_id int,$mode varchar(10),$orderid int, $ordercontainerId INT)
begin
if($mode='I')then
INSERT INTO ordercontainer(orderId,BrandID,Varietyid,ContainerNumber,Date,LinerSeal,CustomSeal,Createdby,
CreateDate,ModifiedBy,ModifiedDate)
VALUES ($orderid,null,null,$ContainerName,STR_TO_DATE($ContainerDetailsDate, '%e-%b-%Y'),$LinerSeal,$CustomSeal,$User_id,
curdate(),$User_id,curdate());
select '1';
else
if exists(select ContainerNumber from ordercontainer where orderId=$orderid and ordercontainerId = $ordercontainerId)then
update ordercontainer set orderId=$orderid,BrandID=null,Varietyid=null,ContainerNumber=$ContainerName,Date = STR_TO_DATE($ContainerDetailsDate, '%e-%b-%Y'),
LinerSeal=$LinerSeal,CustomSeal=$CustomSeal,ModifiedBy=$User_id,ModifiedDate=curdate()
where orderid=$orderid and ordercontainerId = $ordercontainerId;
select '2';
else
INSERT INTO ordercontainer(orderId,BrandID,Varietyid,ContainerNumber,Date,LinerSeal,CustomSeal,Createdby,
CreateDate,ModifiedBy,ModifiedDate)
VALUES ($orderid,null,null,$ContainerName,STR_TO_DATE($ContainerDetailsDate, '%e-%b-%Y'),$LinerSeal,$CustomSeal,$User_id,
curdate(),$User_id,curdate());
select '1';
end if;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveRemoteCargoArraivl
DROP PROCEDURE IF EXISTS `SP_SaveRemoteCargoArraivl`;
DELIMITER //
CREATE PROCEDURE `SP_SaveRemoteCargoArraivl`(
$CargoArrivalId int(11),$SupplierInvoiceNo int(20),
$VehicleNo varchar(20),$Supplier varchar(40),
$ShipperId int(11),$BrandId int(11),
$UnloadingLocationId int(11),$DriverPhoneNo varchar(20),
$BagsCount int(11),$BagSize varchar(10),
-- $VehiclePhoto LONGBLOB ,
$ImgSrc LONGTEXT,
$mode varchar(10),$User_id int,$OriginId int,$Collections varchar(20),$IsCam int)
begin
if($mode='I')then
insert into cargoarrival(SupplierInvoiceNo,VehicleNo,Supplier,ShipperId,BrandId,UnloadingLocationId,
DriverPhoneNo,BagsCount,BagSize,Createdby,CreateDate,ModifiedBy,ModifiedDate,OriginId,Collections,
-- VehiclePhoto,
ImgSrc,Iscam)
values($SupplierInvoiceNo,$VehicleNo,$Supplier,$ShipperId,$BrandId,$UnloadingLocationId,$DriverPhoneNo,
$BagsCount,$BagSize,$User_id,curdate(),$User_id,curdate(),$OriginId,$Collections,
-- $VehiclePhoto,
$ImgSrc,$IsCam);
select '1';
-- SELECT LAST_INSERT_ID();

else
if exists(select CargoArrivalId from cargoarrival where CargoArrivalId=$CargoArrivalId)then
update cargoarrival set SupplierInvoiceNo=$SupplierInvoiceNo,VehicleNo=$VehicleNo,Supplier=$Supplier,ShipperId=$ShipperId
,BrandId=$BrandId,UnloadingLocationId=$UnloadingLocationId,OriginId = $OriginId,Collections = $Collections,
DriverPhoneNo=$DriverPhoneNo,BagsCount=$BagsCount,BagSize=$BagSize,
modifiedby=$User_id,modifieddate=curdate(),Iscam=$IsCam,
 ImgSrc = (CASE WHEN $ImgSrc!='' THEN $ImgSrc ELSE ImgSrc END)
where CargoArrivalId=$CargoArrivalId;

-- if($ImgSrc!='')then
-- update cargoarrival set 

-- ImgSrc=$ImgSrc where CargoArrivalId=$CargoArrivalId;
-- end if;

select '2';
else
select '0';
end if;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveRemoteCargoUnloading
DROP PROCEDURE IF EXISTS `SP_SaveRemoteCargoUnloading`;
DELIMITER //
CREATE PROCEDURE `SP_SaveRemoteCargoUnloading`(
$CargoUnloadingId int(11),$VehicleNo int(11),$GROSSWT decimal(11,2),
$TAREWT decimal(11,2),$BAGWT int(11),
$mode varchar(10),$User_id int,$RECDWT decimal(11,2),$NETTWT decimal(11,2),
-- $VEHICLEPHOTOPic LONGBLOB,$SUPPLIERINVOICEPic LONGBLOB,$WEIGHMENTSLIPPic LONGBLOB
$Vech_ImgSrc LONGTEXT, $Supplier_ImgSrc LONGTEXT, $WeighmentSlip_ImgSrc LONGTEXT
,$No_ofBagsRecevied int(11),$Rate int(11),$Remark varchar(100),$unloadinglocationId int(11),$ShipperId int,$BrandId int)
begin
if($mode='I')then
insert into cargounloading(VehicleNo,GROSSWT,TAREWT,
BAGWT,Createdby,CreateDate,ModifiedBy,ModifiedDate,RECDWT,NETTWT,
-- VEHICLEPHOTOPic,SUPPLIERINVOICEPic,WEIGHMENTSLIPPic,
Vech_ImgSrc,Supplier_ImgSrc,WeighmentSlip_ImgSrc,
No_ofBagsRecevied,Rate,Remark,unloadinglocationId,ShipperId,BrandId)
values($VehicleNo,$GROSSWT,$TAREWT,$BAGWT,
$User_id,curdate(),$User_id,curdate(),$RECDWT,$NETTWT,
-- $VEHICLEPHOTOPic,$SUPPLIERINVOICEPic,$WEIGHMENTSLIPPic,
$Vech_ImgSrc,$Supplier_ImgSrc,$WeighmentSlip_ImgSrc,$No_ofBagsRecevied,$Rate,$Remark,$unloadinglocationId,$ShipperId,$BrandId);
select '1';
-- SELECT LAST_INSERT_ID();

else
if exists(select CargoUnloadingId from cargounloading where CargoUnloadingId=$CargoUnloadingId)then
update cargounloading set VehicleNo=$VehicleNo,GROSSWT=$GROSSWT
,TAREWT=$TAREWT,BAGWT = $BAGWT,No_ofBagsRecevied = $No_ofBagsRecevied,Rate=$Rate,Remark=$Remark,
ModifiedBy=$User_id,ModifiedDate=curdate(),RECDWT = $RECDWT,NETTWT = $NETTWT,unloadinglocationId = $unloadinglocationId,
ShipperId = $ShipperId, BrandId = $BrandId
 , Vech_ImgSrc = (CASE WHEN $Vech_ImgSrc!='' THEN $Vech_ImgSrc ELSE Vech_ImgSrc END),
 Supplier_ImgSrc = (CASE WHEN $Supplier_ImgSrc!='' THEN $Supplier_ImgSrc ELSE Supplier_ImgSrc END),
 WeighmentSlip_ImgSrc = (CASE WHEN $WeighmentSlip_ImgSrc!='' THEN $WeighmentSlip_ImgSrc ELSE WeighmentSlip_ImgSrc END)
where CargoUnloadingId=$CargoUnloadingId;

-- if($Vech_ImgSrc!='')then
-- update cargounloading set 
-- VEHICLEPHOTOPic=$VEHICLEPHOTOPic,
-- Vech_ImgSrc=$Vech_ImgSrc where CargoUnloadingId=$CargoUnloadingId;
-- end if;
-- if($Supplier_ImgSrc!='')then
-- update cargounloading set 
-- SUPPLIERINVOICEPic=$SUPPLIERINVOICEPic,
-- Supplier_ImgSrc=$Supplier_ImgSrc where CargoUnloadingId=$CargoUnloadingId;
-- end if;
-- if($WeighmentSlip_ImgSrc!='')then
-- update cargounloading set 
-- WEIGHMENTSLIPPic=$WEIGHMENTSLIPPic,
-- WeighmentSlip_ImgSrc=$WeighmentSlip_ImgSrc where CargoUnloadingId=$CargoUnloadingId;
-- end if;

select '2';
else
select '0';
end if;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveRemoteContainerStuffing
DROP PROCEDURE IF EXISTS `SP_SaveRemoteContainerStuffing`;
DELIMITER //
CREATE PROCEDURE `SP_SaveRemoteContainerStuffing`(
$ContainerStuffingId int(11),$shipperId int(11),
$BrandId int(11),$orderId int(11),
$OrderContainerID int(11),$LinerSeal varchar(20),
$CustomSeal varchar(20),$mode varchar(10),$User_id int,
-- $LINERSEALPHOTO LONGBLOB,$CONTAINERPHOTO LONGBLOB,$Fumigationphoto LongBlob,
$LinerImgSrc LONGTEXT,$CustomImgSrc LONGTEXT,$Remark varchar(100),$FumigationImgSrc longText,
$lblFumType varchar(50),$lblGelPackets int)
begin
if($mode='I')then
insert into containerstuffing(shipperId,BrandId,orderId,OrderContainerID,LinerSeal,CustomSeal,
Createdby,CreateDate,ModifiedBy,ModifiedDate,
-- LINERSEALPHOTO,CONTAINERPHOTO,Fumigationphoto
LinerImgSrc,CustomImgSrc,Remark,FumigationImgSrc,
fumigationtype,GelPackets)
values($shipperId,$BrandId,$orderId,$OrderContainerID,$LinerSeal,$CustomSeal,
$User_id,curdate(),$User_id,curdate(),
-- $LINERSEALPHOTO,$CONTAINERPHOTO,$Fumigationphoto
$LinerImgSrc,$CustomImgSrc,$Remark,$FumigationImgSrc,
$lblFumType,$lblGelPackets);
select '1';
-- SELECT LAST_INSERT_ID();

else
if exists(select ContainerStuffingId from containerstuffing where ContainerStuffingId=$ContainerStuffingId)then
update containerstuffing set shipperId=$shipperId,BrandId=$BrandId,orderId=$orderId,OrderContainerID=$OrderContainerID
,LinerSeal=$LinerSeal,CustomSeal=$CustomSeal,Remark = $Remark,fumigationtype = $lblFumType ,GelPackets=$lblGelPackets,
modifiedby=$User_id,modifieddate=curdate(),
 LinerImgSrc = (CASE WHEN $LinerImgSrc!='' THEN $LinerImgSrc ELSE LinerImgSrc END),
 CustomImgSrc = (CASE WHEN $CustomImgSrc!='' THEN $CustomImgSrc ELSE CustomImgSrc END),
 FumigationImgSrc = (CASE WHEN $FumigationImgSrc!='' THEN $FumigationImgSrc ELSE FumigationImgSrc END)
where ContainerStuffingId=$ContainerStuffingId;

-- if($LinerImgSrc!='')then
-- update containerstuffing set 

-- LinerImgSrc = $LinerImgSrc where ContainerStuffingId = $ContainerStuffingId;
-- end if;

-- if($CustomImgSrc!='')then
-- update containerstuffing set

-- CustomImgSrc = $CustomImgSrc where ContainerStuffingId = $ContainerStuffingId;
-- end if;

-- if($FumigationImgSrc!='')then
-- update containerstuffing set 

-- FumigationImgSrc = $FumigationImgSrc where ContainerStuffingId = $ContainerStuffingId;
-- end if;

select '2';
else
select '0';
end if;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveShipper
DROP PROCEDURE IF EXISTS `SP_SaveShipper`;
DELIMITER //
CREATE PROCEDURE `SP_SaveShipper`($shippercode varchar(20),
$shipperName varchar(50),
$shipAddress varchar(100),
$ddlcountry int,
$ddlstate int,
$ddlcity int,
$shipIEC varchar(50),
$shipGST varchar(50),
$ddlPhonecode int,
$shipPhone varchar(10),
$ddlPhonecodeOp int,
$shipPhoneOp varchar(10),
$shiEmail varchar(500),
$shipUserId varchar(50),
$shipPass varchar(50),
$chkactive int,
$mode varchar(10),$User_Id int,$shipperId int,$shipphyUserId varchar(50),$shipphyPass varchar(50),$shipPincode varchar(10))
begin
if($mode='I')then
if not exists(select Username from shipper where Username=$shipUserId)then
if not exists(select ShipperCode from shipper where ShipperCode=$shippercode)then
INSERT INTO shipper(ShipperCode,ShipperName,Address,CountryId,StateId,CityId,IEC,GST,Phonecode
  ,Phone,Phonecode2,Phone2,ReportingEmails,Username,Password,Active,Createdby,CreateDate,ModifiedBy,ModifiedDate,PhytoId,PhytoPass,shipPincode) 
  VALUES ($shippercode,$shipperName,$shipAddress,$ddlcountry,$ddlstate,$ddlcity,$shipIEC,$shipGST,$ddlPhonecode
  ,$shipPhone,$ddlPhonecodeOp,$shipPhoneOp,$shiEmail,$shipUserId,$shipPass,$chkactive,$User_Id,curdate(),$User_Id,curdate(),$shipphyUserId,$shipphyPass,$shipPincode);
select '1';
else
select 'duplicate_Code';
end if;
else
select 'duplicate_Username';
end if;
else
-- set @UserId=(select userId from users where EmailId=$shipUserId);

if exists(select ShipperId from shipper where ShipperId=$shipperId )then
if not exists(select Username from shipper where Username=$shipUserId and ShipperId!=$shipperId)then
if not exists(select ShipperCode from shipper where ShipperCode=$shippercode and ShipperId!=$shipperId)then

update shipper set ShipperCode=$shippercode,ShipperName=$shipperName,Address=$shipAddress,CountryId=$ddlcountry,StateId=$ddlstate,
CityId=$ddlcity,IEC=$shipIEC,GST=$shipGST,Phonecode=$ddlPhonecode,Phone=$shipPhone,Phonecode2=$ddlPhonecodeOp,Phone2=$shipPhoneOp,ReportingEmails=$shiEmail,
Username=$shipUserId,Password=$shipPass,Active=$chkactive,ModifiedBy=$User_Id,ModifiedDate=curdate(),PhytoId=$shipphyUserId,PhytoPass=$shipphyPass,shipPincode=$shipPincode where ShipperId=$shipperId;
select '2';
else
select 'duplicate_Code';
end if;
else
select 'duplicate_Username';
end if;
else
select '0';
end if;
end if;
end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveShippingline
DROP PROCEDURE IF EXISTS `SP_SaveShippingline`;
DELIMITER //
CREATE PROCEDURE `SP_SaveShippingline`($shippingName varchar(50),$shippingDescp varchar(50),$chkActive int,$User_id int
,$ShippingLineId int,$mode varchar(10))
begin
if($mode='I')then
if not exists(select ShippingLineName from shippingline where ShippingLineName=$shippingName )then
INSERT INTO shippingline(ShippingLineName,Description,Active,Createdby,CreateDate,ModifiedBy,ModifiedDate) 
VALUES ($shippingName,$shippingDescp,$chkActive,$User_id,curdate(),$User_id,curdate());
select '1';
else
select '0';
end if;
else 
if exists(select ShippingLineId from shippingline where  ShippingLineId=$ShippingLineId)then
update shippingline set ShippingLineName=$shippingName,Description=$shippingDescp,Active=$chkActive,ModifiedBy=$User_id,ModifiedDate=curdate()
where ShippingLineId=$ShippingLineId;
select '2';
else
select '0';
end if;
end if;

end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveUNLocations
DROP PROCEDURE IF EXISTS `SP_SaveUNLocations`;
DELIMITER //
CREATE PROCEDURE `SP_SaveUNLocations`($UnlctnName varchar(50),$UnlctnDescp varchar(50),$chkActive int,$User_id int
,$UNL_Id int,$mode varchar(10))
begin
if($mode='I')then
if not exists(select UnloadingLocation from unloadinglocations where UnloadingLocation=$UnlctnName )then
INSERT INTO unloadinglocations(UnloadingLocation,Description,Active,Createdby,CreateDate,ModifiedBy,ModifiedDate) 
VALUES ($UnlctnName,$UnlctnDescp,$chkActive,$User_id,curdate(),$User_id,curdate());
select '1';
else
select '0';
end if;
else 
if exists(select UnloadingLocationId from unloadinglocations where  UnloadingLocationId=$UNL_Id)then
update unloadinglocations set UnloadingLocation=$UnlctnName,Description=$UnlctnDescp,Active=$chkActive,ModifiedBy=$User_id,ModifiedDate=curdate()
where UnloadingLocationId=$UNL_Id;
select '2';
else
select '0';
end if;
end if;

end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveVariety
DROP PROCEDURE IF EXISTS `SP_SaveVariety`;
DELIMITER //
CREATE PROCEDURE `SP_SaveVariety`($varityName varchar(50),$varityDescp varchar(50),$chkActive int,$User_id int
,$varietyId int,$mode varchar(10))
begin
if($mode='I')then
if not exists(select VarietyName from varieties where VarietyName=$varityName )then
INSERT INTO varieties(VarietyName,Description,Active,Createdby,CreateDate,ModifiedBy,ModifiedDate) 
VALUES ($varityName,$varityDescp,$chkActive,$User_id,curdate(),$User_id,curdate());
select '1';
else
select '0';
end if;
else 
if exists(select varietyId from varieties where varietyId=$varietyId)then
update varieties set VarietyName=$varityName,Description=$varityDescp,Active=$chkActive,ModifiedBy=$User_id,ModifiedDate=curdate()
where varietyId=$varietyId;
select '2';
else
select '0';
end if;
end if;

end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_SaveVendorInfo
DROP PROCEDURE IF EXISTS `SP_SaveVendorInfo`;
DELIMITER //
CREATE PROCEDURE `SP_SaveVendorInfo`($VendorType int,$vendorName varchar(50),$Address varchar(100),
$vendorMobile varchar(10),
$Email varchar(50),$chkactive int,$vendorId int,$mode varchar(10),$User_id int,$ddlPhonecode int)
begin
if($mode='I')then
if not exists(select phone from vendor where Phone=$vendorMobile)then
if not exists(select email from vendor where email=$Email)then
insert into vendor(vendorTypeid,vendorName,vendorAddress,phonecode,phone,email,Active,createdby,createdate,modifiedby,modifieddate)
values($VendorType,$vendorName,$Address,$ddlPhonecode,$vendorMobile,$Email,$chkactive,$User_id,curdate(),$User_id,curdate());
select '1';
else
select 'duplicate_email';
end if;
else
select 'duplicate_phone';
end if;
else
if exists(select vendorid from vendor where vendorid=$vendorId)then
if not exists(select phone from vendor where Phone=$vendorMobile and vendorid!=$vendorId)then
if not exists(select email from vendor where email=$Email and vendorid!=$vendorId)then
update vendor set vendorTypeid=$VendorType,vendorName=$vendorName,vendorAddress=$Address,phonecode=$ddlPhonecode
,phone=$vendorMobile,email=$Email,modifiedby=$User_id,modifieddate=curdate()
where vendorid=$vendorId;
select '2';
else
select 'duplicate_email';
end if;
else
select 'duplicate_phone';
end if;
else
select '-1';
end if;

end if;


end//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.sp_tmp
DROP PROCEDURE IF EXISTS `sp_tmp`;
DELIMITER //
CREATE PROCEDURE `sp_tmp`()
BEGIN

CREATE TEMPORARY TABLE tmp1 (BrandId INT, ShipperId INT, BrandName VARCHAR(200), ShipperName VARCHAR(200), cargoarrivalid VARCHAR(20));

INSERT INTO tmp1
select distinct C.BrandId,C.ShipperId,B.BrandName,S.ShipperName, C.cargoarrivalid
-- ,o.PlanVesselDate,o.taxInvno,o.taxInvDate,o.BillsuppNo,o.BillSuppDate, C.SupplierInvoiceNo,
from cargoarrival C
inner join brand B on C.BrandId = B.BrandId
inner join shipper S on C.ShipperId = S.ShipperId;

CREATE TEMPORARY TABLE tmp_qtyPending (BrandId INT NULL, ShipperId INT NULL, QtyPending DOUBLE);-- VARCHAR(65535));
INSERT INTO tmp_qtyPending
select t.BrandId, t.ShipperId, ifnull(sum(BagSize*BagsCount)/1000,0) from cargoarrival t  where -- t.ShipperId =1 and t.BrandId =1
 t.cargoarrivalid not in (select vehicleno from cargounloading
where vehicleno in (select cargoarrivalid from cargoarrival where ShipperId = t.ShipperId and BrandId =t.BrandId) )
GROUP BY t.BrandId, t.ShipperId;




SELECT DISTINCT t.BrandId,t.ShipperId,t.BrandName,t.ShipperName , COUNT(c.vehicleno) NoOfTrucks_Arrived,
(select count(cu.vehicleno) from cargounloading cu 
inner join cargoarrival cx on cx.CargoArrivalId = cu.vehicleNo 
where  cx.BrandId =t.BrandId and cx.ShipperId =t.ShipperId) as TruckUnloaded,
(select sum(BagSize*BagsCount)/1000 from cargoarrival where ShipperId = t.ShipperId and BrandId = t.BrandId) as QtyArrived,
IFNULL(q.QtyPending, 0) QtyPending
FROM tmp1 t
inner join brand B on t.BrandId = B.BrandId
inner join shipper S on t.ShipperId = S.ShipperId
left join tmp_qtyPending q on q.ShipperId = t.ShipperId and q.BrandId = t.BrandId
left join cargoarrival c ON c.brandid=t.BrandId and c.shipperid=t.ShipperId
-- LEFT JOIN cargoarrival c ON c.brandid=t.BrandId and c.shipperid=t.ShipperId
-- ' LEFT JOIN cargoarrival c2 ON c2.brandid=t.BrandId and c2.shipperid=t.ShipperId AND c2.cargoarrivalid not in (', (SELECT vehicleno FROM tmp_cargounloading), ')',
 GROUP BY t.BrandId,t.ShipperId,t.BrandName,t.ShipperName, q.QtyPending;


DROP TEMPORARY TABLE tmp1;
DROP TEMPORARY TABLE tmp_qtyPending;

END//
DELIMITER ;

-- Dumping structure for procedure cargotracker_uat.SP_UsersData_Excel
DROP PROCEDURE IF EXISTS `SP_UsersData_Excel`;
DELIMITER //
CREATE PROCEDURE `SP_UsersData_Excel`($filter varchar(50))
begin
select Name,MobileNumber as Phone,EmailId as `Email Address`,case when Active=1 then 'Active' else 'Inactive' end as Status  from users
where  Name like concat('%',$filter,'%') or MobileNumber like concat('%',$filter,'%')
or EmailId like concat('%',$filter,'%');
end//
DELIMITER ;

-- Dumping structure for table cargotracker_uat.state
DROP TABLE IF EXISTS `state`;
CREATE TABLE IF NOT EXISTS `state` (
  `StateId` int(11) NOT NULL,
  `name` varchar(100) DEFAULT NULL,
  `CountryId` int(11) NOT NULL,
  PRIMARY KEY (`StateId`),
  KEY `CountryId` (`CountryId`),
  CONSTRAINT `state_ibfk_1` FOREIGN KEY (`CountryId`) REFERENCES `country` (`CountryId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for procedure cargotracker_uat.tmp
DROP PROCEDURE IF EXISTS `tmp`;
DELIMITER //
CREATE PROCEDURE `tmp`()
BEGIN

CREATE TEMPORARY TABLE tmp1 (BrandId INT, ShipperId INT, BrandName VARCHAR(200), ShipperName VARCHAR(200), cargoarrivalid VARCHAR(20));

INSERT INTO tmp1
select distinct C.BrandId,C.ShipperId,B.BrandName,S.ShipperName, C.cargoarrivalid
-- ,o.PlanVesselDate,o.taxInvno,o.taxInvDate,o.BillsuppNo,o.BillSuppDate, C.SupplierInvoiceNo,
from cargoarrival C
inner join brand B on C.BrandId = B.BrandId
inner join shipper S on C.ShipperId = S.ShipperId;

CREATE TEMPORARY TABLE tmp_qtyPending (BrandId INT NULL, ShipperId INT NULL, QtyPending DOUBLE);-- VARCHAR(65535));
INSERT INTO tmp_qtyPending
select t.BrandId, t.ShipperId, ifnull(sum(BagSize*BagsCount)/1000,0) from cargoarrival t  where -- t.ShipperId =1 and t.BrandId =1
 t.cargoarrivalid not in (select vehicleno from cargounloading
where vehicleno in (select cargoarrivalid from cargoarrival where ShipperId = t.ShipperId and BrandId =t.BrandId) )
GROUP BY t.BrandId, t.ShipperId;




SELECT DISTINCT t.BrandId,t.ShipperId,t.BrandName,t.ShipperName  , (SELECT COUNT(c.vehicleno) FROM cargoarrival c WHERE c.brandid=t.BrandId and c.shipperid=t.ShipperId) NoOfTrucks_Arrived,
(select count(cu.vehicleno) from cargounloading cu 
inner join cargoarrival cx on cx.CargoArrivalId = cu.vehicleNo 
where  cx.BrandId =t.BrandId and cx.ShipperId =t.ShipperId) as TruckUnloaded,
(select sum(BagSize*BagsCount)/1000 from cargoarrival where ShipperId = t.ShipperId and BrandId = t.BrandId) as QtyArrived,
IFNULL(q.QtyPending, 0) QtyPending
FROM tmp1 t
left join tmp_qtyPending q on q.ShipperId = t.ShipperId and q.BrandId = t.BrandId
-- LEFT JOIN cargoarrival c ON c.brandid=t.BrandId and c.shipperid=t.ShipperId
-- ' LEFT JOIN cargoarrival c2 ON c2.brandid=t.BrandId and c2.shipperid=t.ShipperId AND c2.cargoarrivalid not in (', (SELECT vehicleno FROM tmp_cargounloading), ')',
 GROUP BY t.BrandId,t.ShipperId,t.BrandName,t.ShipperName, q.QtyPending;


DROP TEMPORARY TABLE tmp1;
DROP TEMPORARY TABLE tmp_qtyPending;

END//
DELIMITER ;

-- Dumping structure for table cargotracker_uat.unloadinglocations
DROP TABLE IF EXISTS `unloadinglocations`;
CREATE TABLE IF NOT EXISTS `unloadinglocations` (
  `UnloadingLocationId` int(11) NOT NULL AUTO_INCREMENT,
  `UnloadingLocation` varchar(30) NOT NULL,
  `Description` varchar(50) DEFAULT NULL,
  `Active` bit(1) NOT NULL DEFAULT b'1',
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  PRIMARY KEY (`UnloadingLocationId`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.users
DROP TABLE IF EXISTS `users`;
CREATE TABLE IF NOT EXISTS `users` (
  `UserId` int(11) NOT NULL AUTO_INCREMENT,
  `Name` varchar(30) DEFAULT NULL,
  `EmailId` varchar(30) NOT NULL,
  `PhoneCode` varchar(5) NOT NULL,
  `MobileNumber` varchar(10) NOT NULL,
  `Password` varchar(20) NOT NULL,
  `Active` bit(1) NOT NULL DEFAULT b'1',
  `Arrival` bit(1) NOT NULL DEFAULT b'0',
  `Allocation` bit(1) NOT NULL DEFAULT b'0',
  `ManageMasters` bit(1) NOT NULL DEFAULT b'0',
  `ManageUsers` bit(1) NOT NULL DEFAULT b'0',
  `CargoArrivalPort` bit(1) NOT NULL DEFAULT b'0',
  `CargoUnloadingPort` bit(1) NOT NULL DEFAULT b'0',
  `ContainerStuffingPort` bit(1) NOT NULL DEFAULT b'0',
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  `Usertype` varchar(20) DEFAULT NULL,
  PRIMARY KEY (`UserId`)
) ENGINE=InnoDB AUTO_INCREMENT=24 DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.varieties
DROP TABLE IF EXISTS `varieties`;
CREATE TABLE IF NOT EXISTS `varieties` (
  `VarietyId` int(11) NOT NULL AUTO_INCREMENT,
  `VarietyName` varchar(20) NOT NULL,
  `Description` varchar(50) DEFAULT NULL,
  `Active` bit(1) NOT NULL DEFAULT b'1',
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  PRIMARY KEY (`VarietyId`)
) ENGINE=InnoDB DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.vendor
DROP TABLE IF EXISTS `vendor`;
CREATE TABLE IF NOT EXISTS `vendor` (
  `VendorId` int(11) NOT NULL AUTO_INCREMENT,
  `VendorTypeID` int(11) NOT NULL,
  `VendorName` varchar(30) DEFAULT NULL,
  `VendorAddress` varchar(100) NOT NULL,
  `phonecode` varchar(5) NOT NULL,
  `Phone` varchar(10) NOT NULL,
  `Email` varchar(30) NOT NULL,
  `Active` bit(1) NOT NULL DEFAULT b'1',
  `Createdby` int(11) NOT NULL,
  `CreateDate` datetime NOT NULL,
  `ModifiedBy` int(11) NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  PRIMARY KEY (`VendorId`),
  KEY `VendorTypeID` (`VendorTypeID`),
  CONSTRAINT `vendor_ibfk_1` FOREIGN KEY (`VendorTypeID`) REFERENCES `vendortype` (`VendorTypeID`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8;

-- Data exporting was unselected.

-- Dumping structure for table cargotracker_uat.vendortype
DROP TABLE IF EXISTS `vendortype`;
CREATE TABLE IF NOT EXISTS `vendortype` (
  `VendorTypeID` int(11) NOT NULL AUTO_INCREMENT,
  `VendorName` varchar(20) NOT NULL,
  `Active` bit(1) NOT NULL DEFAULT b'1',
  `CreateDate` datetime NOT NULL,
  `ModifiedDate` datetime NOT NULL,
  PRIMARY KEY (`VendorTypeID`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=latin1;

-- Data exporting was unselected.

-- Dumping structure for procedure cargotracker_uat.ViewAllocationSearch
DROP PROCEDURE IF EXISTS `ViewAllocationSearch`;
DELIMITER //
CREATE PROCEDURE `ViewAllocationSearch`($ddlshipper int,$ddlbrand int,
$status int,$frmdate varchar(50),$todate varchar(50),$source int)
begin
SELECT * FROM (
select sh.shippername as shippername,b.brandname as brandname,
(select ifnull(SUM(OrderQty),0) from orderbrands where brandid=c.brandid and orderid in(select orderid from orders where shipperName=c.shipperid))as ReqQty,
ifnull((ca.allocateQty),0)as allocateQty,
ifnull((ca.balanceQty),0)as balanceQty,
(SUM(cu.Nettwt) - ifnull((select SUM(AllocateQty) from cargoallocation WHERE brandid=b.brandid and shipperid=sh.shipperid ),0))as weight
from cargounloading cu 
inner join cargoarrival c on c.cargoarrivalId=cu.vehicleNo
inner join shipper sh on sh.shipperid=c.shipperid
inner join brand b on b.brandid=c.brandid 
left join cargoallocation ca on ca.shipperid=c.shipperid and ca.brandid = b.BrandId 
inner join orders o on o.orderid=ca.orderid 
where
CASE WHEN ($frmdate is not null) THEN
o.shippingBill>= str_to_date($frmdate,'%d-%b-%Y')
ELSE true
END
and
CASE WHEN ($todate is not null) THEN
o.shippingBill<= str_to_date($todate,'%d-%b-%Y')
ELSE true
END
and
case when ($ddlshipper is not null)then
   sh.shipperid=$ddlshipper
   else true
   end
   and
   case when ($ddlbrand is not null)then
   b.brandid=$ddlbrand
   else true
   end
   and
   case when ($status is not null)then
   o.InvoiceStatus=$status 
   else true
   end
     group by sh.shippername,b.brandname
    ) tbl
    WHERE 
    case when ($source is not null)then
      CASE WHEN ($source=2) -- no
      THEN  balanceQty!= 0
      WHEN ($source=3) -- no
      THEN balanceQty = 0
      ELSE true
      END
   else true
   end;

end//
DELIMITER ;

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
