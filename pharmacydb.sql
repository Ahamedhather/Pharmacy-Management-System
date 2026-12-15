-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Host: 127.0.0.1
-- Generation Time: Oct 30, 2025 at 02:09 PM
-- Server version: 10.4.32-MariaDB
-- PHP Version: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Database: `pharmacydb`
--

-- --------------------------------------------------------

--
-- Table structure for table `medicines`
--

CREATE TABLE `medicines` (
  `MedicineID` int(11) NOT NULL,
  `MedicineName` varchar(100) NOT NULL,
  `Category` varchar(50) DEFAULT NULL,
  `Quantity` int(11) NOT NULL,
  `Price` decimal(10,2) NOT NULL,
  `ExpiryDate` date NOT NULL,
  `Supplier` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `medicines`
--

INSERT INTO `medicines` (`MedicineID`, `MedicineName`, `Category`, `Quantity`, `Price`, `ExpiryDate`, `Supplier`) VALUES
(1, 'Paracetamol 500mg', 'Tablet', 110, 15.00, '2025-11-30', 'Cipla Ltd.'),
(2, 'Aspirin 100mg', 'Tablet', 50, 22.00, '2025-10-31', 'Glenmark Pharma'),
(3, 'Cetirizine 10mg', 'Tablet', 190, 10.00, '2027-05-01', 'Dr. Reddy’s'),
(4, 'Metformin 500mg', 'Tablet', 90, 35.00, '2026-09-10', 'Intas Pharma'),
(5, 'Paracetamol Syrup 120ml', 'Syrup', 60, 45.00, '2025-08-15', 'Cipla Ltd'),
(6, 'Antacid Suspension 200ml', 'Syrup', 30, 75.00, '2026-03-05', 'GSK Pharma'),
(7, 'Vitamin Syrup 100ml', 'Syrup', 25, 65.00, '2025-12-01', 'Torrent Pharma'),
(8, 'Ibuprofen Syrup 100ml', 'Syrup', 45, 60.00, '2026-06-18', 'Cadila Healthcare'),
(9, 'Vitamin B Complex', 'Capsule', 75, 30.00, '2026-12-31', 'Sun Pharma'),
(10, 'Amoxicillin 500mg', 'Capsule', 50, 48.00, '2025-09-15', 'Torrent Pharma'),
(11, 'Doxycycline 100mg', 'Capsule', 60, 55.00, '2026-07-30', 'Intas Pharma'),
(12, 'Calcium + D3', 'Capsule', 110, 25.00, '2026-10-12', 'Alkem Labs'),
(13, 'Tetanus Toxoid 0.5ml', 'Injection', 35, 95.00, '2027-01-01', 'Serum Institute'),
(14, 'Vitamin B12 Injection', 'Injection', 40, 85.00, '2026-05-15', 'Sun Pharma'),
(15, 'Ceftriaxone 1g', 'Injection', 60, 110.00, '2026-08-25', 'Cipla Ltd'),
(16, 'Saline 500ml', 'Injection', 20, 70.00, '2025-11-05', 'Baxter Healthcare'),
(17, 'Pain Relief Gel 30g', 'Ointment', 50, 120.00, '2027-02-10', 'Sun Pharma'),
(18, 'Antiseptic Ointment 20g', 'Ointment', 30, 80.00, '2026-01-30', 'Himalaya Wellness'),
(19, 'Hydrocortisone Cream 10g', 'Ointment', 25, 95.00, '2026-11-20', 'Intas Pharma'),
(20, 'Skin Moisturizer 25g', 'Ointment', 45, 75.00, '2026-06-01', 'Zydus Healthcare');

-- --------------------------------------------------------

--
-- Table structure for table `prescriptions`
--

CREATE TABLE `prescriptions` (
  `PrescriptionID` int(11) NOT NULL,
  `PatientName` varchar(100) NOT NULL,
  `DoctorName` varchar(100) NOT NULL,
  `MedicineName` varchar(100) NOT NULL,
  `Dosage` varchar(50) DEFAULT NULL,
  `Quantity` int(11) NOT NULL,
  `DateIssued` date NOT NULL,
  `Notes` text DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `prescriptions`
--

INSERT INTO `prescriptions` (`PrescriptionID`, `PatientName`, `DoctorName`, `MedicineName`, `Dosage`, `Quantity`, `DateIssued`, `Notes`) VALUES
(1, 'John Silva', 'Dr. Lakmal Perera', 'Paracetamol 500mg', '1 tablet 3 times daily', 15, '2025-10-01', 'For fever and headache'),
(2, 'Nimali Fernando', 'Dr. Ruwan De Silva', 'Amoxicillin 250mg', '1 capsule every 8 hours', 21, '2025-10-02', 'Complete full course for infection'),
(3, 'Aruna Bandara', 'Dr. Kamal Gunasekara', 'Cough Syrup 100ml', '10ml twice daily', 1, '2025-10-03', 'Take after meals'),
(4, 'Heshani Kumari', 'Dr. Priyantha Jayasuriya', 'Vitamin B Complex', '1 capsule daily', 30, '2025-10-04', 'To improve energy levels'),
(5, 'Suresh Perera', 'Dr. Lakmal Perera', 'Metformin 500mg', '1 tablet after breakfast', 30, '2025-10-05', 'Monitor blood sugar regularly'),
(6, 'Dilani Jayawardena', 'Dr. Malsha Senanayake', 'Antacid Suspension 200ml', '15ml before meals', 1, '2025-10-06', 'For acid reflux'),
(7, 'Tharindu Wickramasinghe', 'Dr. Kavindu Fernando', 'Omeprazole 20mg', '1 capsule before breakfast', 14, '2025-10-07', 'Avoid spicy food'),
(8, 'Ishara Madushani', 'Dr. Malsha Senanayake', 'Cetirizine 10mg', '1 tablet at night', 10, '2025-10-08', 'For allergic rhinitis'),
(9, 'Kasun Jayasiri', 'Dr. Ruwan De Silva', 'Aspirin 100mg', '1 tablet daily', 30, '2025-10-09', 'For mild pain relief'),
(10, 'Piumi Dissanayake', 'Dr. Lakmal Perera', 'Calcium + D3', '1 capsule twice daily', 20, '2025-10-10', 'For calcium deficiency');

-- --------------------------------------------------------

--
-- Table structure for table `sales`
--

CREATE TABLE `sales` (
  `SaleID` int(11) NOT NULL,
  `InvoiceNo` varchar(50) NOT NULL,
  `SaleDate` date NOT NULL,
  `CustomerName` varchar(100) DEFAULT NULL,
  `TotalAmount` decimal(10,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `sales`
--

INSERT INTO `sales` (`SaleID`, `InvoiceNo`, `SaleDate`, `CustomerName`, `TotalAmount`) VALUES
(3, 'INV-20251030175917', '2025-10-30', 'sath', 370.00),
(4, 'INV-20251030183814', '2025-10-30', 'ms hather A', 100.00);

-- --------------------------------------------------------

--
-- Table structure for table `sale_items`
--

CREATE TABLE `sale_items` (
  `ItemID` int(11) NOT NULL,
  `SaleID` int(11) DEFAULT NULL,
  `MedicineName` varchar(100) DEFAULT NULL,
  `Quantity` int(11) DEFAULT NULL,
  `UnitPrice` decimal(10,2) DEFAULT NULL,
  `TotalPrice` decimal(10,2) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `sale_items`
--

INSERT INTO `sale_items` (`ItemID`, `SaleID`, `MedicineName`, `Quantity`, `UnitPrice`, `TotalPrice`) VALUES
(1, 3, 'Paracetamol 500mg', 10, 15.00, 150.00),
(2, 3, 'Aspirin 100mg', 10, 22.00, 220.00),
(3, 4, 'Cetirizine 10mg', 10, 10.00, 100.00);

-- --------------------------------------------------------

--
-- Table structure for table `users`
--

CREATE TABLE `users` (
  `UserID` int(11) NOT NULL,
  `Username` varchar(50) NOT NULL,
  `Password` varchar(100) NOT NULL,
  `FullName` varchar(100) DEFAULT NULL,
  `Role` enum('Admin','Pharmacist','Staff') NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Dumping data for table `users`
--

INSERT INTO `users` (`UserID`, `Username`, `Password`, `FullName`, `Role`) VALUES
(1, 'admin', '1234', 'System Admin', 'Admin'),
(2, 'p1', '1234', 'John Smith', 'Pharmacist'),
(3, 's1', '1234', 'Mary Doe', 'Staff'),
(4, 'a1', '1234', 'Ahamed', 'Admin');

--
-- Indexes for dumped tables
--

--
-- Indexes for table `medicines`
--
ALTER TABLE `medicines`
  ADD PRIMARY KEY (`MedicineID`);

--
-- Indexes for table `prescriptions`
--
ALTER TABLE `prescriptions`
  ADD PRIMARY KEY (`PrescriptionID`);

--
-- Indexes for table `sales`
--
ALTER TABLE `sales`
  ADD PRIMARY KEY (`SaleID`);

--
-- Indexes for table `sale_items`
--
ALTER TABLE `sale_items`
  ADD PRIMARY KEY (`ItemID`),
  ADD KEY `SaleID` (`SaleID`);

--
-- Indexes for table `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`UserID`),
  ADD UNIQUE KEY `Username` (`Username`);

--
-- AUTO_INCREMENT for dumped tables
--

--
-- AUTO_INCREMENT for table `medicines`
--
ALTER TABLE `medicines`
  MODIFY `MedicineID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=21;

--
-- AUTO_INCREMENT for table `prescriptions`
--
ALTER TABLE `prescriptions`
  MODIFY `PrescriptionID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;

--
-- AUTO_INCREMENT for table `sales`
--
ALTER TABLE `sales`
  MODIFY `SaleID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT for table `sale_items`
--
ALTER TABLE `sale_items`
  MODIFY `ItemID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT for table `users`
--
ALTER TABLE `users`
  MODIFY `UserID` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- Constraints for dumped tables
--

--
-- Constraints for table `sale_items`
--
ALTER TABLE `sale_items`
  ADD CONSTRAINT `sale_items_ibfk_1` FOREIGN KEY (`SaleID`) REFERENCES `sales` (`SaleID`) ON DELETE CASCADE;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
