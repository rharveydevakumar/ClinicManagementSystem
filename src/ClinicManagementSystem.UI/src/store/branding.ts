import { create } from 'zustand';
import type { TenantBrandingConfig } from '../types';
import { apiClient } from '../api/client';

interface BrandingStore {
  branding: TenantBrandingConfig | null;
  loading: boolean;
  error: string | null;
  fetchBranding: () => Promise<void>;
  updateBranding: (updates: Partial<TenantBrandingConfig>) => Promise<void>;
  clearBranding: () => void;
}

// Default branding for when tenant config is not loaded
const defaultBranding: TenantBrandingConfig = {
  tenantId: '',
  clinicName: 'Clinic Management System',
  logoUrl: '',
  faviconUrl: '',
  primaryColor: '#9333ea',
  secondaryColor: '#6366f1',
  accentColor: '#ec4899',
  phoneNumber: '+1-800-000-0000',
  email: 'info@clinic.com',
  website: 'www.clinic.com',
  address: '123 Medical Street',
  city: 'Medical City',
  state: 'MC',
  zipCode: '12345',
  country: 'Country',
  footerText: '© 2026 Clinic Management System. All rights reserved.',
  enableCustomDomain: false,
};

export const useBrandingStore = create<BrandingStore>((set) => ({
  branding: defaultBranding,
  loading: false,
  error: null,

  fetchBranding: async () => {
    set({ loading: true, error: null });
    try {
      const data = await apiClient.getTenantBranding();
      set({ branding: data, loading: false });
    } catch (err: any) {
      set({
        error: err.message || 'Failed to fetch branding',
        loading: false,
        branding: defaultBranding,
      });
    }
  },

  updateBranding: async (updates: Partial<TenantBrandingConfig>) => {
    set({ loading: true, error: null });
    try {
      const updated = await apiClient.updateTenantBranding(updates);
      set({ branding: updated, loading: false });
    } catch (err: any) {
      set({
        error: err.message || 'Failed to update branding',
        loading: false,
      });
      throw err;
    }
  },

  clearBranding: () => {
    set({ branding: defaultBranding, error: null, loading: false });
  },
}));
