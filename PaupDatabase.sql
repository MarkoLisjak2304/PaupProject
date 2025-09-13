-- MySQL dump 10.13  Distrib 8.0.43, for Win64 (x86_64)
--
-- Host: localhost    Database: paupshema
-- ------------------------------------------------------
-- Server version	9.4.0

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `orders`
--

DROP TABLE IF EXISTS `orders`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `orders` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `ProductId` int NOT NULL,
  `Username` varchar(255) NOT NULL,
  `PurchaseDate` datetime NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `ProductId` (`ProductId`),
  CONSTRAINT `orders_ibfk_1` FOREIGN KEY (`ProductId`) REFERENCES `products` (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `orders`
--

LOCK TABLES `orders` WRITE;
/*!40000 ALTER TABLE `orders` DISABLE KEYS */;
/*!40000 ALTER TABLE `orders` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `products`
--

DROP TABLE IF EXISTS `products`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `products` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(100) NOT NULL,
  `ImageUrl` varchar(255) NOT NULL,
  `Price` decimal(10,2) NOT NULL,
  `Active` tinyint(1) NOT NULL DEFAULT '1',
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=86 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `products`
--

LOCK TABLES `products` WRITE;
/*!40000 ALTER TABLE `products` DISABLE KEYS */;
INSERT INTO `products` VALUES (57,'iPhone 14','/images/phone-a.jpg',799.99,1),(58,'Samsung Galaxy S23','/images/phone-b.jpg',899.99,1),(59,'Google Pixel 8','/images/phone-c.jpg',699.99,1),(60,'iPhone 14 Pro','/images/phone-a.jpg',999.99,1),(61,'Samsung Galaxy S23 Ultra','/images/phone-b.jpg',1199.99,1),(62,'Google Pixel 8 Pro','/images/phone-c.jpg',899.99,1),(63,'iPhone 13','/images/phone-a.jpg',599.99,1),(64,'Samsung Galaxy S22','/images/phone-b.jpg',649.99,1),(65,'Google Pixel 7','/images/phone-c.jpg',599.99,1),(66,'iPhone 14','/images/phone-b.jpg',799.99,1),(67,'iPhone 14 Pro','/images/phone-c.jpg',999.99,1),(68,'iPhone 13','/images/phone-a.jpg',599.99,1),(69,'iPhone 13 Pro','/images/phone-b.jpg',899.99,1),(70,'iPhone 12','/images/phone-c.jpg',499.99,1),(71,'iPhone 12 Pro','/images/phone-a.jpg',699.99,1),(72,'Samsung Galaxy S23','/images/phone-c.jpg',899.99,1),(73,'Samsung Galaxy S23 Ultra','/images/phone-a.jpg',1199.99,1),(74,'Samsung Galaxy S22','/images/phone-c.jpg',649.99,1),(75,'Samsung Galaxy S22 Ultra','/images/phone-b.jpg',999.99,1),(76,'Samsung Galaxy Note 20','/images/phone-a.jpg',849.99,1),(77,'Samsung Galaxy Note 20 Ultra','/images/phone-c.jpg',1099.99,1),(78,'Google Pixel 8','/images/phone-b.jpg',699.99,1),(79,'Google Pixel 8 Pro','/images/phone-a.jpg',899.99,1),(80,'Google Pixel 7','/images/phone-b.jpg',599.99,1),(81,'Google Pixel 7 Pro','/images/phone-c.jpg',799.99,1),(82,'Google Pixel 6','/images/phone-a.jpg',499.99,1),(83,'Google Pixel 6 Pro','/images/phone-b.jpg',699.99,1),(84,'Google Pixel 5','/images/phone-c.jpg',399.99,1),(85,'Google Pixel 5a','/images/phone-a.jpg',449.99,1);
/*!40000 ALTER TABLE `products` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Username` varchar(50) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Username` (`Username`)
) ENGINE=InnoDB AUTO_INCREMENT=16 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (9,'Admin','$2a$11$c7H/vgC5Flw305rymgR4w.wtVLTyaiC0sDFCLQPDeFgtwUfFPn.4W');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2025-09-01 15:45:15
