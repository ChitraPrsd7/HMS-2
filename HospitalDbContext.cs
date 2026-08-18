using HospitalManagementSystem.Model;
using Microsoft.EntityFrameworkCore;

namespace HospitalManagementSystem.Data
{
    public class HospitalDbContext : DbContext
    {
        public HospitalDbContext(DbContextOptions<HospitalDbContext> options)
            : base(options)
        {
        }

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }

        public DbSet<Patient> Patients { get; set; }
        public DbSet<Doctor> Doctors { get; set; }
        public DbSet<Nurse> Nurses { get; set; }

        public DbSet<Department> Departments { get; set; }
        public DbSet<Appointment> Appointments { get; set; }

        public DbSet<Medicine> Medicines { get; set; }
        public DbSet<Room> Rooms { get; set; }

        public DbSet<Bill> Bills { get; set; }
        public DbSet<Payment> Payments { get; set; }

        public DbSet<Permission> Permissions { get; set; }
        public DbSet<RolePermission> RolePermissions { get; set; }

        public DbSet<Report> Reports { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            // =====================================================
            // USER -> ROLE
            // Many Users belong to one Role
            // =====================================================

            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // USER -> PATIENT
            // One User can have one Patient profile
            // Patient.UserId is the FK
            // =====================================================

            modelBuilder.Entity<Patient>()
                .HasOne(p => p.User)
                .WithOne(u => u.Patient)
                .HasForeignKey<Patient>(p => p.UserId)
                .OnDelete(DeleteBehavior.SetNull);


            // =====================================================
            // USER -> DOCTOR
            // One User can have one Doctor profile
            // Doctor.UserId is the FK
            // =====================================================

            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.User)
                .WithOne(u => u.Doctor)
                .HasForeignKey<Doctor>(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull);


            // =====================================================
            // USER -> NURSE
            // One User can have one Nurse profile
            // Nurse.UserId is the FK
            // =====================================================

            modelBuilder.Entity<Nurse>()
                .HasOne(n => n.User)
                .WithOne(u => u.Nurse)
                .HasForeignKey<Nurse>(n => n.UserId)
                .OnDelete(DeleteBehavior.SetNull);


            // =====================================================
            // DOCTOR -> DEPARTMENT
            // Many Doctors belong to one Department
            // =====================================================

            modelBuilder.Entity<Doctor>()
                .HasOne(d => d.Department)
                .WithMany(dep => dep.Doctors)
                .HasForeignKey(d => d.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);


            // =====================================================
            // NURSE -> DEPARTMENT
            // Many Nurses belong to one Department
            // =====================================================

            modelBuilder.Entity<Nurse>()
                .HasOne(n => n.Department)
                .WithMany(dep => dep.Nurses)
                .HasForeignKey(n => n.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);


            // =====================================================
            // ROOM -> DEPARTMENT
            // Many Rooms belong to one Department
            // =====================================================

            modelBuilder.Entity<Room>()
                .HasOne(r => r.Department)
                .WithMany(dep => dep.Rooms)
                .HasForeignKey(r => r.DepartmentId)
                .OnDelete(DeleteBehavior.SetNull);


            // =====================================================
            // ROLE -> ROLE PERMISSIONS
            // =====================================================

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Role)
                .WithMany(r => r.RolePermissions)
                .HasForeignKey(rp => rp.RoleId)
                .OnDelete(DeleteBehavior.Cascade);


            // =====================================================
            // PERMISSION -> ROLE PERMISSIONS
            // =====================================================

            modelBuilder.Entity<RolePermission>()
                .HasOne(rp => rp.Permission)
                .WithMany(p => p.RolePermissions)
                .HasForeignKey(rp => rp.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);


            // Prevent duplicate Role + Permission
            modelBuilder.Entity<RolePermission>()
                .HasIndex(rp => new
                {
                    rp.RoleId,
                    rp.PermissionId
                })
                .IsUnique();


            // =====================================================
            // PATIENT -> APPOINTMENTS
            // =====================================================

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Patient)
                .WithMany(p => p.Appointments)
                .HasForeignKey(a => a.PatientId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // DOCTOR -> APPOINTMENTS
            // =====================================================

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Doctor)
                .WithMany(d => d.Appointments)
                .HasForeignKey(a => a.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // DEPARTMENT -> APPOINTMENTS
            // =====================================================

            modelBuilder.Entity<Appointment>()
                .HasOne(a => a.Department)
                .WithMany(dep => dep.Appointments)
                .HasForeignKey(a => a.DepartmentId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // PATIENT -> BILLS
            // Changed from Cascade to Restrict
            // Financial records must not be auto-deleted
            // =====================================================

            modelBuilder.Entity<Bill>()
                .HasOne(b => b.Patient)
                .WithMany(p => p.Bills)
                .HasForeignKey(b => b.PatientId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // PATIENT -> REPORTS
            // Changed from Cascade to Restrict
            // Medical reports must not be auto-deleted
            // =====================================================

            modelBuilder.Entity<Report>()
                .HasOne(r => r.Patient)
                .WithMany(p => p.Reports)
                .HasForeignKey(r => r.PatientId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // BILL -> PAYMENTS
            // Explicit configuration (was convention only)
            // Restrict to protect financial records
            // =====================================================

            modelBuilder.Entity<Payment>()
                .HasOne(p => p.Bill)
                .WithMany(b => b.Payments)
                .HasForeignKey(p => p.BillId)
                .OnDelete(DeleteBehavior.Restrict);


            // =====================================================
            // DECIMAL PRECISION
            // =====================================================

            modelBuilder.Entity<Bill>()
                .Property(b => b.TotalAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Payment>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Doctor>()
                .Property(d => d.Salary)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Nurse>()
                .Property(n => n.Salary)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Medicine>()
                .Property(m => m.Price)
                .HasPrecision(18, 2);


            // =====================================================
            // UNIQUE INDEXES & MAX LENGTHS
            // =====================================================

            modelBuilder.Entity<User>()
                .Property(u => u.Email)
                .HasMaxLength(255);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Role>()
                .Property(r => r.RoleName)
                .HasMaxLength(255);

            modelBuilder.Entity<Role>()
                .HasIndex(r => r.RoleName)
                .IsUnique();

            modelBuilder.Entity<Permission>()
                .Property(p => p.PermissionName)
                .HasMaxLength(255);

            modelBuilder.Entity<Permission>()
                .HasIndex(p => p.PermissionName)
                .IsUnique();

            modelBuilder.Entity<Room>()
                .Property(r => r.RoomNumber)
                .HasMaxLength(255);

            modelBuilder.Entity<Room>()
                .HasIndex(r => r.RoomNumber)
                .IsUnique()
                .HasFilter("[RoomNumber] IS NOT NULL");
        }
    }
}