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

-- Dumping data for table training.categories: ~1 rows (approximately)
INSERT INTO `categories` (`Id`, `Name`, `CreatedAt`, `UpdatedAt`) VALUES
	('4f2504e0-4f89-11d3-9a0c-0305e82c3302', 'Electronics', '2025-10-02 14:04:59', '2025-10-02 14:04:59');

-- Dumping data for table training.products: ~1 rows (approximately)
INSERT INTO `products` (`Id`, `Name`, `Price`, `Description`, `CategoryId`, `CreatedAt`, `UpdatedAt`) VALUES
	('24006bfb-1164-48b5-8805-a04eeb7ee579', 'Smartphone', 699.99, 'Latest model smartphone', '4f2504e0-4f89-11d3-9a0c-0305e82c3302', '2025-10-02 14:05:06', '2025-10-02 14:05:06');

-- Dumping data for table training.roles: ~0 rows (approximately)

-- Dumping data for table training.users: ~0 rows (approximately)

-- Dumping data for table training.user_roles: ~0 rows (approximately)

/*!40103 SET TIME_ZONE=IFNULL(@OLD_TIME_ZONE, 'system') */;
/*!40101 SET SQL_MODE=IFNULL(@OLD_SQL_MODE, '') */;
/*!40014 SET FOREIGN_KEY_CHECKS=IFNULL(@OLD_FOREIGN_KEY_CHECKS, 1) */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40111 SET SQL_NOTES=IFNULL(@OLD_SQL_NOTES, 1) */;
