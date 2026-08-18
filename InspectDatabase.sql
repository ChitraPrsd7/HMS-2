-- =====================================================================
-- PHASE 1 — DATABASE PRE-MIGRATION INSPECTION SCRIPT
-- Run this in SQL Server Management Studio (SSMS) or VS SQL Query window
-- Database: HospitalManagementSystem
-- =====================================================================

USE [HospitalManagementSystem];
GO

PRINT '=====================================================';
PRINT '1. EXISTING DEPARTMENTS';
PRINT '=====================================================';
SELECT DepartmentId, DepartmentName 
FROM Departments 
ORDER BY DepartmentId;

PRINT '=====================================================';
PRINT '2. DOCTORS & CURRENT DEPARTMENT STRINGS';
PRINT '=====================================================';
SELECT DoctorId, FirstName, LastName, Department 
FROM Doctors;

PRINT '=====================================================';
PRINT '3. NURSES & CURRENT DEPARTMENT STRINGS';
PRINT '=====================================================';
SELECT NurseId, FirstName, LastName, Department 
FROM Nurses;

PRINT '=====================================================';
PRINT '4. DOCTOR DEPARTMENT MATCHING VERIFICATION';
PRINT '=====================================================';
SELECT 
    d.DoctorId,
    d.FirstName,
    d.LastName,
    d.Department AS OldDepartmentString,
    dep.DepartmentId AS MatchedDepartmentId,
    dep.DepartmentName AS MatchedDepartmentName,
    CASE 
        WHEN d.Department IS NULL OR d.Department = '' THEN 'NULL / EMPTY'
        WHEN dep.DepartmentId IS NOT NULL THEN 'MATCHED ✓'
        ELSE 'UNMATCHED ⚠️'
    END AS MatchStatus
FROM Doctors d
LEFT JOIN Departments dep ON LOWER(TRIM(d.Department)) = LOWER(TRIM(dep.DepartmentName));

PRINT '=====================================================';
PRINT '5. NURSE DEPARTMENT MATCHING VERIFICATION';
PRINT '=====================================================';
SELECT 
    n.NurseId,
    n.FirstName,
    n.LastName,
    n.Department AS OldDepartmentString,
    dep.DepartmentId AS MatchedDepartmentId,
    dep.DepartmentName AS MatchedDepartmentName,
    CASE 
        WHEN n.Department IS NULL OR n.Department = '' THEN 'NULL / EMPTY'
        WHEN dep.DepartmentId IS NOT NULL THEN 'MATCHED ✓'
        ELSE 'UNMATCHED ⚠️'
    END AS MatchStatus
FROM Nurses n
LEFT JOIN Departments dep ON LOWER(TRIM(n.Department)) = LOWER(TRIM(dep.DepartmentName));

PRINT '=====================================================';
PRINT '6. DUPLICATE EMAIL CHECK (Users)';
PRINT '=====================================================';
SELECT Email, COUNT(*) AS DuplicateCount 
FROM Users 
GROUP BY Email 
HAVING COUNT(*) > 1;

PRINT '=====================================================';
PRINT '7. DUPLICATE ROLE NAME CHECK (Roles)';
PRINT '=====================================================';
SELECT RoleName, COUNT(*) AS DuplicateCount 
FROM Roles 
GROUP BY RoleName 
HAVING COUNT(*) > 1;

PRINT '=====================================================';
PRINT '8. DUPLICATE PERMISSION NAME CHECK (Permissions)';
PRINT '=====================================================';
SELECT PermissionName, COUNT(*) AS DuplicateCount 
FROM Permissions 
GROUP BY PermissionName 
HAVING COUNT(*) > 1;

PRINT '=====================================================';
PRINT '9. DUPLICATE ROOM NUMBER CHECK (Rooms)';
PRINT '=====================================================';
SELECT RoomNumber, COUNT(*) AS DuplicateCount 
FROM Rooms 
WHERE RoomNumber IS NOT NULL 
GROUP BY RoomNumber 
HAVING COUNT(*) > 1;
GO
