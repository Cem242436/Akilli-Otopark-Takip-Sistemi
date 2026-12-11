-- MySQL dump 10.13  Distrib 8.0.46, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: otoparksarjdb
-- ------------------------------------------------------
-- Server version	8.0.46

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
-- Table structure for table `aractipleri`
--

DROP TABLE IF EXISTS `aractipleri`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `aractipleri` (
  `AracTipiID` int NOT NULL AUTO_INCREMENT,
  `TipAdi` varchar(40) NOT NULL,
  `SaatlikParkUcreti` decimal(10,2) NOT NULL,
  `SaatlikSarjUcreti` decimal(10,2) NOT NULL,
  PRIMARY KEY (`AracTipiID`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `aractipleri`
--

LOCK TABLES `aractipleri` WRITE;
/*!40000 ALTER TABLE `aractipleri` DISABLE KEYS */;
INSERT INTO `aractipleri` VALUES (1,'Binek',50.00,0.00),(2,'SUV / Ticari',75.00,0.00),(3,'Hibrit',60.00,90.00),(4,'Elektrikli',60.00,140.00);
/*!40000 ALTER TABLE `aractipleri` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `islemler`
--

DROP TABLE IF EXISTS `islemler`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `islemler` (
  `IslemID` int NOT NULL AUTO_INCREMENT,
  `Plaka` varchar(20) NOT NULL,
  `AracTipiID` int NOT NULL,
  `PeronID` int DEFAULT NULL,
  `PersonelID` int NOT NULL,
  `Saat` int NOT NULL,
  `EskiSarj` int NOT NULL,
  `YeniSarj` int NOT NULL,
  `Tutar` decimal(10,2) NOT NULL,
  `Tarih` datetime NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `CikisNotu` varchar(150) DEFAULT '-',
  PRIMARY KEY (`IslemID`),
  KEY `AracTipiID` (`AracTipiID`),
  KEY `PeronID` (`PeronID`),
  KEY `PersonelID` (`PersonelID`),
  CONSTRAINT `islemler_ibfk_1` FOREIGN KEY (`AracTipiID`) REFERENCES `aractipleri` (`AracTipiID`),
  CONSTRAINT `islemler_ibfk_2` FOREIGN KEY (`PeronID`) REFERENCES `peronlar` (`PeronID`),
  CONSTRAINT `islemler_ibfk_3` FOREIGN KEY (`PersonelID`) REFERENCES `personeller` (`PersonelID`)
) ENGINE=InnoDB AUTO_INCREMENT=51 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `islemler`
--

LOCK TABLES `islemler` WRITE;
/*!40000 ALTER TABLE `islemler` DISABLE KEYS */;
/*!40000 ALTER TABLE `islemler` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `peronlar`
--

DROP TABLE IF EXISTS `peronlar`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `peronlar` (
  `PeronID` int NOT NULL AUTO_INCREMENT,
  `PeronAdi` varchar(30) NOT NULL,
  `Durum` varchar(10) NOT NULL DEFAULT 'Bos',
  `Plaka` varchar(20) NOT NULL DEFAULT '-',
  PRIMARY KEY (`PeronID`)
) ENGINE=InnoDB AUTO_INCREMENT=15 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `peronlar`
--

LOCK TABLES `peronlar` WRITE;
/*!40000 ALTER TABLE `peronlar` DISABLE KEYS */;
INSERT INTO `peronlar` VALUES (1,'AC-1','Boş',''),(2,'AC-2','Boş',''),(3,'AC-3','Boş',''),(4,'AC-4','Boş',''),(5,'AC-5','Boş',''),(6,'AC-6','Boş',''),(7,'AC-7','Boş',''),(8,'DC-1','Boş',''),(9,'DC-2','Boş',''),(10,'DC-3','Boş',''),(11,'DC-4','Boş',''),(12,'DC-5','Boş',''),(13,'DC-6','Boş',''),(14,'DC-7','Boş','');
/*!40000 ALTER TABLE `peronlar` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `personeller`
--

DROP TABLE IF EXISTS `personeller`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `personeller` (
  `PersonelID` int NOT NULL AUTO_INCREMENT,
  `AdSoyad` varchar(60) NOT NULL,
  `KullaniciAdi` varchar(30) NOT NULL,
  `Sifre` varchar(30) NOT NULL,
  PRIMARY KEY (`PersonelID`),
  UNIQUE KEY `KullaniciAdi` (`KullaniciAdi`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_0900_ai_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `personeller`
--

LOCK TABLES `personeller` WRITE;
/*!40000 ALTER TABLE `personeller` DISABLE KEYS */;
INSERT INTO `personeller` VALUES (1,'Cem Atalay','Atalaycem','1903'),(2,'Koray Eker','Ekerkoray','190223'),(3,'Ozan Kaan Çicek','Çicekozan','1905'),(4,'Kullanıcı','admin','1234');
/*!40000 ALTER TABLE `personeller` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-12-11 16:55:44
