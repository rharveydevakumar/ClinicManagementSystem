# API Contract Specifications - Clinic Management System

## Overview
RESTful API designed for multi-tenant SaaS architecture.
- Base URL: `https://api.clinicms.com/v1`
- Authentication: JWT Bearer Token
- Mobile-App Ready: Optimized responses, pagination, filtering

---

## API Standards

### Request Headers
```
Authorization: Bearer <JWT_TOKEN>
X-Tenant-Id: <TENANT_UUID>
Content-Type: application/json
Accept: application/json
```

### Response Format
```json
{
  "success": true,
  "data": { ... },
  "message": "Operation successful",
  "errors": null
}
```

### Error Response
```json
{
  "success": false,
  "data": null,
  "message": "Validation failed",
  "errors": [
    {
      "field": "email",
      "message": "Email is required"
    }
  ]
}
```

### HTTP Status Codes
- `200 OK` - Success
- `201 Created` - Resource created
- `400 Bad Request` - Validation error
- `401 Unauthorized` - Invalid/missing token
- `403 Forbidden` - Insufficient permissions
- `404 Not Found` - Resource not found
- `409 Conflict` - Duplicate resource
- `500 Internal Server Error` - Server error

### Pagination
```
GET /api/patients?page=1&pageSize=20&sortBy=createdAt&sortOrder=desc

Response:
{
  "success": true,
  "data": {
    "items": [...],
    "totalCount": 150,
    "page": 1,
    "pageSize": 20,
    "totalPages": 8,
    "hasNextPage": true,
    "hasPreviousPage": false
  }
}
```

---

## 1. Authentication & Tenant Management

### 1.1 Tenant Registration (Public)
```http
POST /api/auth/register-tenant
```

**Request:**
```json
{
  "clinicName": "Apollo Clinic Chennai",
  "email": "admin@apollochennai.com",
  "phone": "+919876543210",
  "adminFirstName": "Rajesh",
  "adminLastName": "Kumar",
  "password": "SecurePass@123",
  "clinicType": "MultiDoctor",
  "address": "123 Main Street",
  "city": "Chennai",
  "state": "Tamil Nadu",
  "country": "India",
  "pinCode": "600001"
}
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "tenantId": "uuid",
    "tenantCode": "apollo-clinic-chennai",
    "clinicName": "Apollo Clinic Chennai",
    "adminUser": {
      "userId": "uuid",
      "email": "admin@apollochennai.com",
      "fullName": "Rajesh Kumar"
    },
    "subscriptionStatus": "Trial",
    "subscriptionEndDate": "2026-02-07"
  }
}
```

---

### 1.2 Login
```http
POST /api/auth/login
```

**Request:**
```json
{
  "email": "admin@apollochennai.com",
  "password": "SecurePass@123",
  "tenantCode": "apollo-clinic-chennai"
}
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "accessToken": "eyJhbGciOiJIUzI1NiIs...",
    "refreshToken": "uuid-refresh-token",
    "expiresIn": 3600,
    "user": {
      "userId": "uuid",
      "email": "admin@apollochennai.com",
      "fullName": "Rajesh Kumar",
      "role": "Admin",
      "tenantId": "uuid",
      "tenantCode": "apollo-clinic-chennai"
    }
  }
}
```

---

### 1.3 Refresh Token
```http
POST /api/auth/refresh-token
```

**Request:**
```json
{
  "refreshToken": "uuid-refresh-token"
}
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "accessToken": "new-jwt-token",
    "refreshToken": "new-refresh-token",
    "expiresIn": 3600
  }
}
```

---

### 1.4 Logout
```http
POST /api/auth/logout
```

**Request:**
```json
{
  "refreshToken": "uuid-refresh-token"
}
```

**Response: 200 OK**

---

## 2. User Management

### 2.1 Create User (Staff/Doctor)
```http
POST /api/users
Authorization: Bearer <token>
X-Tenant-Id: <tenant-uuid>
```

**Request:**
```json
{
  "email": "doctor@example.com",
  "password": "SecurePass@123",
  "firstName": "Priya",
  "lastName": "Sharma",
  "phone": "+919876543211",
  "gender": "Female",
  "dateOfBirth": "1985-05-15",
  "role": "Doctor"
}
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "userId": "uuid",
    "email": "doctor@example.com",
    "fullName": "Priya Sharma",
    "role": "Doctor",
    "isActive": true
  }
}
```

---

### 2.2 Get All Users (with filtering)
```http
GET /api/users?role=Doctor&isActive=true&page=1&pageSize=20
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "userId": "uuid",
        "email": "doctor@example.com",
        "fullName": "Priya Sharma",
        "role": "Doctor",
        "phone": "+919876543211",
        "isActive": true,
        "createdAt": "2026-01-07T10:00:00Z"
      }
    ],
    "totalCount": 15,
    "page": 1,
    "pageSize": 20,
    "totalPages": 1
  }
}
```

---

### 2.3 Get User by ID
```http
GET /api/users/{userId}
```

**Response: 200 OK**

---

### 2.4 Update User
```http
PUT /api/users/{userId}
```

**Request:**
```json
{
  "firstName": "Priya",
  "lastName": "Sharma",
  "phone": "+919876543211",
  "isActive": true
}
```

**Response: 200 OK**

---

### 2.5 Delete User (Soft Delete)
```http
DELETE /api/users/{userId}
```

**Response: 200 OK**

---

## 3. Doctor Management

### 3.1 Create Doctor Profile
```http
POST /api/doctors
```

**Request:**
```json
{
  "userId": "user-uuid",
  "specialization": "Cardiology",
  "qualification": "MBBS, MD",
  "registrationNumber": "MCI-12345",
  "experience": 10,
  "consultationFee": 500.00,
  "followUpFee": 300.00,
  "consultationDuration": 15
}
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "doctorId": "uuid",
    "userId": "user-uuid",
    "fullName": "Priya Sharma",
    "specialization": "Cardiology",
    "consultationFee": 500.00,
    "isAvailableForAppointments": true
  }
}
```

---

### 3.2 Get All Doctors
```http
GET /api/doctors?specialization=Cardiology&isAvailable=true
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": [
    {
      "doctorId": "uuid",
      "fullName": "Priya Sharma",
      "specialization": "Cardiology",
      "qualification": "MBBS, MD",
      "experience": 10,
      "consultationFee": 500.00,
      "isAvailableForAppointments": true,
      "totalConsultations": 245,
      "averageRating": 4.8
    }
  ]
}
```

---

### 3.3 Get Doctor Schedule
```http
GET /api/doctors/{doctorId}/schedule
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": [
    {
      "scheduleId": "uuid",
      "dayOfWeek": 1,
      "dayName": "Monday",
      "startTime": "09:00:00",
      "endTime": "17:00:00",
      "slotDuration": 15,
      "maxPatientsPerSlot": 1
    }
  ]
}
```

---

### 3.4 Create Doctor Schedule
```http
POST /api/doctors/{doctorId}/schedule
```

**Request:**
```json
{
  "dayOfWeek": 1,
  "startTime": "09:00",
  "endTime": "17:00",
  "slotDuration": 15,
  "maxPatientsPerSlot": 1,
  "effectiveFrom": "2026-01-08"
}
```

**Response: 201 Created**

---

### 3.5 Mark Doctor Leave
```http
POST /api/doctors/{doctorId}/leaves
```

**Request:**
```json
{
  "leaveDate": "2026-01-15",
  "leaveType": "FullDay",
  "reason": "Personal"
}
```

**Response: 201 Created**

---

### 3.6 Get Available Slots (Mobile App Critical)
```http
GET /api/doctors/{doctorId}/available-slots?date=2026-01-08
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "doctorId": "uuid",
    "doctorName": "Dr. Priya Sharma",
    "date": "2026-01-08",
    "slots": [
      {
        "startTime": "09:00",
        "endTime": "09:15",
        "isAvailable": true
      },
      {
        "startTime": "09:15",
        "endTime": "09:30",
        "isAvailable": false
      }
    ]
  }
}
```

---

## 4. Patient Management

### 4.1 Create Patient
```http
POST /api/patients
```

**Request:**
```json
{
  "firstName": "Ramesh",
  "lastName": "Patel",
  "gender": "Male",
  "dateOfBirth": "1990-03-20",
  "phone": "+919876543212",
  "email": "ramesh@example.com",
  "address": "456 Park Road",
  "city": "Chennai",
  "state": "Tamil Nadu",
  "pinCode": "600002",
  "bloodGroup": "O+",
  "emergencyContactName": "Sita Patel",
  "emergencyContactPhone": "+919876543213",
  "emergencyContactRelation": "Wife",
  "allergies": ["Penicillin"],
  "chronicConditions": ["Diabetes"]
}
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "patientId": "uuid",
    "patientNumber": "PT-20260107-001",
    "fullName": "Ramesh Patel",
    "age": 35,
    "phone": "+919876543212",
    "status": "Active"
  }
}
```

---

### 4.2 Search Patients
```http
GET /api/patients?search=ramesh&phone=9876543212&page=1&pageSize=20
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "patientId": "uuid",
        "patientNumber": "PT-20260107-001",
        "fullName": "Ramesh Patel",
        "age": 35,
        "gender": "Male",
        "phone": "+919876543212",
        "lastVisitDate": "2026-01-05",
        "totalVisits": 3,
        "status": "Active"
      }
    ],
    "totalCount": 1,
    "page": 1,
    "pageSize": 20
  }
}
```

---

### 4.3 Get Patient by ID
```http
GET /api/patients/{patientId}
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "patientId": "uuid",
    "patientNumber": "PT-20260107-001",
    "fullName": "Ramesh Patel",
    "gender": "Male",
    "dateOfBirth": "1990-03-20",
    "age": 35,
    "bloodGroup": "O+",
    "phone": "+919876543212",
    "email": "ramesh@example.com",
    "address": "456 Park Road, Chennai, Tamil Nadu - 600002",
    "emergencyContact": {
      "name": "Sita Patel",
      "phone": "+919876543213",
      "relation": "Wife"
    },
    "allergies": ["Penicillin"],
    "chronicConditions": ["Diabetes"],
    "totalVisits": 3,
    "lastVisitDate": "2026-01-05",
    "status": "Active"
  }
}
```

---

### 4.4 Get Patient Visit History
```http
GET /api/patients/{patientId}/visit-history?page=1&pageSize=10
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "items": [
      {
        "consultationId": "uuid",
        "consultationDate": "2026-01-05",
        "doctorName": "Dr. Priya Sharma",
        "chiefComplaint": "Fever and cough",
        "diagnosis": "Viral infection",
        "prescriptionId": "uuid"
      }
    ],
    "totalCount": 3,
    "page": 1,
    "pageSize": 10
  }
}
```

---

### 4.5 Update Patient
```http
PUT /api/patients/{patientId}
```

**Request:**
```json
{
  "phone": "+919876543212",
  "email": "ramesh.new@example.com",
  "address": "Updated address"
}
```

**Response: 200 OK**

---

## 5. Appointment Management

### 5.1 Create Appointment
```http
POST /api/appointments
```

**Request:**
```json
{
  "patientId": "patient-uuid",
  "doctorId": "doctor-uuid",
  "appointmentDate": "2026-01-08",
  "slotStartTime": "10:00",
  "slotEndTime": "10:15",
  "appointmentType": "Regular",
  "visitType": "FirstVisit",
  "chiefComplaint": "Chest pain"
}
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "appointmentId": "uuid",
    "appointmentNumber": "APT-20260107-001",
    "patientName": "Ramesh Patel",
    "doctorName": "Dr. Priya Sharma",
    "appointmentDate": "2026-01-08",
    "slotStartTime": "10:00",
    "slotEndTime": "10:15",
    "status": "Booked"
  }
}
```

---

### 5.2 Get Appointments (with filters)
```http
GET /api/appointments?doctorId=uuid&date=2026-01-08&status=Booked
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": [
    {
      "appointmentId": "uuid",
      "appointmentNumber": "APT-20260107-001",
      "patientId": "uuid",
      "patientName": "Ramesh Patel",
      "patientPhone": "+919876543212",
      "doctorId": "uuid",
      "doctorName": "Dr. Priya Sharma",
      "appointmentDate": "2026-01-08",
      "slotStartTime": "10:00",
      "slotEndTime": "10:15",
      "status": "Booked",
      "chiefComplaint": "Chest pain"
    }
  ]
}
```

---

### 5.3 Update Appointment Status
```http
PATCH /api/appointments/{appointmentId}/status
```

**Request:**
```json
{
  "status": "CheckedIn"
}
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "appointmentId": "uuid",
    "status": "CheckedIn",
    "checkInTime": "2026-01-08T10:05:00Z"
  }
}
```

---

### 5.4 Cancel Appointment
```http
POST /api/appointments/{appointmentId}/cancel
```

**Request:**
```json
{
  "cancellationReason": "Patient not available"
}
```

**Response: 200 OK**

---

### 5.5 Get Today's Appointments (Dashboard)
```http
GET /api/appointments/today?doctorId=uuid
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "date": "2026-01-08",
    "totalAppointments": 20,
    "booked": 15,
    "checkedIn": 3,
    "completed": 2,
    "cancelled": 0,
    "appointments": [...]
  }
}
```

---

## 6. Consultation / EMR

### 6.1 Create Consultation
```http
POST /api/consultations
```

**Request:**
```json
{
  "appointmentId": "uuid",
  "patientId": "patient-uuid",
  "doctorId": "doctor-uuid",
  "chiefComplaint": "Chest pain radiating to left arm",
  "historyOfPresentIllness": "Patient complains of chest pain since morning",
  "vitals": {
    "bp": "140/90",
    "pulse": 88,
    "temperature": 98.6,
    "weight": 75,
    "height": 170,
    "spo2": 97
  },
  "physicalExamination": "Tenderness in chest area",
  "provisionalDiagnosis": "Angina",
  "finalDiagnosis": "Stable Angina",
  "diagnosisCodes": ["I20.8"],
  "treatmentPlan": "Medication and lifestyle changes",
  "clinicalNotes": "Advised to reduce stress",
  "followUpRequired": true,
  "followUpDate": "2026-01-22",
  "followUpInstructions": "Review after 2 weeks"
}
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "consultationId": "uuid",
    "patientName": "Ramesh Patel",
    "doctorName": "Dr. Priya Sharma",
    "consultationDate": "2026-01-08",
    "diagnosis": "Stable Angina",
    "status": "Completed"
  }
}
```

---

### 6.2 Get Consultation by ID
```http
GET /api/consultations/{consultationId}
```

**Response: 200 OK** (Full consultation record)

---

### 6.3 Update Consultation
```http
PUT /api/consultations/{consultationId}
```

**Response: 200 OK**

---

### 6.4 Upload Attachment (Reports/Scans)
```http
POST /api/consultations/{consultationId}/attachments
Content-Type: multipart/form-data
```

**Request:**
```
file: <binary>
fileName: "ecg-report.pdf"
fileType: "LabReport"
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "attachmentId": "uuid",
    "fileName": "ecg-report.pdf",
    "fileUrl": "https://s3.amazonaws.com/bucket/ecg-report.pdf",
    "fileType": "LabReport",
    "uploadedAt": "2026-01-08T11:00:00Z"
  }
}
```

---

## 7. Prescription Management

### 7.1 Create Prescription
```http
POST /api/prescriptions
```

**Request:**
```json
{
  "consultationId": "consultation-uuid",
  "patientId": "patient-uuid",
  "doctorId": "doctor-uuid",
  "generalInstructions": "Take medicines after food",
  "dietaryAdvice": "Avoid spicy food",
  "medicines": [
    {
      "drugId": "drug-uuid",
      "drugName": "Aspirin",
      "strength": "75mg",
      "dosage": "1-0-1",
      "duration": "30 days",
      "frequency": "Daily",
      "quantity": "30 tablets",
      "instructions": "After food"
    },
    {
      "drugId": "drug-uuid",
      "drugName": "Atorvastatin",
      "strength": "10mg",
      "dosage": "0-0-1",
      "duration": "30 days",
      "frequency": "Daily",
      "quantity": "30 tablets",
      "instructions": "Before sleep"
    }
  ]
}
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "prescriptionId": "uuid",
    "prescriptionNumber": "RX-20260108-001",
    "patientName": "Ramesh Patel",
    "doctorName": "Dr. Priya Sharma",
    "prescriptionDate": "2026-01-08",
    "medicineCount": 2,
    "status": "Active"
  }
}
```

---

### 7.2 Get Prescription by ID (with QR code for mobile app)
```http
GET /api/prescriptions/{prescriptionId}
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "prescriptionId": "uuid",
    "prescriptionNumber": "RX-20260108-001",
    "prescriptionDate": "2026-01-08",
    "patient": {
      "patientId": "uuid",
      "fullName": "Ramesh Patel",
      "age": 35,
      "gender": "Male"
    },
    "doctor": {
      "doctorId": "uuid",
      "fullName": "Dr. Priya Sharma",
      "specialization": "Cardiology",
      "registrationNumber": "MCI-12345"
    },
    "generalInstructions": "Take medicines after food",
    "dietaryAdvice": "Avoid spicy food",
    "medicines": [
      {
        "drugName": "Aspirin",
        "strength": "75mg",
        "dosage": "1-0-1",
        "duration": "30 days",
        "quantity": "30 tablets",
        "instructions": "After food"
      }
    ],
    "qrCode": "data:image/png;base64,..." // For mobile app scanning
  }
}
```

---

### 7.3 Download Prescription PDF
```http
GET /api/prescriptions/{prescriptionId}/pdf
```

**Response: 200 OK**
```
Content-Type: application/pdf
Content-Disposition: attachment; filename="prescription-RX-20260108-001.pdf"
```

---

### 7.4 Search Drug Master
```http
GET /api/drugs?search=aspirin
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": [
    {
      "drugId": "uuid",
      "drugName": "Aspirin",
      "genericName": "Acetylsalicylic Acid",
      "drugType": "Tablet",
      "strength": "75mg",
      "manufacturer": "Sun Pharma",
      "defaultDosage": "1-0-1"
    }
  ]
}
```

---

## 8. Billing & Payments

### 8.1 Create Invoice
```http
POST /api/invoices
```

**Request:**
```json
{
  "patientId": "patient-uuid",
  "consultationId": "consultation-uuid",
  "lineItems": [
    {
      "itemType": "Consultation",
      "itemDescription": "Cardiology Consultation - Dr. Priya Sharma",
      "quantity": 1,
      "unitPrice": 500.00
    },
    {
      "itemType": "Procedure",
      "itemDescription": "ECG",
      "quantity": 1,
      "unitPrice": 200.00
    }
  ],
  "discountPercent": 10,
  "taxPercent": 0,
  "notes": "10% discount applied"
}
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "invoiceId": "uuid",
    "invoiceNumber": "INV-20260108-001",
    "invoiceDate": "2026-01-08",
    "patientName": "Ramesh Patel",
    "subTotal": 700.00,
    "discountAmount": 70.00,
    "taxAmount": 0.00,
    "totalAmount": 630.00,
    "paidAmount": 0.00,
    "balanceAmount": 630.00,
    "paymentStatus": "Unpaid"
  }
}
```

---

### 8.2 Record Payment
```http
POST /api/payments
```

**Request:**
```json
{
  "invoiceId": "invoice-uuid",
  "patientId": "patient-uuid",
  "amount": 630.00,
  "paymentMode": "UPI",
  "transactionId": "UPI123456789",
  "notes": "Paid via Google Pay"
}
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "paymentId": "uuid",
    "invoiceNumber": "INV-20260108-001",
    "amount": 630.00,
    "paymentMode": "UPI",
    "paymentDate": "2026-01-08",
    "invoice": {
      "invoiceId": "uuid",
      "totalAmount": 630.00,
      "paidAmount": 630.00,
      "balanceAmount": 0.00,
      "paymentStatus": "Paid"
    }
  }
}
```

---

### 8.3 Get Invoice by ID
```http
GET /api/invoices/{invoiceId}
```

**Response: 200 OK**

---

### 8.4 Get Patient Outstanding Balance
```http
GET /api/patients/{patientId}/outstanding
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "patientId": "uuid",
    "patientName": "Ramesh Patel",
    "totalOutstanding": 0.00,
    "unpaidInvoices": []
  }
}
```

---

### 8.5 Download Invoice PDF
```http
GET /api/invoices/{invoiceId}/pdf
```

**Response: 200 OK** (PDF file)

---

## 9. Staff Attendance (Biometric)

### 9.1 Record Check-In
```http
POST /api/attendance/check-in
```

**Request:**
```json
{
  "userId": "user-uuid",
  "biometricDeviceId": "FP-001",
  "checkInMethod": "Fingerprint"
}
```

**Response: 201 Created**
```json
{
  "success": true,
  "data": {
    "attendanceId": "uuid",
    "userName": "Priya Sharma",
    "attendanceDate": "2026-01-08",
    "checkInTime": "2026-01-08T09:00:00Z",
    "status": "Present"
  }
}
```

---

### 9.2 Record Check-Out
```http
POST /api/attendance/check-out
```

**Request:**
```json
{
  "userId": "user-uuid",
  "biometricDeviceId": "FP-001",
  "checkOutMethod": "Fingerprint"
}
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "attendanceId": "uuid",
    "checkOutTime": "2026-01-08T18:00:00Z",
    "totalHours": 9.00,
    "status": "Present"
  }
}
```

---

### 9.3 Get Attendance Report
```http
GET /api/attendance?userId=uuid&fromDate=2026-01-01&toDate=2026-01-31
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "userId": "uuid",
    "userName": "Priya Sharma",
    "period": {
      "from": "2026-01-01",
      "to": "2026-01-31"
    },
    "summary": {
      "totalDays": 31,
      "presentDays": 22,
      "absentDays": 5,
      "leaveDays": 2,
      "halfDays": 2,
      "totalHours": 198.00
    },
    "records": [
      {
        "attendanceDate": "2026-01-08",
        "checkInTime": "09:00:00",
        "checkOutTime": "18:00:00",
        "totalHours": 9.00,
        "status": "Present"
      }
    ]
  }
}
```

---

## 10. Reports & Dashboard

### 10.1 Dashboard Summary
```http
GET /api/dashboard/summary?date=2026-01-08
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "date": "2026-01-08",
    "appointments": {
      "total": 25,
      "booked": 20,
      "checkedIn": 3,
      "completed": 2,
      "cancelled": 0,
      "noShow": 0
    },
    "revenue": {
      "totalBilled": 12500.00,
      "totalCollected": 10000.00,
      "pending": 2500.00
    },
    "patients": {
      "totalVisits": 22,
      "newPatients": 5,
      "followUps": 17
    },
    "topDoctors": [
      {
        "doctorId": "uuid",
        "doctorName": "Dr. Priya Sharma",
        "consultationCount": 12,
        "revenue": 6000.00
      }
    ]
  }
}
```

---

### 10.2 Revenue Report
```http
GET /api/reports/revenue?fromDate=2026-01-01&toDate=2026-01-31&groupBy=day
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "period": {
      "from": "2026-01-01",
      "to": "2026-01-31"
    },
    "summary": {
      "totalBilled": 250000.00,
      "totalCollected": 200000.00,
      "totalPending": 50000.00
    },
    "breakdown": [
      {
        "date": "2026-01-01",
        "billed": 8000.00,
        "collected": 6000.00,
        "pending": 2000.00
      }
    ]
  }
}
```

---

### 10.3 Doctor Performance Report
```http
GET /api/reports/doctor-performance?doctorId=uuid&fromDate=2026-01-01&toDate=2026-01-31
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "doctorId": "uuid",
    "doctorName": "Dr. Priya Sharma",
    "period": {
      "from": "2026-01-01",
      "to": "2026-01-31"
    },
    "metrics": {
      "totalConsultations": 150,
      "totalRevenue": 75000.00,
      "averageConsultationTime": 18.5,
      "patientSatisfaction": 4.7
    },
    "dailyBreakdown": [...]
  }
}
```

---

## 11. Multi-Tenant Admin APIs

### 11.1 Get Tenant Info
```http
GET /api/tenants/current
```

**Response: 200 OK**
```json
{
  "success": true,
  "data": {
    "tenantId": "uuid",
    "tenantCode": "apollo-clinic-chennai",
    "clinicName": "Apollo Clinic Chennai",
    "subscriptionPlan": "Professional",
    "subscriptionStatus": "Active",
    "subscriptionEndDate": "2027-01-07",
    "maxUsers": 20,
    "maxPatientsPerMonth": 1000,
    "currentUsage": {
      "activeUsers": 12,
      "patientsThisMonth": 450
    }
  }
}
```

---

### 11.2 Update Tenant Settings
```http
PUT /api/tenants/settings
```

**Request:**
```json
{
  "settings": {
    "timezone": "Asia/Kolkata",
    "currency": "INR",
    "language": "en",
    "dateFormat": "DD/MM/YYYY",
    "timeFormat": "12h"
  }
}
```

**Response: 200 OK**

---

## Security & Middleware

### JWT Token Structure
```json
{
  "sub": "user-uuid",
  "email": "admin@example.com",
  "role": "Admin",
  "tenantId": "tenant-uuid",
  "tenantCode": "apollo-clinic-chennai",
  "exp": 1704713400,
  "iat": 1704709800
}
```

### Rate Limiting
- **Authentication endpoints**: 5 requests per minute per IP
- **Standard APIs**: 100 requests per minute per user
- **File uploads**: 10 requests per minute per user

### Mobile App Considerations
1. **Offline Support**: Use local SQLite cache
2. **Pagination**: Default pageSize=20 for mobile
3. **Image Optimization**: Thumbnails for profile pictures
4. **Push Notifications**: Future integration with FCM/APNs
5. **Deep Linking**: Support for appointment/prescription links

---

## AWS Deployment Endpoints

### Production
```
Base URL: https://api.clinicms.com/v1
Region: ap-south-1 (Mumbai)
```

### Staging
```
Base URL: https://staging-api.clinicms.com/v1
Region: ap-south-1 (Mumbai)
```

### Health Check
```http
GET /health
```

**Response: 200 OK**
```json
{
  "status": "Healthy",
  "version": "1.0.0",
  "timestamp": "2026-01-08T10:00:00Z",
  "database": "Connected"
}
```

---

## Versioning Strategy
- URL versioning: `/v1/`, `/v2/`
- Current version: `v1`
- Deprecation notice: 6 months before removal

---

This completes the API contract design. Next steps:
1. .NET 8 Web API project setup
2. Entity Framework Core implementation
3. AWS deployment architecture (ECS + RDS)
