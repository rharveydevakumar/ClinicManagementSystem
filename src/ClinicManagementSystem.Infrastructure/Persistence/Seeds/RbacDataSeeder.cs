using ClinicManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ClinicManagementSystem.Infrastructure.Persistence.Seeds;

public static class RbacDataSeeder
{
    // Pre-defined Role IDs for consistency
    public static readonly Guid SuperAdminRoleId = new Guid("00000000-0000-0000-0000-000000000001");
    public static readonly Guid TenantAdminRoleId = new Guid("00000000-0000-0000-0000-000000000002");
    public static readonly Guid DoctorRoleId = new Guid("00000000-0000-0000-0000-000000000003");
    public static readonly Guid NurseRoleId = new Guid("00000000-0000-0000-0000-000000000004");
    public static readonly Guid ReceptionistRoleId = new Guid("00000000-0000-0000-0000-000000000005");
    public static readonly Guid PharmacistRoleId = new Guid("00000000-0000-0000-0000-000000000006");
    public static readonly Guid LabTechnicianRoleId = new Guid("00000000-0000-0000-0000-000000000007");

    public static async Task SeedAsync(ApplicationDbContext context)
    {
        await SeedPermissionsAsync(context);
        await SeedSystemRolesAsync(context);
        await SeedRolePermissionsAsync(context);
    }

    private static async Task SeedPermissionsAsync(ApplicationDbContext context)
    {
        if (await context.Permissions.AnyAsync())
            return; // Already seeded

        var permissions = new List<Permission>
        {
            // Tenant Management (SuperAdmin only)
            new() { PermissionId = Guid.NewGuid(), Module = "Tenants", PermissionKey = "tenants.view", DisplayName = "View Tenants", Category = "Read", Description = "View list of all tenants" },
            new() { PermissionId = Guid.NewGuid(), Module = "Tenants", PermissionKey = "tenants.create", DisplayName = "Create Tenant", Category = "Create", Description = "Create new tenants" },
            new() { PermissionId = Guid.NewGuid(), Module = "Tenants", PermissionKey = "tenants.update", DisplayName = "Update Tenant", Category = "Update", Description = "Update tenant information" },
            new() { PermissionId = Guid.NewGuid(), Module = "Tenants", PermissionKey = "tenants.delete", DisplayName = "Delete Tenant", Category = "Delete", Description = "Delete tenants" },
            new() { PermissionId = Guid.NewGuid(), Module = "Tenants", PermissionKey = "tenants.manage_subscription", DisplayName = "Manage Subscriptions", Category = "Manage", Description = "Manage tenant subscriptions" },

            // Role Management (Admin)
            new() { PermissionId = Guid.NewGuid(), Module = "Roles", PermissionKey = "roles.view", DisplayName = "View Roles", Category = "Read", Description = "View roles in tenant" },
            new() { PermissionId = Guid.NewGuid(), Module = "Roles", PermissionKey = "roles.create", DisplayName = "Create Role", Category = "Create", Description = "Create custom roles" },
            new() { PermissionId = Guid.NewGuid(), Module = "Roles", PermissionKey = "roles.update", DisplayName = "Update Role", Category = "Update", Description = "Update role permissions" },
            new() { PermissionId = Guid.NewGuid(), Module = "Roles", PermissionKey = "roles.delete", DisplayName = "Delete Role", Category = "Delete", Description = "Delete custom roles" },

            // User Management
            new() { PermissionId = Guid.NewGuid(), Module = "Users", PermissionKey = "users.view", DisplayName = "View Users", Category = "Read", Description = "View users in tenant" },
            new() { PermissionId = Guid.NewGuid(), Module = "Users", PermissionKey = "users.create", DisplayName = "Create User", Category = "Create", Description = "Create new users" },
            new() { PermissionId = Guid.NewGuid(), Module = "Users", PermissionKey = "users.update", DisplayName = "Update User", Category = "Update", Description = "Update user information" },
            new() { PermissionId = Guid.NewGuid(), Module = "Users", PermissionKey = "users.delete", DisplayName = "Delete User", Category = "Delete", Description = "Delete users" },
            new() { PermissionId = Guid.NewGuid(), Module = "Users", PermissionKey = "users.assign_role", DisplayName = "Assign Roles", Category = "Manage", Description = "Assign roles to users" },

            // Patient Management
            new() { PermissionId = Guid.NewGuid(), Module = "Patients", PermissionKey = "patients.view", DisplayName = "View Patients", Category = "Read", Description = "View patient list" },
            new() { PermissionId = Guid.NewGuid(), Module = "Patients", PermissionKey = "patients.view_details", DisplayName = "View Patient Details", Category = "Read", Description = "View full patient details" },
            new() { PermissionId = Guid.NewGuid(), Module = "Patients", PermissionKey = "patients.create", DisplayName = "Register Patient", Category = "Create", Description = "Register new patients" },
            new() { PermissionId = Guid.NewGuid(), Module = "Patients", PermissionKey = "patients.update", DisplayName = "Update Patient", Category = "Update", Description = "Update patient information" },
            new() { PermissionId = Guid.NewGuid(), Module = "Patients", PermissionKey = "patients.delete", DisplayName = "Delete Patient", Category = "Delete", Description = "Delete patient records" },

            // Appointment Management
            new() { PermissionId = Guid.NewGuid(), Module = "Appointments", PermissionKey = "appointments.view", DisplayName = "View Appointments", Category = "Read", Description = "View appointments" },
            new() { PermissionId = Guid.NewGuid(), Module = "Appointments", PermissionKey = "appointments.create", DisplayName = "Book Appointment", Category = "Create", Description = "Book new appointments" },
            new() { PermissionId = Guid.NewGuid(), Module = "Appointments", PermissionKey = "appointments.update", DisplayName = "Update Appointment", Category = "Update", Description = "Update appointment details" },
            new() { PermissionId = Guid.NewGuid(), Module = "Appointments", PermissionKey = "appointments.cancel", DisplayName = "Cancel Appointment", Category = "Delete", Description = "Cancel appointments" },
            new() { PermissionId = Guid.NewGuid(), Module = "Appointments", PermissionKey = "appointments.checkin", DisplayName = "Check-in Patient", Category = "Manage", Description = "Mark patient as checked-in" },

            // Consultation/EMR
            new() { PermissionId = Guid.NewGuid(), Module = "Consultations", PermissionKey = "consultations.view", DisplayName = "View Consultations", Category = "Read", Description = "View consultation records" },
            new() { PermissionId = Guid.NewGuid(), Module = "Consultations", PermissionKey = "consultations.create", DisplayName = "Create Consultation", Category = "Create", Description = "Create consultation records" },
            new() { PermissionId = Guid.NewGuid(), Module = "Consultations", PermissionKey = "consultations.update", DisplayName = "Update Consultation", Category = "Update", Description = "Update consultation records" },
            new() { PermissionId = Guid.NewGuid(), Module = "Consultations", PermissionKey = "consultations.view_all", DisplayName = "View All Consultations", Category = "Read", Description = "View all consultations (not just own)" },

            // Prescription Management
            new() { PermissionId = Guid.NewGuid(), Module = "Prescriptions", PermissionKey = "prescriptions.view", DisplayName = "View Prescriptions", Category = "Read", Description = "View prescriptions" },
            new() { PermissionId = Guid.NewGuid(), Module = "Prescriptions", PermissionKey = "prescriptions.create", DisplayName = "Create Prescription", Category = "Create", Description = "Create prescriptions" },
            new() { PermissionId = Guid.NewGuid(), Module = "Prescriptions", PermissionKey = "prescriptions.update", DisplayName = "Update Prescription", Category = "Update", Description = "Update prescriptions" },
            new() { PermissionId = Guid.NewGuid(), Module = "Prescriptions", PermissionKey = "prescriptions.dispense", DisplayName = "Dispense Medicine", Category = "Manage", Description = "Dispense prescribed medicines" },

            // Billing & Payments
            new() { PermissionId = Guid.NewGuid(), Module = "Billing", PermissionKey = "billing.view", DisplayName = "View Invoices", Category = "Read", Description = "View invoices" },
            new() { PermissionId = Guid.NewGuid(), Module = "Billing", PermissionKey = "billing.create", DisplayName = "Create Invoice", Category = "Create", Description = "Create invoices" },
            new() { PermissionId = Guid.NewGuid(), Module = "Billing", PermissionKey = "billing.update", DisplayName = "Update Invoice", Category = "Update", Description = "Update invoice details" },
            new() { PermissionId = Guid.NewGuid(), Module = "Billing", PermissionKey = "billing.delete", DisplayName = "Delete Invoice", Category = "Delete", Description = "Delete invoices" },
            new() { PermissionId = Guid.NewGuid(), Module = "Billing", PermissionKey = "payments.receive", DisplayName = "Receive Payment", Category = "Create", Description = "Record payments" },
            new() { PermissionId = Guid.NewGuid(), Module = "Billing", PermissionKey = "payments.refund", DisplayName = "Process Refund", Category = "Create", Description = "Process refunds" },

            // Reports & Analytics
            new() { PermissionId = Guid.NewGuid(), Module = "Reports", PermissionKey = "reports.view_dashboard", DisplayName = "View Dashboard", Category = "Read", Description = "View main dashboard" },
            new() { PermissionId = Guid.NewGuid(), Module = "Reports", PermissionKey = "reports.financial", DisplayName = "Financial Reports", Category = "Read", Description = "View financial reports" },
            new() { PermissionId = Guid.NewGuid(), Module = "Reports", PermissionKey = "reports.clinical", DisplayName = "Clinical Reports", Category = "Read", Description = "View clinical reports" },
            new() { PermissionId = Guid.NewGuid(), Module = "Reports", PermissionKey = "reports.export", DisplayName = "Export Reports", Category = "Manage", Description = "Export reports to PDF/Excel" },

            // Doctor Management
            new() { PermissionId = Guid.NewGuid(), Module = "Doctors", PermissionKey = "doctors.view", DisplayName = "View Doctors", Category = "Read", Description = "View doctor list" },
            new() { PermissionId = Guid.NewGuid(), Module = "Doctors", PermissionKey = "doctors.create", DisplayName = "Add Doctor", Category = "Create", Description = "Add new doctors" },
            new() { PermissionId = Guid.NewGuid(), Module = "Doctors", PermissionKey = "doctors.update", DisplayName = "Update Doctor", Category = "Update", Description = "Update doctor information" },
            new() { PermissionId = Guid.NewGuid(), Module = "Doctors", PermissionKey = "doctors.manage_schedule", DisplayName = "Manage Schedule", Category = "Manage", Description = "Manage doctor schedules" },

            // Staff Attendance
            new() { PermissionId = Guid.NewGuid(), Module = "Attendance", PermissionKey = "attendance.view", DisplayName = "View Attendance", Category = "Read", Description = "View staff attendance" },
            new() { PermissionId = Guid.NewGuid(), Module = "Attendance", PermissionKey = "attendance.mark", DisplayName = "Mark Attendance", Category = "Create", Description = "Mark attendance" },
            new() { PermissionId = Guid.NewGuid(), Module = "Attendance", PermissionKey = "attendance.manage", DisplayName = "Manage Attendance", Category = "Manage", Description = "Manage staff attendance records" },

            // Settings
            new() { PermissionId = Guid.NewGuid(), Module = "Settings", PermissionKey = "settings.view", DisplayName = "View Settings", Category = "Read", Description = "View system settings" },
            new() { PermissionId = Guid.NewGuid(), Module = "Settings", PermissionKey = "settings.update", DisplayName = "Update Settings", Category = "Update", Description = "Update system settings" },

            // Audit Logs
            new() { PermissionId = Guid.NewGuid(), Module = "Audit", PermissionKey = "audit.view", DisplayName = "View Audit Logs", Category = "Read", Description = "View audit logs" },
        };

        await context.Permissions.AddRangeAsync(permissions);
        await context.SaveChangesAsync();
    }

    private static async Task SeedSystemRolesAsync(ApplicationDbContext context)
    {
        if (await context.Roles.AnyAsync())
            return; // Already seeded

        var roles = new List<Role>
        {
            // SuperAdmin - Global role, can manage all tenants
            new()
            {
                RoleId = SuperAdminRoleId,
                TenantId = null, // NULL for global roles
                RoleName = "SuperAdmin",
                Description = "Global administrator with access to all tenants",
                IsSuperAdmin = true,
                IsSystemRole = true,
                IsActive = true
            },

            // System roles for tenant (these will be template, actual instances created per tenant)
            new()
            {
                RoleId = TenantAdminRoleId,
                TenantId = null, // Template role
                RoleName = "Admin",
                Description = "Tenant administrator with full access to their clinic",
                IsSuperAdmin = false,
                IsSystemRole = true,
                IsActive = true
            },
            new()
            {
                RoleId = DoctorRoleId,
                TenantId = null,
                RoleName = "Doctor",
                Description = "Medical doctor with clinical privileges",
                IsSuperAdmin = false,
                IsSystemRole = true,
                IsActive = true
            },
            new()
            {
                RoleId = NurseRoleId,
                TenantId = null,
                RoleName = "Nurse",
                Description = "Nursing staff with patient care privileges",
                IsSuperAdmin = false,
                IsSystemRole = true,
                IsActive = true
            },
            new()
            {
                RoleId = ReceptionistRoleId,
                TenantId = null,
                RoleName = "Receptionist",
                Description = "Front desk staff for patient registration and appointments",
                IsSuperAdmin = false,
                IsSystemRole = true,
                IsActive = true
            },
            new()
            {
                RoleId = PharmacistRoleId,
                TenantId = null,
                RoleName = "Pharmacist",
                Description = "Pharmacy staff for medicine dispensing",
                IsSuperAdmin = false,
                IsSystemRole = true,
                IsActive = true
            },
            new()
            {
                RoleId = LabTechnicianRoleId,
                TenantId = null,
                RoleName = "Lab Technician",
                Description = "Laboratory staff for test management",
                IsSuperAdmin = false,
                IsSystemRole = true,
                IsActive = true
            }
        };

        await context.Roles.AddRangeAsync(roles);
        await context.SaveChangesAsync();
    }

    private static async Task SeedRolePermissionsAsync(ApplicationDbContext context)
    {
        if (await context.RolePermissions.AnyAsync())
            return; // Already seeded

        var permissions = await context.Permissions.ToDictionaryAsync(p => p.PermissionKey, p => p.PermissionId);
        var rolePermissions = new List<RolePermission>();

        // SuperAdmin gets ALL permissions
        foreach (var permissionId in permissions.Values)
        {
            rolePermissions.Add(new RolePermission
            {
                RoleId = SuperAdminRoleId,
                PermissionId = permissionId,
                AssignedAt = DateTime.UtcNow
            });
        }

        // Tenant Admin - All permissions except tenant management
        var adminPermissions = permissions.Where(p => !p.Key.StartsWith("tenants.")).Select(p => p.Value);
        foreach (var permissionId in adminPermissions)
        {
            rolePermissions.Add(new RolePermission
            {
                RoleId = TenantAdminRoleId,
                PermissionId = permissionId,
                AssignedAt = DateTime.UtcNow
            });
        }

        // Doctor - Clinical focus
        var doctorPermissionKeys = new[]
        {
            "patients.view", "patients.view_details", "patients.create", "patients.update",
            "appointments.view", "appointments.create", "appointments.update", "appointments.checkin",
            "consultations.view", "consultations.create", "consultations.update", "consultations.view_all",
            "prescriptions.view", "prescriptions.create", "prescriptions.update",
            "billing.view",
            "reports.view_dashboard", "reports.clinical",
            "doctors.view", "doctors.manage_schedule"
        };
        AddPermissionsToRole(rolePermissions, DoctorRoleId, permissions, doctorPermissionKeys);

        // Nurse - Patient care support
        var nursePermissionKeys = new[]
        {
            "patients.view", "patients.view_details", "patients.create", "patients.update",
            "appointments.view", "appointments.checkin",
            "consultations.view",
            "prescriptions.view",
            "reports.view_dashboard"
        };
        AddPermissionsToRole(rolePermissions, NurseRoleId, permissions, nursePermissionKeys);

        // Receptionist - Front desk operations
        var receptionistPermissionKeys = new[]
        {
            "patients.view", "patients.create", "patients.update",
            "appointments.view", "appointments.create", "appointments.update", "appointments.cancel", "appointments.checkin",
            "billing.view", "billing.create", "payments.receive",
            "reports.view_dashboard"
        };
        AddPermissionsToRole(rolePermissions, ReceptionistRoleId, permissions, receptionistPermissionKeys);

        // Pharmacist - Medication management
        var pharmacistPermissionKeys = new[]
        {
            "patients.view",
            "prescriptions.view", "prescriptions.dispense",
            "reports.view_dashboard"
        };
        AddPermissionsToRole(rolePermissions, PharmacistRoleId, permissions, pharmacistPermissionKeys);

        // Lab Technician - Laboratory operations
        var labTechPermissionKeys = new[]
        {
            "patients.view",
            "consultations.view",
            "reports.view_dashboard"
        };
        AddPermissionsToRole(rolePermissions, LabTechnicianRoleId, permissions, labTechPermissionKeys);

        await context.RolePermissions.AddRangeAsync(rolePermissions);
        await context.SaveChangesAsync();
    }

    private static void AddPermissionsToRole(
        List<RolePermission> rolePermissions,
        Guid roleId,
        Dictionary<string, Guid> permissions,
        string[] permissionKeys)
    {
        foreach (var key in permissionKeys)
        {
            if (permissions.TryGetValue(key, out var permissionId))
            {
                rolePermissions.Add(new RolePermission
                {
                    RoleId = roleId,
                    PermissionId = permissionId,
                    AssignedAt = DateTime.UtcNow
                });
            }
        }
    }

    /// <summary>
    /// Creates tenant-specific instances of system roles when a new tenant is created
    /// </summary>
    public static async Task CreateTenantRolesAsync(ApplicationDbContext context, Guid tenantId)
    {
        var systemRoleIds = new[] { TenantAdminRoleId, DoctorRoleId, NurseRoleId, ReceptionistRoleId, PharmacistRoleId, LabTechnicianRoleId };
        var systemRoles = await context.Roles
            .Where(r => systemRoleIds.Contains(r.RoleId))
            .Include(r => r.RolePermissions)
            .ToListAsync();

        var tenantRoles = new List<Role>();
        var tenantRolePermissions = new List<RolePermission>();

        foreach (var systemRole in systemRoles)
        {
            var newRoleId = Guid.NewGuid();
            var tenantRole = new Role
            {
                RoleId = newRoleId,
                TenantId = tenantId,
                RoleName = systemRole.RoleName,
                Description = systemRole.Description,
                IsSuperAdmin = false,
                IsSystemRole = true,
                IsActive = true
            };

            tenantRoles.Add(tenantRole);

            // Copy permissions
            foreach (var rp in systemRole.RolePermissions)
            {
                tenantRolePermissions.Add(new RolePermission
                {
                    RoleId = newRoleId,
                    PermissionId = rp.PermissionId,
                    AssignedAt = DateTime.UtcNow
                });
            }
        }

        await context.Roles.AddRangeAsync(tenantRoles);
        await context.RolePermissions.AddRangeAsync(tenantRolePermissions);
        await context.SaveChangesAsync();
    }
}
