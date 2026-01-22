import { BrowserRouter as Router, Routes, Route, Navigate, Outlet } from 'react-router-dom';
import { useEffect } from 'react';
import { useAuthStore } from './store/auth';
import { Layout } from './layouts/Layout';
import { PrivateRoute } from './components/PrivateRoute';
import { Login } from './pages/Login';
import { Register } from './pages/Register';
import { Dashboard } from './pages/Dashboard';
import { Appointments } from './pages/Appointments';
import { Consultations } from './pages/Consultations';
import { Prescriptions } from './pages/Prescriptions';
import { Billing } from './pages/Billing';
import { Attendance } from './pages/Attendance';
import { Doctors } from './pages/Doctors';
import { Reports } from './pages/Reports';
import { TenantBranding } from './pages/TenantBranding';
import { Settings } from './pages/Settings';
import { HospitalSelection } from './pages/HospitalSelection';
import { HospitalDashboard } from './pages/HospitalDashboard';
import { DoctorAppointments } from './pages/DoctorAppointments';
import { HospitalManagement } from './pages/HospitalManagement';
import { HospitalUsers } from './pages/HospitalUsers';
import { Inventory } from './pages/Inventory';

function App() {
  const { initializeAuth } = useAuthStore();

  useEffect(() => {
    initializeAuth();
  }, []);

  return (
    <Router>
      <Routes>
        {/* Public Routes */}
        <Route path="/login" element={<Login />} />
        <Route path="/register" element={<Register />} />
        
        {/* Hospital Selection - Available after login */}
        <Route
          path="/hospital-selection"
          element={
            <PrivateRoute>
              <HospitalSelection />
            </PrivateRoute>
          }
        />

        {/* Layout-wrapped routes (with sidebar/navbar) */}
        <Route
          element={
            <PrivateRoute>
              <Layout>
                <Outlet />
              </Layout>
            </PrivateRoute>
          }
        >
          {/* Dashboard Routes */}
          <Route path="/dashboard" element={<Dashboard />} />
          <Route path="/hospital-dashboard" element={<HospitalDashboard />} />
          
          {/* Doctor Routes */}
          <Route path="/doctors" element={<Doctors />} />
          <Route path="/doctor-appointments" element={<DoctorAppointments />} />
          
          {/* Patient Routes */}
          <Route path="/appointments" element={<Appointments />} />
          <Route path="/consultations" element={<Consultations />} />
          <Route path="/prescriptions" element={<Prescriptions />} />
          <Route path="/billing" element={<Billing />} />
          
          {/* Admin Routes */}
          <Route path="/attendance" element={<Attendance />} />
          <Route path="/reports" element={<Reports />} />
          <Route path="/inventory" element={<Inventory />} />
          <Route path="/tenant-branding" element={<TenantBranding />} />
          <Route path="/settings" element={<Settings />} />

          {/* SuperAdmin Routes */}
          <Route path="/hospitals" element={<HospitalManagement />} />
          <Route path="/hospitals/:tenantId/users" element={<HospitalUsers />} />
        </Route>

        {/* Catch-all: Redirect to dashboard or login */}
        <Route path="/" element={<Navigate to="/dashboard" replace />} />
        <Route path="*" element={<Navigate to="/dashboard" replace />} />
      </Routes>
    </Router>
  );
}

export default App;
