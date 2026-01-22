import axios, { AxiosError } from 'axios';
import type { AxiosInstance } from 'axios';
import Cookie from 'js-cookie';

const API_BASE_URL = import.meta.env.VITE_API_URL || 'http://localhost:5000/api';

class ApiClient {
  private api: AxiosInstance;

  constructor() {
    this.api = axios.create({
      baseURL: API_BASE_URL,
      headers: {
        'Content-Type': 'application/json',
      },
    });

    // Add token to requests
    this.api.interceptors.request.use((config) => {
      const token = Cookie.get('accessToken');
      if (token) {
        config.headers.Authorization = `Bearer ${token}`;
      }
      return config;
    });

    // Handle responses
    this.api.interceptors.response.use(
      (response) => response,
      async (error: AxiosError) => {
        if (error.response?.status === 401) {
          // Token expired or invalid
          Cookie.remove('accessToken');
          Cookie.remove('refreshToken');
          window.location.href = '/login';
        }
        return Promise.reject(error);
      }
    );
  }

  // Auth endpoints
  async login(email: string, password: string) {
    const response = await this.api.post('/auth/login', { email, password });
    return response.data;
  }

  async register(data: any) {
    const response = await this.api.post('/auth/register', data);
    return response.data;
  }

  async logout() {
    await this.api.post('/auth/logout');
  }

  // Appointment endpoints
  async createAppointment(data: any) {
    const response = await this.api.post('/appointments', data);
    return response.data;
  }

  async getAppointmentById(id: string) {
    const response = await this.api.get(`/appointments/${id}`);
    return response.data;
  }

  async getTodayAppointments(doctorId?: string, date?: string) {
    const response = await this.api.get('/appointments/today', {
      params: { doctorId, date },
    });
    return response.data;
  }

  async getAppointmentsByDateRange(fromDate: string, _toDate: string, doctorId?: string) {
    const response = await this.api.get('/appointments/today', {
      params: { doctorId, date: fromDate },
    });
    return response.data;
  }

  // Get current user profile
  async getCurrentUser() {
    const response = await this.api.get('/auth/me');
    return response.data;
  }

  async getDoctorAppointments(doctorId: string, fromDate?: string, toDate?: string) {
    const response = await this.api.get(`/appointments/doctor/${doctorId}`, {
      params: { fromDate, toDate },
    });
    return response.data;
  }

  async updateAppointmentStatus(id: string, status: string) {
    const response = await this.api.put(`/appointments/${id}/status`, { status });
    return response.data;
  }

  async cancelAppointment(id: string, reason?: string) {
    const response = await this.api.delete(`/appointments/${id}`, {
      data: { cancellationReason: reason },
    });
    return response.data;
  }

  // Patient endpoints
  async getPatientById(id: string) {
    const response = await this.api.get(`/patients/${id}`);
    return response.data;
  }

  async searchPatients(term: string) {
    const response = await this.api.get('/patients/search', {
      params: { searchTerm: term },
    });
    return response.data;
  }

  async createPatient(data: any) {
    const response = await this.api.post('/patients', data);
    return response.data;
  }

  // Doctor endpoints
  async searchDoctors(term?: string) {
    const response = await this.api.get('/doctors/search', {
      params: { searchTerm: term || '' },
    });
    return response.data;
  }

  async getAvailableDoctors(date?: string) {
    const response = await this.api.get('/doctors/available', {
      params: { date },
    });
    return response.data;
  }

  async createDoctor(data: any) {
    const response = await this.api.post('/doctors', data);
    return response.data;
  }

  // Consultation endpoints
  async createConsultation(data: any) {
    const response = await this.api.post('/consultations', data);
    return response.data;
  }

  async getConsultationById(id: string) {
    const response = await this.api.get(`/consultations/${id}`);
    return response.data;
  }

  // Prescription endpoints
  async createPrescription(data: any) {
    const response = await this.api.post('/prescriptions', data);
    return response.data;
  }

  async getPrescriptionById(id: string) {
    const response = await this.api.get(`/prescriptions/${id}`);
    return response.data;
  }

  async searchDrugs(term: string) {
    const response = await this.api.get('/prescriptions/drugs/search', {
      params: { searchTerm: term },
    });
    return response.data;
  }

  // Billing endpoints
  async createInvoice(data: any) {
    const response = await this.api.post('/billing/invoices', data);
    return response.data;
  }

  async getPatientInvoices(patientId: string) {
    const response = await this.api.get(`/billing/invoices/patient/${patientId}`);
    return response.data;
  }

  async getPatientBalance(patientId: string) {
    const response = await this.api.get(`/billing/balance/${patientId}`);
    return response.data;
  }

  async recordPayment(data: any) {
    const response = await this.api.post('/billing/payments', data);
    return response.data;
  }

  // Attendance endpoints
  async checkIn(data: any) {
    const response = await this.api.post('/attendance/check-in', data);
    return response.data;
  }

  async checkOut(data: any) {
    const response = await this.api.post('/attendance/check-out', data);
    return response.data;
  }

  async getAttendanceReport(userId: string, startDate: string, endDate: string) {
    const response = await this.api.get('/attendance/report', {
      params: { userId, startDate, endDate },
    });
    return response.data;
  }

  // Dashboard endpoints
  async getDashboardSummary(fromDate?: string, toDate?: string) {
    const response = await this.api.get('/dashboard/summary', {
      params: { fromDate, toDate },
    });
    return response.data;
  }

  // Tenant endpoints
  async getAllTenants() {
    const response = await this.api.get('/tenants');
    return response.data;
  }

  async getTenantById(tenantId: string) {
    const response = await this.api.get(`/tenants/${tenantId}`);
    return response.data;
  }

  async createTenant(data: any) {
    const response = await this.api.post('/tenants', data);
    return response.data;
  }

  async updateTenant(tenantId: string, data: any) {
    const response = await this.api.put(`/tenants/${tenantId}`, data);
    return response.data;
  }

  async getTenantUsers(tenantId: string, params?: { role?: string; isActive?: boolean }) {
    const response = await this.api.get(`/tenants/${tenantId}/users`, { params });
    return response.data;
  }

  async createUserForTenant(tenantId: string, data: any) {
    const response = await this.api.post(`/tenants/${tenantId}/users`, data);
    return response.data;
  }

  // Tenant Branding endpoints
  async getTenantBranding() {
    const response = await this.api.get('/tenant/branding');
    return response.data;
  }

  async updateTenantBranding(data: any) {
    const response = await this.api.put('/tenant/branding', data);
    return response.data;
  }

  async uploadTenantLogo(file: File) {
    const formData = new FormData();
    formData.append('file', file);
    const response = await this.api.post('/tenant/branding/logo', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    });
    return response.data;
  }

  async uploadTenantFavicon(file: File) {
    const formData = new FormData();
    formData.append('file', file);
    const response = await this.api.post('/tenant/branding/favicon', formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    });
    return response.data;
  }

  // Inventory endpoints
  async createDrug(data: any) {
    const response = await this.api.post('/inventory/drugs', data);
    return response.data;
  }

  async getAllDrugs() {
    const response = await this.api.get('/inventory/drugs');
    return response.data;
  }

  async searchInventoryDrugs(term: string) {
    const response = await this.api.get('/inventory/drugs/search', {
      params: { searchTerm: term },
    });
    return response.data;
  }

  async updateDrugStock(drugId: string, quantity: number) {
    const response = await this.api.put(`/inventory/drugs/${drugId}/stock`, { quantity });
    return response.data;
  }

  async getDrugById(drugId: string) {
    const response = await this.api.get(`/inventory/drugs/${drugId}`);
    return response.data;
  }

  async getLowStockDrugs() {
    const response = await this.api.get('/inventory/drugs/low-stock');
    return response.data;
  }
}

export const apiClient = new ApiClient();
