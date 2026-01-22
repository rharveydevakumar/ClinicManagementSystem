import { create } from 'zustand';
import Cookie from 'js-cookie';
import type { User } from '../types';
import { apiClient } from '../api/client';

interface AuthState {
  user: User | null;
  selectedTenantId: string | null;
  isAuthenticated: boolean;
  isLoading: boolean;
  error: string | null;
  login: (email: string, password: string) => Promise<void>;
  register: (data: any) => Promise<void>;
  logout: () => void;
  setUser: (user: User | null) => void;
  setTenant: (tenantId: string | null) => void;
  clearError: () => void;
  initializeAuth: () => Promise<void>;
}

export const useAuthStore = create<AuthState>((set) => ({
  user: null,
  selectedTenantId: null,
  isAuthenticated: !!Cookie.get('accessToken'),
  isLoading: false,
  error: null,

  initializeAuth: async () => {
    const token = Cookie.get('accessToken');
    const cachedUser = localStorage.getItem('user');
    
    if (token && cachedUser) {
      try {
        const user = JSON.parse(cachedUser);
        set({
          user,
          isAuthenticated: true,
          isLoading: false,
        });
      } catch (error) {
        // Invalid cached user, clear everything
        Cookie.remove('accessToken');
        Cookie.remove('refreshToken');
        localStorage.removeItem('user');
        set({
          user: null,
          isAuthenticated: false,
          isLoading: false,
        });
      }
    } else if (token) {
      try {
        set({ isLoading: true });
        // Try to get current user profile from API
        const response = await apiClient.getCurrentUser();
        if (response?.data) {
          const userData = response.data;
          localStorage.setItem('user', JSON.stringify(userData));
          set({
            user: userData,
            isAuthenticated: true,
            isLoading: false,
          });
        }
      } catch (error) {
        // Token is invalid, clear it
        Cookie.remove('accessToken');
        Cookie.remove('refreshToken');
        localStorage.removeItem('user');
        set({
          user: null,
          isAuthenticated: false,
          isLoading: false,
        });
      }
    }
  },

  login: async (email: string, password: string) => {
    set({ isLoading: true, error: null });
    try {
      const result = await apiClient.login(email, password);
      const { accessToken, refreshToken, user } = result.data;

      // Store tokens in cookies
      Cookie.set('accessToken', accessToken, { expires: 1 });
      Cookie.set('refreshToken', refreshToken, { expires: 7 });
      
      // Store user in localStorage for recovery on page reload
      localStorage.setItem('user', JSON.stringify(user));

      set({
        user,
        isAuthenticated: true,
        isLoading: false,
      });
    } catch (error: any) {
      const message = error.response?.data?.message || 'Login failed';
      set({ error: message, isLoading: false });
      throw error;
    }
  },

  register: async (data: any) => {
    set({ isLoading: true, error: null });
    try {
      await apiClient.register(data);
      set({ isLoading: false });
    } catch (error: any) {
      const message = error.response?.data?.message || 'Registration failed';
      set({ error: message, isLoading: false });
      throw error;
    }
  },

  logout: () => {
    Cookie.remove('accessToken');
    Cookie.remove('refreshToken');
    localStorage.removeItem('user');
    set({
      user: null,
      isAuthenticated: false,
      error: null,
    });
  },

  setUser: (user: User | null) => {
    set({ user });
  },

  setTenant: (tenantId: string | null) => {
    set({ selectedTenantId: tenantId });
  },

  clearError: () => {
    set({ error: null });
  },
}));
