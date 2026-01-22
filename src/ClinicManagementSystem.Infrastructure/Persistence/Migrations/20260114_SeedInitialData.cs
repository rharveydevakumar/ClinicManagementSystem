using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ClinicManagementSystem.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed Tenants
            migrationBuilder.InsertData(
                table: "Tenants",
                columns: new[] { "TenantId", "TenantName", "RegistrationNumber", "ContactEmail", "ContactPhone", "Address", "SubscriptionTier", "IsActive", "CreatedAt" },
                values: new object[] 
                { 
                    new Guid("10000000-0000-0000-0000-000000000001"), 
                    "City Medical Center",
                    "HOSP-2024-001",
                    "info@citymedical.com",
                    "+1-555-0010",
                    "123 Healthcare Ave, Medical City, MC 12345",
                    "Premium",
                    true,
                    DateTime.UtcNow
                });

            // Seed Permissions (RBAC)
            var permissionIds = new Dictionary<string, Guid>
            {
                // Tenant Management
                { "tenants.view", Guid.NewGuid() },
                { "tenants.create", Guid.NewGuid() },
                { "tenants.update", Guid.NewGuid() },
                { "tenants.delete", Guid.NewGuid() },
                { "tenants.manage_subscription", Guid.NewGuid() },

                // Role Management
                { "roles.view", Guid.NewGuid() },
                { "roles.create", Guid.NewGuid() },
                { "roles.update", Guid.NewGuid() },
                { "roles.delete", Guid.NewGuid() },

                // User Management
                { "users.view", Guid.NewGuid() },
                { "users.create", Guid.NewGuid() },
                { "users.update", Guid.NewGuid() },
                { "users.delete", Guid.NewGuid() },
                { "users.assign_role", Guid.NewGuid() },

                // Patient Management
                { "patients.view", Guid.NewGuid() },
                { "patients.view_details", Guid.NewGuid() },
                { "patients.create", Guid.NewGuid() },
                { "patients.update", Guid.NewGuid() },
                { "patients.delete", Guid.NewGuid() },

                // Appointment Management
                { "appointments.view", Guid.NewGuid() },
                { "appointments.create", Guid.NewGuid() },
                { "appointments.update", Guid.NewGuid() },
                { "appointments.cancel", Guid.NewGuid() },
                { "appointments.checkin", Guid.NewGuid() },

                // Consultation/EMR
                { "consultations.view", Guid.NewGuid() },
                { "consultations.create", Guid.NewGuid() },
                { "consultations.update", Guid.NewGuid() },
                { "consultations.view_all", Guid.NewGuid() },

                // Prescription Management
                { "prescriptions.view", Guid.NewGuid() },
                { "prescriptions.create", Guid.NewGuid() },
                { "prescriptions.update", Guid.NewGuid() },
                { "prescriptions.dispense", Guid.NewGuid() },

                // Billing & Payments
                { "billing.view", Guid.NewGuid() },
                { "billing.create", Guid.NewGuid() },
                { "billing.update", Guid.NewGuid() },
                { "billing.delete", Guid.NewGuid() },
                { "payments.receive", Guid.NewGuid() },
                { "payments.refund", Guid.NewGuid() },

                // Reports & Analytics
                { "reports.view_dashboard", Guid.NewGuid() },
                { "reports.financial", Guid.NewGuid() },
                { "reports.clinical", Guid.NewGuid() },
                { "reports.export", Guid.NewGuid() },

                // Doctor Management
                { "doctors.view", Guid.NewGuid() },
                { "doctors.create", Guid.NewGuid() },
                { "doctors.update", Guid.NewGuid() },
                { "doctors.manage_schedule", Guid.NewGuid() },

                // Staff Attendance
                { "attendance.view", Guid.NewGuid() },
                { "attendance.mark", Guid.NewGuid() },
                { "attendance.manage", Guid.NewGuid() },

                // Settings
                { "settings.view", Guid.NewGuid() },
                { "settings.update", Guid.NewGuid() },

                // Audit Logs
                { "audit.view", Guid.NewGuid() }
            };

            // Insert permissions
            foreach (var perm in permissionIds)
            {
                migrationBuilder.InsertData(
                    table: "Permissions",
                    columns: new[] { "PermissionId", "Module", "PermissionKey", "DisplayName", "Category", "Description" },
                    values: new object[] 
                    { 
                        perm.Value,
                        perm.Key.Split('.')[0].ToUpper(),
                        perm.Key,
                        perm.Key.Replace('.', ' ').ToUpper(),
                        "Read",
                        "Permission for " + perm.Key
                    });
            }

            // Seed System Roles (template roles)
            var superAdminRoleId = new Guid("00000000-0000-0000-0000-000000000001");
            var tenantAdminRoleId = new Guid("00000000-0000-0000-0000-000000000002");
            var doctorRoleId = new Guid("00000000-0000-0000-0000-000000000003");
            var nurseRoleId = new Guid("00000000-0000-0000-0000-000000000004");
            var receptionistRoleId = new Guid("00000000-0000-0000-0000-000000000005");
            var pharmacistRoleId = new Guid("00000000-0000-0000-0000-000000000006");

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleId", "TenantId", "RoleName", "Description", "IsSuperAdmin", "IsSystemRole", "IsActive" },
                values: new object[,]
                {
                    { superAdminRoleId, DBNull.Value, "SuperAdmin", "Global administrator with access to all tenants", true, true, true },
                    { tenantAdminRoleId, DBNull.Value, "Admin", "Tenant administrator with full access to their clinic", false, true, true },
                    { doctorRoleId, DBNull.Value, "Doctor", "Medical doctor with clinical privileges", false, true, true },
                    { nurseRoleId, DBNull.Value, "Nurse", "Nursing staff with patient care privileges", false, true, true },
                    { receptionistRoleId, DBNull.Value, "Receptionist", "Front desk staff for patient registration and appointments", false, true, true },
                    { pharmacistRoleId, DBNull.Value, "Pharmacist", "Pharmacy staff for medicine dispensing", false, true, true }
                });

            // Seed Tenant-Specific Roles (created from system roles for the test tenant)
            var tenantId = new Guid("10000000-0000-0000-0000-000000000001");
            
            var tenantAdminRoleIdInstance = Guid.NewGuid();
            var tenantDoctorRoleId = Guid.NewGuid();
            var tenantNurseRoleId = Guid.NewGuid();
            var tenantReceptionistRoleId = Guid.NewGuid();
            var tenantPharmacistRoleId = Guid.NewGuid();

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "RoleId", "TenantId", "RoleName", "Description", "IsSuperAdmin", "IsSystemRole", "IsActive" },
                values: new object[,]
                {
                    { tenantAdminRoleIdInstance, tenantId, "Admin", "Tenant administrator with full access to their clinic", false, true, true },
                    { tenantDoctorRoleId, tenantId, "Doctor", "Medical doctor with clinical privileges", false, true, true },
                    { tenantNurseRoleId, tenantId, "Nurse", "Nursing staff with patient care privileges", false, true, true },
                    { tenantReceptionistRoleId, tenantId, "Receptionist", "Front desk staff for patient registration and appointments", false, true, true },
                    { tenantPharmacistRoleId, tenantId, "Pharmacist", "Pharmacy staff for medicine dispensing", false, true, true }
                });

            // Assign all permissions to SuperAdmin
            foreach (var perm in permissionIds.Values)
            {
                migrationBuilder.InsertData(
                    table: "RolePermissions",
                    columns: new[] { "RoleId", "PermissionId", "AssignedAt" },
                    values: new object[] { superAdminRoleId, perm, DateTime.UtcNow });
            }

            // Assign all permissions except tenant management to Tenant Admin (system role)
            var nonTenantPermissions = permissionIds.Where(p => !p.Key.StartsWith("tenants.")).Select(p => p.Value).ToList();
            foreach (var perm in nonTenantPermissions)
            {
                migrationBuilder.InsertData(
                    table: "RolePermissions",
                    columns: new[] { "RoleId", "PermissionId", "AssignedAt" },
                    values: new object[] { tenantAdminRoleId, perm, DateTime.UtcNow });
            }

            // Also assign to tenant-specific Admin role
            foreach (var perm in nonTenantPermissions)
            {
                migrationBuilder.InsertData(
                    table: "RolePermissions",
                    columns: new[] { "RoleId", "PermissionId", "AssignedAt" },
                    values: new object[] { tenantAdminRoleIdInstance, perm, DateTime.UtcNow });
            }
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Remove seeded data in reverse order (not typically needed, but good practice)
            // For this seeding migration, we'll just remove the key data
            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "RoleId",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"));
            
            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "RoleId",
                keyValue: new Guid("00000000-0000-0000-0000-000000000001"));
            
            migrationBuilder.DeleteData(
                table: "Tenants",
                keyColumn: "TenantId",
                keyValue: new Guid("10000000-0000-0000-0000-000000000001"));
        }
    }
}
