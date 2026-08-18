using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HospitalManagementSystem.Migrations
{
    /// <inheritdoc />
    public partial class Phase1_FoundationDataIntegrity : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // 1. Drop old Cascade Delete foreign keys for Bills and Reports to replace them with Restrict
            migrationBuilder.DropForeignKey(
                name: "FK_Bills_Patients_PatientId",
                table: "Bills");

            migrationBuilder.DropForeignKey(
                name: "FK_Reports_Patients_PatientId",
                table: "Reports");

            // 2. Add new DepartmentId columns (nullable)
            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Rooms",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Nurses",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "DepartmentId",
                table: "Doctors",
                type: "int",
                nullable: true);

            // 3. Change salary and price data types to decimal(18,2)
            migrationBuilder.AlterColumn<decimal>(
                name: "Price",
                table: "Medicines",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Salary",
                table: "Nurses",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            migrationBuilder.AlterColumn<decimal>(
                name: "Salary",
                table: "Doctors",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                oldClrType: typeof(int),
                oldType: "int");

            // =========================================================================
            // 4. DATA PRESERVATION & MAPPING
            // Map existing Doctor and Nurse string Department values to primary DepartmentId
            // =========================================================================

            // Map Doctor string "Cardiology" to primary DepartmentId (DepartmentId 1)
            migrationBuilder.Sql(@"
                UPDATE doc
                SET doc.DepartmentId = d.MinDepartmentId
                FROM Doctors doc
                INNER JOIN (
                    SELECT LTRIM(RTRIM(DepartmentName)) AS CleanName, MIN(DepartmentId) AS MinDepartmentId
                    FROM Departments
                    GROUP BY LTRIM(RTRIM(DepartmentName))
                ) d ON LTRIM(RTRIM(doc.Department)) = d.CleanName
                WHERE doc.Department IS NOT NULL AND doc.Department <> '';
            ");

            // Map Nurse string "Cardiology" to primary DepartmentId (DepartmentId 1)
            migrationBuilder.Sql(@"
                UPDATE n
                SET n.DepartmentId = d.MinDepartmentId
                FROM Nurses n
                INNER JOIN (
                    SELECT LTRIM(RTRIM(DepartmentName)) AS CleanName, MIN(DepartmentId) AS MinDepartmentId
                    FROM Departments
                    GROUP BY LTRIM(RTRIM(DepartmentName))
                ) d ON LTRIM(RTRIM(n.Department)) = d.CleanName
                WHERE n.Department IS NOT NULL AND n.Department <> '';
            ");

            // Reassign any references from duplicate DepartmentId 4 to primary DepartmentId 1
            migrationBuilder.Sql(@"
                UPDATE Appointments
                SET DepartmentId = 1
                WHERE DepartmentId = 4;
            ");

            // Safely delete duplicate DepartmentId 4 only if DepartmentId 1 exists and is confirmed identical
            migrationBuilder.Sql(@"
                DELETE FROM Departments
                WHERE DepartmentId = 4 
                  AND DepartmentName = 'Cardiology'
                  AND EXISTS (SELECT 1 FROM Departments WHERE DepartmentId = 1 AND DepartmentName = 'Cardiology');
            ");

            // =========================================================================
            // 5. SAFELY DROP OLD STRING COLUMNS (AFTER MAPPING IS COMPLETE)
            // =========================================================================
            migrationBuilder.DropColumn(
                name: "Department",
                table: "Doctors");

            migrationBuilder.DropColumn(
                name: "Department",
                table: "Nurses");

            // =========================================================================
            // 6. ALTER KEY COLUMNS TO BOUNDED LENGTH (nvarchar(255)) BEFORE INDEXING
            // =========================================================================

            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "RoleName",
                table: "Roles",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "PermissionName",
                table: "Permissions",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.AlterColumn<string>(
                name: "RoomNumber",
                table: "Rooms",
                type: "nvarchar(255)",
                maxLength: 255,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)",
                oldNullable: true);

            // =========================================================================
            // 7. CREATE UNIQUE INDEXES & FOREIGN KEYS
            // =========================================================================

            // Unique Index on User.Email
            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);

            // Unique Index on Role.RoleName
            migrationBuilder.CreateIndex(
                name: "IX_Roles_RoleName",
                table: "Roles",
                column: "RoleName",
                unique: true);

            // Unique Index on Permission.PermissionName
            migrationBuilder.CreateIndex(
                name: "IX_Permissions_PermissionName",
                table: "Permissions",
                column: "PermissionName",
                unique: true);

            // Unique Filtered Index on Room.RoomNumber
            migrationBuilder.CreateIndex(
                name: "IX_Rooms_RoomNumber",
                table: "Rooms",
                column: "RoomNumber",
                unique: true,
                filter: "[RoomNumber] IS NOT NULL");

            // Index for Rooms.DepartmentId
            migrationBuilder.CreateIndex(
                name: "IX_Rooms_DepartmentId",
                table: "Rooms",
                column: "DepartmentId");

            // Index for Nurses.DepartmentId
            migrationBuilder.CreateIndex(
                name: "IX_Nurses_DepartmentId",
                table: "Nurses",
                column: "DepartmentId");

            // Index for Doctors.DepartmentId
            migrationBuilder.CreateIndex(
                name: "IX_Doctors_DepartmentId",
                table: "Doctors",
                column: "DepartmentId");

            // Foreign Key Doctor -> Department (SetNull)
            migrationBuilder.AddForeignKey(
                name: "FK_Doctors_Departments_DepartmentId",
                table: "Doctors",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.SetNull);

            // Foreign Key Nurse -> Department (SetNull)
            migrationBuilder.AddForeignKey(
                name: "FK_Nurses_Departments_DepartmentId",
                table: "Nurses",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.SetNull);

            // Foreign Key Room -> Department (SetNull)
            migrationBuilder.AddForeignKey(
                name: "FK_Rooms_Departments_DepartmentId",
                table: "Rooms",
                column: "DepartmentId",
                principalTable: "Departments",
                principalColumn: "DepartmentId",
                onDelete: ReferentialAction.SetNull);

            // Restrict Delete for Bill -> Patient
            migrationBuilder.AddForeignKey(
                name: "FK_Bills_Patients_PatientId",
                table: "Bills",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "PatientId",
                onDelete: ReferentialAction.Restrict);

            // Restrict Delete for Report -> Patient
            migrationBuilder.AddForeignKey(
                name: "FK_Reports_Patients_PatientId",
                table: "Reports",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "PatientId",
                onDelete: ReferentialAction.Restrict);

            // Restrict Delete for Payment -> Bill (Explicit)
            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Bills_BillId",
                table: "Payments");

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Bills_BillId",
                table: "Payments",
                column: "BillId",
                principalTable: "Bills",
                principalColumn: "BillId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // 1. Drop FKs added/modified in Up
            migrationBuilder.DropForeignKey(
                name: "FK_Bills_Patients_PatientId",
                table: "Bills");

            migrationBuilder.DropForeignKey(
                name: "FK_Doctors_Departments_DepartmentId",
                table: "Doctors");

            migrationBuilder.DropForeignKey(
                name: "FK_Nurses_Departments_DepartmentId",
                table: "Nurses");

            migrationBuilder.DropForeignKey(
                name: "FK_Payments_Bills_BillId",
                table: "Payments");

            migrationBuilder.DropForeignKey(
                name: "FK_Reports_Patients_PatientId",
                table: "Reports");

            migrationBuilder.DropForeignKey(
                name: "FK_Rooms_Departments_DepartmentId",
                table: "Rooms");

            // 2. Drop indexes added in Up
            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_RoomNumber",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Rooms_DepartmentId",
                table: "Rooms");

            migrationBuilder.DropIndex(
                name: "IX_Roles_RoleName",
                table: "Roles");

            migrationBuilder.DropIndex(
                name: "IX_Permissions_PermissionName",
                table: "Permissions");

            migrationBuilder.DropIndex(
                name: "IX_Nurses_DepartmentId",
                table: "Nurses");

            migrationBuilder.DropIndex(
                name: "IX_Doctors_DepartmentId",
                table: "Doctors");

            // Restore key columns back to nvarchar(max)
            migrationBuilder.AlterColumn<string>(
                name: "Email",
                table: "Users",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "RoleName",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "PermissionName",
                table: "Permissions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255);

            migrationBuilder.AlterColumn<string>(
                name: "RoomNumber",
                table: "Rooms",
                type: "nvarchar(max)",
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(255)",
                oldMaxLength: 255,
                oldNullable: true);

            // 3. Recreate deleted duplicate DepartmentId = 4 if it was deleted during Up
            migrationBuilder.Sql(@"
                IF NOT EXISTS (SELECT 1 FROM Departments WHERE DepartmentId = 4)
                BEGIN
                    SET IDENTITY_INSERT Departments ON;
                    INSERT INTO Departments (DepartmentId, DepartmentName, Description)
                    VALUES (4, 'Cardiology', NULL);
                    SET IDENTITY_INSERT Departments OFF;
                END
            ");

            // 4. Restore Doctor.Department and Nurse.Department string columns
            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "Doctors",
                type: "nvarchar(max)",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "Nurses",
                type: "nvarchar(max)",
                nullable: true);

            // Populate string Department column from DepartmentName via DepartmentId before dropping DepartmentId
            migrationBuilder.Sql(@"
                UPDATE doc
                SET doc.Department = dep.DepartmentName
                FROM Doctors doc
                INNER JOIN Departments dep ON doc.DepartmentId = dep.DepartmentId;
            ");

            migrationBuilder.Sql(@"
                UPDATE n
                SET n.Department = dep.DepartmentName
                FROM Nurses n
                INNER JOIN Departments dep ON n.DepartmentId = dep.DepartmentId;
            ");

            // 5. Drop DepartmentId columns
            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Nurses");

            migrationBuilder.DropColumn(
                name: "DepartmentId",
                table: "Doctors");

            // 6. Round decimal values to integers before altering types back to int
            migrationBuilder.Sql(@"
                UPDATE Medicines SET Price = ROUND(Price, 0);
                UPDATE Nurses SET Salary = ROUND(Salary, 0);
                UPDATE Doctors SET Salary = ROUND(Salary, 0);
            ");

            // 7. Restore original int types for Salary and Price
            migrationBuilder.AlterColumn<int>(
                name: "Price",
                table: "Medicines",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<int>(
                name: "Salary",
                table: "Nurses",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            migrationBuilder.AlterColumn<int>(
                name: "Salary",
                table: "Doctors",
                type: "int",
                nullable: false,
                oldClrType: typeof(decimal),
                oldType: "decimal(18,2)",
                oldPrecision: 18,
                oldScale: 2);

            // 8. Restore original foreign key delete behaviors (Cascade for Bills, Reports, Payments)
            migrationBuilder.AddForeignKey(
                name: "FK_Bills_Patients_PatientId",
                table: "Bills",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "PatientId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Payments_Bills_BillId",
                table: "Payments",
                column: "BillId",
                principalTable: "Bills",
                principalColumn: "BillId",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Reports_Patients_PatientId",
                table: "Reports",
                column: "PatientId",
                principalTable: "Patients",
                principalColumn: "PatientId",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
