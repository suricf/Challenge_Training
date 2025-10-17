-- --------------------------------------------------------
-- Host:                         127.0.0.1
-- Server version:               11.5.2-MariaDB - mariadb.org binary distribution
-- Server OS:                    Win64
-- HeidiSQL Version:             12.8.0.6908
-- --------------------------------------------------------

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET NAMES utf8 */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;


-- Dumping database structure for training
DROP DATABASE IF EXISTS `training`;
CREATE DATABASE IF NOT EXISTS `training` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci */;
USE `training`;

-- Dumping structure for table training.categories
DROP TABLE IF EXISTS `categories`;
CREATE TABLE IF NOT EXISTS `categories` (
  `Id` char(36) NOT NULL,
  `Name` varchar(100) NOT NULL,
  `CreatedAt` datetime NOT NULL,
  `UpdatedAt` datetime NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `idx_categories_name` (`Name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Dumping data for table training.categories: ~1 rows (approximately)
DELETE FROM `categories`;
INSERT INTO `categories` (`Id`, `Name`, `CreatedAt`, `UpdatedAt`) VALUES
	('4f2504e0-4f89-11d3-9a0c-0305e82c3302', 'Electronics', '2025-10-02 14:04:59', '2025-10-02 14:04:59');

-- Dumping structure for table training.products
DROP TABLE IF EXISTS `products`;
CREATE TABLE IF NOT EXISTS `products` (
  `Id` char(36) NOT NULL DEFAULT uuid(),
  `Name` varchar(100) NOT NULL,
  `Price` decimal(18,2) NOT NULL,
  `Description` varchar(500) DEFAULT NULL,
  `CategoryId` char(36) DEFAULT NULL,
  `CreatedAt` datetime NOT NULL,
  `UpdatedAt` datetime NOT NULL,
  PRIMARY KEY (`Id`),
  KEY `idx_products_categoryid` (`CategoryId`),
  CONSTRAINT `products_ibfk_1` FOREIGN KEY (`CategoryId`) REFERENCES `categories` (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Dumping data for table training.products: ~1 rows (approximately)
DELETE FROM `products`;
INSERT INTO `products` (`Id`, `Name`, `Price`, `Description`, `CategoryId`, `CreatedAt`, `UpdatedAt`) VALUES
	('24006bfb-1164-48b5-8805-a04eeb7ee579', 'Smartphone23', 699.99, 'Latest model smartphone', '4f2504e0-4f89-11d3-9a0c-0305e82c3302', '2025-10-02 15:19:40', '2025-10-02 15:19:40');

-- Dumping structure for table training.roles
DROP TABLE IF EXISTS `roles`;
CREATE TABLE IF NOT EXISTS `roles` (
  `Id` char(36) NOT NULL,
  `Name` varchar(50) NOT NULL,
  `CreatedAt` datetime NOT NULL,
  `UpdatedAt` datetime NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `idx_roles_name` (`Name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Dumping data for table training.roles: ~2 rows (approximately)
DELETE FROM `roles`;
INSERT INTO `roles` (`Id`, `Name`, `CreatedAt`, `UpdatedAt`) VALUES
	('6f2504e0-4f89-11d3-9a0c-0305e82c3304', 'Admin', '2025-10-02 16:02:14', '2025-10-02 16:02:14'),
	('929a2d95-9f6e-11f0-b5d8-40c2ba61fff9', 'User', '2025-10-02 16:02:14', '2025-10-02 16:02:14');

-- Dumping structure for table training.users
DROP TABLE IF EXISTS `users`;
CREATE TABLE IF NOT EXISTS `users` (
  `Id` char(36) NOT NULL DEFAULT uuid(),
  `Name` varchar(50) NOT NULL,
  `Email` varchar(100) NOT NULL,
  `PasswordHash` varchar(255) NOT NULL,
  `CreatedAt` datetime NOT NULL,
  `UpdatedAt` datetime NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `idx_users_email` (`Email`),
  KEY `idx_users_name` (`Name`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Dumping data for table training.users: ~4 rows (approximately)
DELETE FROM `users`;
INSERT INTO `users` (`Id`, `Name`, `Email`, `PasswordHash`, `CreatedAt`, `UpdatedAt`) VALUES
	('4a7b218f-7fe3-4e91-abc0-fe48dfa13637', 'Jane Doe', 'qaad@gmail.com', '$2a$11$nEo4EH6ExUaYqwajF9EX8.EhRlx1y.Di5wc8qQYbydCe2QukXWhI6', '2025-10-02 16:11:50', '2025-10-02 16:20:27'),
	('50f24f03-4cb8-4e2a-86c4-a8c02abdfa3b', 'admin', 'admin@gmail.com', '$2a$11$wvda3TsbOmSWM..HMaC97Olakx4jd2bRsIjyZ9X1c.Ql0ay0jteEm', '2025-10-10 16:36:22', '2025-10-10 16:36:22'),
	('a6d6b705-73f6-4d58-be54-dcad47e8be33', 'JaneDoe', 'jane.doe@example.com', '$2a$11$og3XyRSiYMoNIzkxeUNg/u8fhOMcBkTC0teut3FgokcdJ6MdyTmXm', '2025-10-10 16:15:31', '2025-10-10 16:15:31'),
	('c51688b9-e6bb-4157-be36-45f7ddd248b9', 'Jane Doe', 'q', '$2a$11$oWQ4uAawaTb9oec/oSe3iOh1Ddn/sD9GXqCCA2U9jlNxVGjrzI.qC', '2025-10-02 16:06:17', '2025-10-02 16:06:17');

-- Dumping structure for table training.user_roles
DROP TABLE IF EXISTS `user_roles`;
CREATE TABLE IF NOT EXISTS `user_roles` (
  `UserId` char(36) NOT NULL,
  `RoleId` char(36) NOT NULL,
  PRIMARY KEY (`UserId`,`RoleId`),
  KEY `RoleId` (`RoleId`),
  CONSTRAINT `user_roles_ibfk_1` FOREIGN KEY (`UserId`) REFERENCES `users` (`Id`),
  CONSTRAINT `user_roles_ibfk_2` FOREIGN KEY (`RoleId`) REFERENCES `roles` (`Id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

-- Dumping data for table training.user_roles: ~3 rows (approximately)
DELETE FROM `user_roles`;
INSERT INTO `user_roles` (`UserId`, `RoleId`) VALUES
	('50f24f03-4cb8-4e2a-86c4-a8c02abdfa3b', '6f2504e0-4f89-11d3-9a0c-0305e82c3304'),
	('50f24f03-4cb8-4e2a-86c4-a8c02abdfa3b', '929a2d95-9f6e-11f0-b5d8-40c2ba61fff9'),
	('a6d6b705-73f6-4d58-be54-dcad47e8be33', '929a2d95-9f6e-11f0-b5d8-40c2ba61fff9');

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
