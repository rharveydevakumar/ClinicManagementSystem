# Database Schema Design - Clinic Management System (SaaS)

## Overview
Multi-tenant SaaS architecture using **Row-Level Security (RLS)** strategy for tenant isolation.
Database: **PostgreSQL** (AWS RDS)

---

## 1. Multi-Tenant & Authentication

### Tenants (Clinic Organizations)
```sql
CREATE TABLE Tenants (
    TenantId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantCode VARCHAR(50) UNIQUE NOT NULL, -- e.g., "apollo-clinic-chennai"
    ClinicName VARCHAR(200) NOT NULL,
    ClinicType VARCHAR(50), -- 'SingleDoctor', 'MultiDoctor', 'Hospital'

    -- Contact Info
    Email VARCHAR(100),
    Phone VARCHAR(20),
    Address TEXT,
    City VARCHAR(100),
    State VARCHAR(100),
    Country VARCHAR(100),
    PinCode VARCHAR(10),

    -- Subscription
    SubscriptionPlan VARCHAR(50), -- 'Trial', 'Basic', 'Professional', 'Enterprise'
    SubscriptionStatus VARCHAR(20) DEFAULT 'Active', -- 'Active', 'Suspended', 'Cancelled'
    SubscriptionStartDate TIMESTAMP,
    SubscriptionEndDate TIMESTAMP,
    MaxUsers INT DEFAULT 5,
    MaxPatientsPerMonth INT DEFAULT 500,

    -- Settings (JSONB for flexibility)
    Settings JSONB, -- timezone, currency, language, etc.

    -- Audit
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID,
    UpdatedBy UUID
);

CREATE INDEX idx_tenants_code ON Tenants(TenantCode);
CREATE INDEX idx_tenants_status ON Tenants(SubscriptionStatus, IsActive);
```

### Users (Staff/Doctors/Admins)
```sql
CREATE TABLE Users (
    UserId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    -- Auth
    Email VARCHAR(100) UNIQUE NOT NULL,
    PasswordHash VARCHAR(500) NOT NULL,
    Salt VARCHAR(100),

    -- Profile
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100),
    FullName VARCHAR(200) GENERATED ALWAYS AS (FirstName || ' ' || COALESCE(LastName, '')) STORED,
    Phone VARCHAR(20),
    Gender VARCHAR(10), -- 'Male', 'Female', 'Other'
    DateOfBirth DATE,
    ProfilePictureUrl VARCHAR(500),

    -- Role
    Role VARCHAR(50) NOT NULL, -- 'Admin', 'Doctor', 'Nurse', 'Receptionist', 'Pharmacist', 'LabTechnician'

    -- Status
    IsActive BOOLEAN DEFAULT TRUE,
    IsEmailVerified BOOLEAN DEFAULT FALSE,
    LastLoginAt TIMESTAMP,
    FailedLoginAttempts INT DEFAULT 0,
    LockedUntil TIMESTAMP,

    -- Audit
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID,
    UpdatedBy UUID,

    CONSTRAINT fk_users_tenant FOREIGN KEY (TenantId) REFERENCES Tenants(TenantId)
);

CREATE INDEX idx_users_tenant ON Users(TenantId);
CREATE INDEX idx_users_email ON Users(Email);
CREATE INDEX idx_users_role ON Users(TenantId, Role);
```

### RefreshTokens (JWT Token Management)
```sql
CREATE TABLE RefreshTokens (
    TokenId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    UserId UUID NOT NULL REFERENCES Users(UserId) ON DELETE CASCADE,
    Token VARCHAR(500) NOT NULL,
    ExpiresAt TIMESTAMP NOT NULL,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedByIp VARCHAR(50),
    RevokedAt TIMESTAMP,
    RevokedByIp VARCHAR(50),
    ReplacedByToken VARCHAR(500),

    IsExpired BOOLEAN GENERATED ALWAYS AS (ExpiresAt < CURRENT_TIMESTAMP) STORED,
    IsActive BOOLEAN GENERATED ALWAYS AS (RevokedAt IS NULL AND ExpiresAt > CURRENT_TIMESTAMP) STORED
);

CREATE INDEX idx_refresh_tokens_user ON RefreshTokens(UserId);
CREATE INDEX idx_refresh_tokens_token ON RefreshTokens(Token);
```

---

## 2. Doctor & Staff Management

### Doctors (Extended User Profile)
```sql
CREATE TABLE Doctors (
    DoctorId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,
    UserId UUID NOT NULL REFERENCES Users(UserId) ON DELETE CASCADE,

    -- Professional Info
    Specialization VARCHAR(100), -- 'Cardiology', 'Dermatology', etc.
    Qualification VARCHAR(200), -- 'MBBS, MD'
    RegistrationNumber VARCHAR(100), -- Medical council registration
    Experience INT, -- Years of experience

    -- Consultation
    ConsultationFee DECIMAL(10,2) DEFAULT 0,
    FollowUpFee DECIMAL(10,2) DEFAULT 0,
    ConsultationDuration INT DEFAULT 15, -- Minutes

    -- Availability
    IsAvailableForAppointments BOOLEAN DEFAULT TRUE,

    -- Stats (for quick access)
    TotalConsultations INT DEFAULT 0,
    AverageRating DECIMAL(3,2),

    -- Audit
    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID,
    UpdatedBy UUID
);

CREATE INDEX idx_doctors_tenant ON Doctors(TenantId);
CREATE INDEX idx_doctors_user ON Doctors(UserId);
CREATE INDEX idx_doctors_specialization ON Doctors(TenantId, Specialization);
```

### DoctorSchedules (Weekly Schedule Template)
```sql
CREATE TABLE DoctorSchedules (
    ScheduleId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,
    DoctorId UUID NOT NULL REFERENCES Doctors(DoctorId) ON DELETE CASCADE,

    DayOfWeek INT NOT NULL, -- 0=Sunday, 1=Monday, ..., 6=Saturday
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    SlotDuration INT DEFAULT 15, -- Minutes
    MaxPatientsPerSlot INT DEFAULT 1,

    IsActive BOOLEAN DEFAULT TRUE,
    EffectiveFrom DATE,
    EffectiveTo DATE,

    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT check_time_range CHECK (EndTime > StartTime)
);

CREATE INDEX idx_doctor_schedules_doctor ON DoctorSchedules(DoctorId, DayOfWeek);
```

### DoctorLeaves (Doctor Unavailability)
```sql
CREATE TABLE DoctorLeaves (
    LeaveId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,
    DoctorId UUID NOT NULL REFERENCES Doctors(DoctorId) ON DELETE CASCADE,

    LeaveDate DATE NOT NULL,
    StartTime TIME,
    EndTime TIME,
    Reason VARCHAR(500),
    LeaveType VARCHAR(50), -- 'FullDay', 'PartialDay', 'Emergency'

    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID
);

CREATE INDEX idx_doctor_leaves_doctor_date ON DoctorLeaves(DoctorId, LeaveDate);
```

### StaffAttendance (Biometric Integration)
```sql
CREATE TABLE StaffAttendance (
    AttendanceId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,
    UserId UUID NOT NULL REFERENCES Users(UserId) ON DELETE CASCADE,

    AttendanceDate DATE NOT NULL,
    CheckInTime TIMESTAMP,
    CheckOutTime TIMESTAMP,

    -- Biometric Data
    BiometricDeviceId VARCHAR(100),
    CheckInMethod VARCHAR(20), -- 'Fingerprint', 'FaceRecognition', 'Manual'
    CheckOutMethod VARCHAR(20),

    -- Calculated
    TotalHours DECIMAL(5,2),
    Status VARCHAR(20), -- 'Present', 'Absent', 'HalfDay', 'Leave'

    Notes TEXT,

    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE UNIQUE INDEX idx_staff_attendance_user_date ON StaffAttendance(UserId, AttendanceDate);
CREATE INDEX idx_staff_attendance_tenant_date ON StaffAttendance(TenantId, AttendanceDate);
```

---

## 3. Patient Management

### Patients
```sql
CREATE TABLE Patients (
    PatientId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    -- Unique ID (Clinic-specific)
    PatientNumber VARCHAR(50) NOT NULL, -- Auto-generated: PT-20260107-001

    -- Personal Info
    FirstName VARCHAR(100) NOT NULL,
    LastName VARCHAR(100),
    FullName VARCHAR(200) GENERATED ALWAYS AS (FirstName || ' ' || COALESCE(LastName, '')) STORED,
    Gender VARCHAR(10),
    DateOfBirth DATE,
    Age INT,
    BloodGroup VARCHAR(5), -- 'A+', 'B+', 'O+', 'AB+', etc.

    -- Contact
    Phone VARCHAR(20) NOT NULL,
    Email VARCHAR(100),
    Address TEXT,
    City VARCHAR(100),
    State VARCHAR(100),
    PinCode VARCHAR(10),

    -- Emergency Contact
    EmergencyContactName VARCHAR(100),
    EmergencyContactPhone VARCHAR(20),
    EmergencyContactRelation VARCHAR(50),

    -- Medical History (JSONB for flexibility)
    Allergies JSONB, -- ['Penicillin', 'Peanuts']
    ChronicConditions JSONB, -- ['Diabetes', 'Hypertension']
    PastSurgeries JSONB,
    FamilyHistory JSONB,

    -- Stats
    TotalVisits INT DEFAULT 0,
    LastVisitDate DATE,

    -- Status
    Status VARCHAR(20) DEFAULT 'Active', -- 'Active', 'Inactive'

    -- Audit
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID,
    UpdatedBy UUID,

    CONSTRAINT unique_patient_number_per_tenant UNIQUE (TenantId, PatientNumber)
);

CREATE INDEX idx_patients_tenant ON Patients(TenantId);
CREATE INDEX idx_patients_phone ON Patients(TenantId, Phone);
CREATE INDEX idx_patients_number ON Patients(TenantId, PatientNumber);
CREATE INDEX idx_patients_name ON Patients(TenantId, FullName);
```

---

## 4. Appointment Management

### Appointments
```sql
CREATE TABLE Appointments (
    AppointmentId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    AppointmentNumber VARCHAR(50) NOT NULL, -- APT-20260107-001

    PatientId UUID NOT NULL REFERENCES Patients(PatientId) ON DELETE CASCADE,
    DoctorId UUID NOT NULL REFERENCES Doctors(DoctorId) ON DELETE CASCADE,

    -- Schedule
    AppointmentDate DATE NOT NULL,
    SlotStartTime TIME NOT NULL,
    SlotEndTime TIME NOT NULL,

    -- Type
    AppointmentType VARCHAR(50) DEFAULT 'Regular', -- 'Regular', 'FollowUp', 'WalkIn', 'Emergency'
    VisitType VARCHAR(50), -- 'FirstVisit', 'FollowUp'

    -- Status
    Status VARCHAR(50) DEFAULT 'Booked', -- 'Booked', 'CheckedIn', 'InConsultation', 'Completed', 'Cancelled', 'NoShow'

    -- Timing
    CheckInTime TIMESTAMP,
    ConsultationStartTime TIMESTAMP,
    ConsultationEndTime TIMESTAMP,

    -- Details
    ChiefComplaint TEXT,
    Notes TEXT,
    CancellationReason TEXT,

    -- Audit
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID,
    UpdatedBy UUID,
    CancelledAt TIMESTAMP,
    CancelledBy UUID,

    CONSTRAINT unique_appointment_number_per_tenant UNIQUE (TenantId, AppointmentNumber)
);

CREATE INDEX idx_appointments_tenant ON Appointments(TenantId);
CREATE INDEX idx_appointments_patient ON Appointments(PatientId);
CREATE INDEX idx_appointments_doctor_date ON Appointments(DoctorId, AppointmentDate);
CREATE INDEX idx_appointments_status ON Appointments(TenantId, Status, AppointmentDate);
```

---

## 5. Consultation & EMR

### Consultations (Visit Records)
```sql
CREATE TABLE Consultations (
    ConsultationId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    AppointmentId UUID REFERENCES Appointments(AppointmentId) ON DELETE SET NULL,
    PatientId UUID NOT NULL REFERENCES Patients(PatientId) ON DELETE CASCADE,
    DoctorId UUID NOT NULL REFERENCES Doctors(DoctorId) ON DELETE CASCADE,

    ConsultationDate DATE NOT NULL,
    ConsultationTime TIMESTAMP DEFAULT CURRENT_TIMESTAMP,

    -- Clinical Data
    ChiefComplaint TEXT,
    HistoryOfPresentIllness TEXT,

    -- Vitals (JSONB for flexibility)
    Vitals JSONB, -- {"bp": "120/80", "pulse": 72, "temperature": 98.6, "weight": 70, "height": 170, "spo2": 98}

    -- Examination
    PhysicalExamination TEXT,

    -- Diagnosis
    ProvisionalDiagnosis TEXT,
    FinalDiagnosis TEXT,
    DiagnosisCodes JSONB, -- ICD-10 codes: ["E11.9", "I10"]

    -- Treatment
    TreatmentPlan TEXT,
    ClinicalNotes TEXT,

    -- Follow-up
    FollowUpRequired BOOLEAN DEFAULT FALSE,
    FollowUpDate DATE,
    FollowUpInstructions TEXT,

    -- Attachments
    Attachments JSONB, -- [{"fileName": "report.pdf", "url": "s3://...", "type": "LabReport"}]

    -- Status
    Status VARCHAR(20) DEFAULT 'Completed', -- 'InProgress', 'Completed'

    -- Audit
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID,
    UpdatedBy UUID
);

CREATE INDEX idx_consultations_tenant ON Consultations(TenantId);
CREATE INDEX idx_consultations_patient ON Consultations(PatientId, ConsultationDate DESC);
CREATE INDEX idx_consultations_doctor ON Consultations(DoctorId, ConsultationDate DESC);
CREATE INDEX idx_consultations_appointment ON Consultations(AppointmentId);
```

---

## 6. Prescription Management

### DrugMaster (Medicine Database)
```sql
CREATE TABLE DrugMaster (
    DrugId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID REFERENCES Tenants(TenantId) ON DELETE CASCADE, -- NULL for global drugs

    DrugName VARCHAR(200) NOT NULL,
    GenericName VARCHAR(200),
    DrugType VARCHAR(50), -- 'Tablet', 'Capsule', 'Syrup', 'Injection', 'Ointment'
    Strength VARCHAR(50), -- '500mg', '10ml'
    Manufacturer VARCHAR(200),

    -- Usage
    DefaultDosage VARCHAR(100), -- '1-0-1'
    DefaultDuration VARCHAR(50), -- '5 days'
    DefaultInstructions TEXT, -- 'After food'

    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_drug_master_name ON DrugMaster(DrugName);
CREATE INDEX idx_drug_master_tenant ON DrugMaster(TenantId);
```

### Prescriptions
```sql
CREATE TABLE Prescriptions (
    PrescriptionId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    ConsultationId UUID NOT NULL REFERENCES Consultations(ConsultationId) ON DELETE CASCADE,
    PatientId UUID NOT NULL REFERENCES Patients(PatientId) ON DELETE CASCADE,
    DoctorId UUID NOT NULL REFERENCES Doctors(DoctorId) ON DELETE CASCADE,

    PrescriptionNumber VARCHAR(50) NOT NULL, -- RX-20260107-001
    PrescriptionDate DATE NOT NULL,

    -- Additional Instructions
    GeneralInstructions TEXT,
    DietaryAdvice TEXT,

    -- Status
    Status VARCHAR(20) DEFAULT 'Active', -- 'Active', 'Dispensed', 'Cancelled'

    -- Audit
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID,
    UpdatedBy UUID,

    CONSTRAINT unique_prescription_number_per_tenant UNIQUE (TenantId, PrescriptionNumber)
);

CREATE INDEX idx_prescriptions_consultation ON Prescriptions(ConsultationId);
CREATE INDEX idx_prescriptions_patient ON Prescriptions(PatientId);
```

### PrescriptionDetails (Medicine Line Items)
```sql
CREATE TABLE PrescriptionDetails (
    PrescriptionDetailId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    PrescriptionId UUID NOT NULL REFERENCES Prescriptions(PrescriptionId) ON DELETE CASCADE,

    DrugId UUID REFERENCES DrugMaster(DrugId) ON DELETE SET NULL,

    -- Drug Info (denormalized for historical record)
    DrugName VARCHAR(200) NOT NULL,
    Strength VARCHAR(50),

    -- Dosage
    Dosage VARCHAR(100), -- '1-0-1' (Morning-Afternoon-Night)
    Duration VARCHAR(50), -- '5 days', '1 week'
    Frequency VARCHAR(50), -- 'Daily', 'Twice a day', 'As needed'
    Quantity VARCHAR(50), -- '15 tablets'

    -- Instructions
    Instructions TEXT, -- 'After food', 'Before sleep'

    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_prescription_details_prescription ON PrescriptionDetails(PrescriptionId);
```

---

## 7. Billing & Payments

### InvoiceHeaders
```sql
CREATE TABLE InvoiceHeaders (
    InvoiceId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    InvoiceNumber VARCHAR(50) NOT NULL, -- INV-20260107-001
    InvoiceDate DATE NOT NULL,

    PatientId UUID NOT NULL REFERENCES Patients(PatientId) ON DELETE CASCADE,
    ConsultationId UUID REFERENCES Consultations(ConsultationId) ON DELETE SET NULL,

    -- Amounts
    SubTotal DECIMAL(10,2) NOT NULL DEFAULT 0,
    DiscountPercent DECIMAL(5,2) DEFAULT 0,
    DiscountAmount DECIMAL(10,2) DEFAULT 0,
    TaxPercent DECIMAL(5,2) DEFAULT 0,
    TaxAmount DECIMAL(10,2) DEFAULT 0,
    TotalAmount DECIMAL(10,2) NOT NULL DEFAULT 0,
    PaidAmount DECIMAL(10,2) DEFAULT 0,
    BalanceAmount DECIMAL(10,2) GENERATED ALWAYS AS (TotalAmount - PaidAmount) STORED,

    -- Status
    PaymentStatus VARCHAR(20) DEFAULT 'Unpaid', -- 'Unpaid', 'Partial', 'Paid', 'Refunded'

    Notes TEXT,

    -- Audit
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID,
    UpdatedBy UUID,

    CONSTRAINT unique_invoice_number_per_tenant UNIQUE (TenantId, InvoiceNumber)
);

CREATE INDEX idx_invoices_tenant ON InvoiceHeaders(TenantId);
CREATE INDEX idx_invoices_patient ON InvoiceHeaders(PatientId);
CREATE INDEX idx_invoices_date ON InvoiceHeaders(TenantId, InvoiceDate DESC);
CREATE INDEX idx_invoices_status ON InvoiceHeaders(TenantId, PaymentStatus);
```

### InvoiceLineItems
```sql
CREATE TABLE InvoiceLineItems (
    LineItemId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    InvoiceId UUID NOT NULL REFERENCES InvoiceHeaders(InvoiceId) ON DELETE CASCADE,

    ItemType VARCHAR(50) NOT NULL, -- 'Consultation', 'Procedure', 'LabTest', 'Medicine', 'Other'
    ItemDescription VARCHAR(500) NOT NULL,

    Quantity DECIMAL(10,2) DEFAULT 1,
    UnitPrice DECIMAL(10,2) NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,

    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_invoice_line_items_invoice ON InvoiceLineItems(InvoiceId);
```

### Payments
```sql
CREATE TABLE Payments (
    PaymentId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    InvoiceId UUID NOT NULL REFERENCES InvoiceHeaders(InvoiceId) ON DELETE CASCADE,
    PatientId UUID NOT NULL REFERENCES Patients(PatientId) ON DELETE CASCADE,

    PaymentDate DATE NOT NULL,
    Amount DECIMAL(10,2) NOT NULL,

    PaymentMode VARCHAR(50) NOT NULL, -- 'Cash', 'UPI', 'Card', 'NetBanking', 'Cheque'

    -- Transaction Details
    TransactionId VARCHAR(100), -- UPI/Card transaction ID
    ReferenceNumber VARCHAR(100), -- Cheque number, etc.

    Notes TEXT,

    -- Audit
    ReceivedBy UUID REFERENCES Users(UserId),
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID
);

CREATE INDEX idx_payments_invoice ON Payments(InvoiceId);
CREATE INDEX idx_payments_patient ON Payments(PatientId);
CREATE INDEX idx_payments_date ON Payments(TenantId, PaymentDate DESC);
```

### Refunds
```sql
CREATE TABLE Refunds (
    RefundId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    PaymentId UUID NOT NULL REFERENCES Payments(PaymentId) ON DELETE CASCADE,
    InvoiceId UUID NOT NULL REFERENCES InvoiceHeaders(InvoiceId) ON DELETE CASCADE,

    RefundDate DATE NOT NULL,
    RefundAmount DECIMAL(10,2) NOT NULL,
    Reason TEXT,

    RefundMode VARCHAR(50), -- 'Cash', 'BankTransfer'

    ApprovedBy UUID REFERENCES Users(UserId),

    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID
);

CREATE INDEX idx_refunds_payment ON Refunds(PaymentId);
CREATE INDEX idx_refunds_invoice ON Refunds(InvoiceId);
```

---

## 8. Lab & Diagnostics (Optional for Phase 1)

### LabTestMaster
```sql
CREATE TABLE LabTestMaster (
    TestId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    TestCode VARCHAR(50) NOT NULL,
    TestName VARCHAR(200) NOT NULL,
    TestCategory VARCHAR(100), -- 'Hematology', 'Biochemistry', 'Radiology'

    Price DECIMAL(10,2),
    TurnaroundTime VARCHAR(50), -- '2 hours', '1 day'

    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_lab_test_master_tenant ON LabTestMaster(TenantId);
```

### LabOrders
```sql
CREATE TABLE LabOrders (
    LabOrderId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    OrderNumber VARCHAR(50) NOT NULL,

    PatientId UUID NOT NULL REFERENCES Patients(PatientId) ON DELETE CASCADE,
    DoctorId UUID NOT NULL REFERENCES Doctors(DoctorId) ON DELETE CASCADE,
    ConsultationId UUID REFERENCES Consultations(ConsultationId) ON DELETE SET NULL,

    OrderDate DATE NOT NULL,

    Status VARCHAR(50) DEFAULT 'Pending', -- 'Pending', 'SampleCollected', 'InProgress', 'Completed', 'Cancelled'

    SampleCollectedAt TIMESTAMP,
    ResultUploadedAt TIMESTAMP,

    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    CreatedBy UUID,

    CONSTRAINT unique_lab_order_number_per_tenant UNIQUE (TenantId, OrderNumber)
);

CREATE INDEX idx_lab_orders_patient ON LabOrders(PatientId);
CREATE INDEX idx_lab_orders_doctor ON LabOrders(DoctorId);
```

### LabOrderDetails
```sql
CREATE TABLE LabOrderDetails (
    OrderDetailId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    LabOrderId UUID NOT NULL REFERENCES LabOrders(LabOrderId) ON DELETE CASCADE,

    TestId UUID REFERENCES LabTestMaster(TestId) ON DELETE SET NULL,
    TestName VARCHAR(200) NOT NULL,

    ResultValue TEXT,
    ResultUnit VARCHAR(50),
    NormalRange VARCHAR(100),
    IsAbnormal BOOLEAN DEFAULT FALSE,

    ResultAttachmentUrl VARCHAR(500), -- S3 URL for reports

    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_lab_order_details_order ON LabOrderDetails(LabOrderId);
```

---

## 9. Audit & Logging

### AuditLogs
```sql
CREATE TABLE AuditLogs (
    AuditId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    UserId UUID REFERENCES Users(UserId) ON DELETE SET NULL,

    Action VARCHAR(100) NOT NULL, -- 'Create', 'Update', 'Delete', 'Login', 'Logout'
    EntityType VARCHAR(100), -- 'Patient', 'Appointment', 'Invoice'
    EntityId UUID,

    OldValues JSONB,
    NewValues JSONB,

    IpAddress VARCHAR(50),
    UserAgent TEXT,

    Timestamp TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_audit_logs_tenant ON AuditLogs(TenantId, Timestamp DESC);
CREATE INDEX idx_audit_logs_user ON AuditLogs(UserId, Timestamp DESC);
CREATE INDEX idx_audit_logs_entity ON AuditLogs(EntityType, EntityId);
```

---

## 10. Notifications (Future - SMS/WhatsApp Integration Placeholder)

### NotificationTemplates
```sql
CREATE TABLE NotificationTemplates (
    TemplateId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    TemplateName VARCHAR(100) NOT NULL, -- 'AppointmentReminder', 'AppointmentConfirmation'
    TemplateType VARCHAR(50), -- 'SMS', 'Email', 'WhatsApp', 'Push'

    Subject VARCHAR(200),
    Body TEXT NOT NULL, -- Can contain placeholders: {{PatientName}}, {{AppointmentDate}}

    IsActive BOOLEAN DEFAULT TRUE,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);
```

### NotificationQueue
```sql
CREATE TABLE NotificationQueue (
    QueueId UUID PRIMARY KEY DEFAULT gen_random_uuid(),
    TenantId UUID NOT NULL REFERENCES Tenants(TenantId) ON DELETE CASCADE,

    RecipientType VARCHAR(50), -- 'Patient', 'Doctor', 'Staff'
    RecipientId UUID,
    RecipientPhone VARCHAR(20),
    RecipientEmail VARCHAR(100),

    NotificationType VARCHAR(50), -- 'SMS', 'Email', 'WhatsApp'
    Subject VARCHAR(200),
    Message TEXT NOT NULL,

    Status VARCHAR(50) DEFAULT 'Pending', -- 'Pending', 'Sent', 'Failed'
    SentAt TIMESTAMP,
    ErrorMessage TEXT,

    ScheduledFor TIMESTAMP,
    CreatedAt TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

CREATE INDEX idx_notification_queue_status ON NotificationQueue(Status, ScheduledFor);
```

---

## Key Design Decisions

### 1. Multi-Tenancy Strategy
- **Row-Level Security (RLS)**: Every table has `TenantId`
- Pros: Simple, easy to scale, cost-effective
- Cons: Requires strict WHERE clause enforcement (use middleware)

### 2. Flexible Data (JSONB)
- Used for: Vitals, Allergies, Settings, Attachments
- Allows schema evolution without migrations
- Postgres JSONB is indexed and performant

### 3. Audit Trail
- `CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy` on all core tables
- Separate `AuditLogs` table for compliance

### 4. Generated Columns
- `FullName`, `BalanceAmount`, `IsExpired` - computed at DB level
- Reduces application logic, ensures consistency

### 5. Soft Deletes
- Use `IsActive` flag instead of hard deletes
- Maintains referential integrity and audit trail

### 6. Indexing Strategy
- Composite indexes on `(TenantId, FilterColumn)`
- Optimized for common queries (patient search, appointments by date)

---

## Next Steps
1. API Contract Design (RESTful endpoints)
2. .NET Project Structure (Clean Architecture)
3. Entity Framework Core setup with migrations
4. AWS Deployment architecture (ECS + RDS)
