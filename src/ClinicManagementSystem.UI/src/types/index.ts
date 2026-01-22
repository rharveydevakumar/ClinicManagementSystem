// API Response Types
export interface ApiResponse<T> {
  success: boolean;
  message: string;
  data: T;
  errors?: string[];
}

// Auth Types
export interface LoginRequest {
  email: string;
  password: string;
}

export interface LoginResponse {
  accessToken: string;
  refreshToken: string;
  user: User;
}

export interface RegisterRequest {
  email: string;
  password: string;
  firstName: string;
  lastName: string;
  phoneNumber?: string;
}

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  role: string;
  tenantId?: string;
}

// Appointment Types
export interface CreateAppointmentRequest {
  patientId: string;
  doctorId: string;
  appointmentDate: string;
  slotStartTime: string;
  slotEndTime: string;
  appointmentType?: string;
  visitType?: string;
  chiefComplaint?: string;
}

export interface AppointmentResponse {
  appointmentId: string;
  appointmentNumber: string;
  patientName: string;
  doctorName: string;
  appointmentDate: string;
  slotStartTime: string;
  slotEndTime: string;
  status: string;
  chiefComplaint?: string;
}

// Patient Types
export interface PatientResponse {
  patientId: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber: string;
  dateOfBirth: string;
  gender: string;
  address: string;
}

// Doctor Types
export interface DoctorResponse {
  doctorId: string;
  firstName: string;
  lastName: string;
  specialization: string;
  email: string;
  phoneNumber: string;
  consultationFee: number;
}

// Consultation Types
export interface ConsultationResponse {
  consultationId: string;
  patientName: string;
  doctorName: string;
  consultationDate: string;
  chiefComplaint: string;
  diagnosis: string;
  status: string;
}

// Prescription Types
export interface PrescriptionResponse {
  prescriptionId: string;
  prescriptionNumber: string;
  patientName: string;
  doctorName: string;
  prescriptionDate: string;
  medicineCount: number;
  status: string;
}

// Invoice Types
export interface InvoiceResponse {
  invoiceId: string;
  invoiceNumber: string;
  invoiceDate: string;
  patientName: string;
  totalAmount: number;
  paidAmount: number;
  balanceAmount: number;
  paymentStatus: string;
}

// Tenant Branding Types
export interface TenantBrandingConfig {
  tenantId: string;
  clinicName: string;
  logoUrl: string;
  faviconUrl: string;
  primaryColor: string;
  secondaryColor: string;
  accentColor: string;
  phoneNumber: string;
  email: string;
  website?: string;
  address: string;
  city: string;
  state: string;
  zipCode: string;
  country: string;
  footerText: string;
  enableCustomDomain: boolean;
  customDomain?: string;
}

export interface UpdateTenantBrandingRequest {
  clinicName?: string;
  logoUrl?: string;
  faviconUrl?: string;
  primaryColor?: string;
  secondaryColor?: string;
  accentColor?: string;
  phoneNumber?: string;
  email?: string;
  website?: string;
  address?: string;
  city?: string;
  state?: string;
  zipCode?: string;
  country?: string;
  footerText?: string;
  enableCustomDomain?: boolean;
  customDomain?: string;
}

// Tenant/Hospital Management Types
export interface TenantResponse {
  tenantId: string;
  clinicName: string;
  clinicType?: string;
  email?: string;
  phone?: string;
  address?: string;
  city?: string;
  state?: string;
  country?: string;
  pinCode?: string;
  subscriptionStatus: string;
  subscriptionPlan?: string;
  isActive: boolean;
}

export interface CreateTenantRequest {
  clinicName: string;
  clinicType?: string;
  email?: string;
  phone?: string;
  address?: string;
  city?: string;
  state?: string;
  country?: string;
  pinCode?: string;
  subscriptionPlan?: string;
  maxUsers?: number;
  maxPatientsPerMonth?: number;
}

export interface UpdateTenantRequest {
  clinicName?: string;
  clinicType?: string;
  email?: string;
  phone?: string;
  address?: string;
  city?: string;
  state?: string;
  country?: string;
  pinCode?: string;
  subscriptionPlan?: string;
  subscriptionStatus?: string;
  maxUsers?: number;
  maxPatientsPerMonth?: number;
  isActive?: boolean;
}

// User Management Types for Tenants
export interface UserResponse {
  userId: string;
  email: string;
  fullName: string;
  phone: string;
  role: string;
  isActive: boolean;
  createdAt: string;
  lastLoginAt?: string;
}

export interface CreateUserForTenantRequest {
  email: string;
  password: string;
  firstName: string;
  lastName?: string;
  phone: string;
  gender?: string;
  dateOfBirth?: string;
  role: string;
}
