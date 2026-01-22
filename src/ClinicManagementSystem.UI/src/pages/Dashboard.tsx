import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuthStore } from '../store/auth';
import { apiClient } from '../api/client';
import './Pages.css';

interface DashboardStats {
  appointments?: {
    total: number;
    booked: number;
    checkedIn: number;
    completed: number;
    cancelled: number;
    noShow: number;
  };
  patients?: {
    totalVisits: number;
    newPatients: number;
    followUps: number;
  };
  revenue?: {
    totalBilled: number;
    totalCollected: number;
    pending: number;
  };
  topDoctors?: Array<{
    doctorId: string;
    doctorName: string;
    consultationCount: number;
    revenue: number;
  }>;
  date?: string;
}

interface Appointment {
  appointmentId: string;
  appointmentNumber: string;
  patientName: string;
  doctorName: string;
  doctorId: string;
  appointmentDate: string;
  slotStartTime: string;
  slotEndTime: string;
  status: string;
  chiefComplaint?: string;
}

interface Doctor {
  doctorId: string;
  firstName: string;
  lastName: string;
  specialization: string;
}

export const Dashboard = () => {
  const { user } = useAuthStore();
  const navigate = useNavigate();
  const [stats, setStats] = useState<DashboardStats | null>(null);
  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [doctors, setDoctors] = useState<Doctor[]>([]);
  const [selectedDoctor, setSelectedDoctor] = useState<string>('');
  const [selectedDate, setSelectedDate] = useState<string>(
    new Date().toISOString().split('T')[0]
  );
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  // Generate week dates for calendar view
  const getWeekDates = (centerDate: string) => {
    const center = new Date(centerDate);
    const dates: Date[] = [];
    for (let i = -3; i <= 3; i++) {
      const date = new Date(center);
      date.setDate(center.getDate() + i);
      dates.push(date);
    }
    return dates;
  };

  const [weekDates, setWeekDates] = useState<Date[]>(getWeekDates(selectedDate));

  useEffect(() => {
    fetchDoctors();
    fetchStats();
  }, []);

  useEffect(() => {
    fetchAppointments();
  }, [selectedDate, selectedDoctor]);

  useEffect(() => {
    setWeekDates(getWeekDates(selectedDate));
  }, [selectedDate]);

  const fetchStats = async () => {
    try {
      const response = await apiClient.getDashboardSummary();
      setStats(response.data);
    } catch (err: any) {
      console.error('Dashboard stats error:', err);
    }
  };

  const fetchDoctors = async () => {
    try {
      const response = await apiClient.searchDoctors('');
      setDoctors(response.data?.doctors || []);
    } catch (err: any) {
      console.error('Failed to fetch doctors:', err);
    }
  };

  const fetchAppointments = async () => {
    setLoading(true);
    try {
      const response = await apiClient.getTodayAppointments(
        selectedDoctor || undefined,
        selectedDate
      );
      setAppointments(response.data?.appointments || []);
      setError('');
    } catch (err: any) {
      console.error('Appointments error:', err);
      setError(err.message || 'Failed to load appointments');
      setAppointments([]);
    } finally {
      setLoading(false);
    }
  };

  const handleDateSelect = (date: Date) => {
    setSelectedDate(date.toISOString().split('T')[0]);
  };

  const navigateWeek = (direction: number) => {
    const current = new Date(selectedDate);
    current.setDate(current.getDate() + direction * 7);
    setSelectedDate(current.toISOString().split('T')[0]);
  };

  const goToToday = () => {
    setSelectedDate(new Date().toISOString().split('T')[0]);
  };

  const getStatusBadgeClass = (status: string) => {
    const statusMap: Record<string, string> = {
      Booked: 'badge-primary',
      CheckedIn: 'badge-info',
      InConsultation: 'badge-warning',
      Completed: 'badge-success',
      Cancelled: 'badge-danger',
      NoShow: 'badge-secondary',
    };
    return statusMap[status] || 'badge-secondary';
  };

  const formatDate = (date: Date) => {
    const days = ['Sun', 'Mon', 'Tue', 'Wed', 'Thu', 'Fri', 'Sat'];
    return {
      day: days[date.getDay()],
      date: date.getDate(),
      month: date.toLocaleString('default', { month: 'short' }),
      isToday: date.toDateString() === new Date().toDateString(),
      isSelected: date.toISOString().split('T')[0] === selectedDate,
    };
  };

  // If SuperAdmin, redirect to SuperAdmin dashboard
  if (user?.role === 'SuperAdmin') {
    return <SuperAdminDashboard />;
  }

  return (
    <div className="page-container">
      <div className="welcome-section">
        <h2>Welcome back, {user?.firstName}!</h2>
        <p>Here's your clinic overview for today</p>
      </div>

      {/* Stats Grid */}
      <div className="stats-grid">
        <div className="stat-card stat-card--primary">
          <h3>Today's Appointments</h3>
          <p className="stat-number">{stats?.appointments?.total || appointments.length}</p>
          <p className="stat-label">Completed: {stats?.appointments?.completed || 0}</p>
        </div>
        <div className="stat-card stat-card--success">
          <h3>Checked In</h3>
          <p className="stat-number">{stats?.appointments?.checkedIn || 0}</p>
          <p className="stat-label">Waiting for consultation</p>
        </div>
        <div className="stat-card stat-card--info">
          <h3>Revenue (USD)</h3>
          <p className="stat-number">${(stats?.revenue?.totalCollected || 0).toFixed(2)}</p>
          <p className="stat-label">Pending: ${(stats?.revenue?.pending || 0).toFixed(2)}</p>
        </div>
        <div className="stat-card stat-card--warning">
          <h3>New Patients</h3>
          <p className="stat-number">{stats?.patients?.newPatients || 0}</p>
          <p className="stat-label">This month</p>
        </div>
      </div>

      {/* Calendar Section */}
      <div className="card mb-6">
        <div className="card-header">
          <h3 className="card-title">Appointments Calendar</h3>
          <div className="action-buttons">
            <select
              className="filter-select"
              value={selectedDoctor}
              onChange={(e) => setSelectedDoctor(e.target.value)}
            >
              <option value="">All Doctors</option>
              {doctors.map((doctor) => (
                <option key={doctor.doctorId} value={doctor.doctorId}>
                  Dr. {doctor.firstName} {doctor.lastName} - {doctor.specialization}
                </option>
              ))}
            </select>
          </div>
        </div>

        {/* Week Navigation */}
        <div className="calendar-nav">
          <button className="btn btn-ghost" onClick={() => navigateWeek(-1)}>
            ← Previous
          </button>
          <button className="btn btn-secondary" onClick={goToToday}>
            Today
          </button>
          <button className="btn btn-ghost" onClick={() => navigateWeek(1)}>
            Next →
          </button>
        </div>

        {/* Week Calendar */}
        <div className="calendar-week">
          {weekDates.map((date) => {
            const { day, date: dayNum, month, isToday, isSelected } = formatDate(date);
            return (
              <button
                key={date.toISOString()}
                className={`calendar-day ${isToday ? 'calendar-day--today' : ''} ${isSelected ? 'calendar-day--selected' : ''}`}
                onClick={() => handleDateSelect(date)}
              >
                <span className="calendar-day-name">{day}</span>
                <span className="calendar-day-number">{dayNum}</span>
                <span className="calendar-day-month">{month}</span>
              </button>
            );
          })}
        </div>
      </div>

      {/* Appointments List */}
      <div className="card">
        <div className="card-header">
          <h3 className="card-title">
            Appointments for {new Date(selectedDate).toLocaleDateString('en-US', {
              weekday: 'long',
              year: 'numeric',
              month: 'long',
              day: 'numeric',
            })}
          </h3>
          <button className="btn btn-primary" onClick={() => navigate('/appointments')}>
            + New Appointment
          </button>
        </div>

        {error && <div className="error">{error}</div>}
        {loading && <div className="loading">Loading appointments...</div>}

        {!loading && appointments.length === 0 && (
          <div className="empty-state">
            <p>No appointments scheduled for this date.</p>
            <button className="btn btn-primary mt-4" onClick={() => navigate('/appointments')}>
              Create Appointment
            </button>
          </div>
        )}

        {!loading && appointments.length > 0 && (
          <div className="table-container">
            <table>
              <thead>
                <tr>
                  <th>Time</th>
                  <th>Patient</th>
                  <th>Doctor</th>
                  <th>Chief Complaint</th>
                  <th>Status</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {appointments.map((apt) => (
                  <tr key={apt.appointmentId}>
                    <td className="font-medium">{apt.slotStartTime}</td>
                    <td>{apt.patientName}</td>
                    <td>{apt.doctorName}</td>
                    <td className="text-muted">{apt.chiefComplaint || '-'}</td>
                    <td>
                      <span className={`badge ${getStatusBadgeClass(apt.status)}`}>
                        {apt.status}
                      </span>
                    </td>
                    <td>
                      <div className="table-actions">
                        {apt.status === 'Booked' && (
                          <button
                            className="btn btn-sm btn-success"
                            onClick={() => handleCheckIn(apt.appointmentId)}
                          >
                            Check In
                          </button>
                        )}
                        {apt.status === 'CheckedIn' && (
                          <button
                            className="btn btn-sm btn-primary"
                            onClick={() => navigate(`/consultations?appointmentId=${apt.appointmentId}`)}
                          >
                            Start Consultation
                          </button>
                        )}
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}
      </div>

      {/* Quick Actions */}
      <div className="quick-actions">
        <h3>Quick Actions</h3>
        <div className="action-buttons">
          <button className="btn btn-primary" onClick={() => navigate('/appointments')}>
            New Appointment
          </button>
          <button className="btn btn-secondary" onClick={() => navigate('/consultations')}>
            Consultations
          </button>
          <button className="btn btn-secondary" onClick={() => navigate('/billing')}>
            Billing
          </button>
          <button className="btn btn-secondary" onClick={() => navigate('/reports')}>
            Reports
          </button>
        </div>
      </div>
    </div>
  );

  async function handleCheckIn(appointmentId: string) {
    try {
      await apiClient.updateAppointmentStatus(appointmentId, 'CheckedIn');
      fetchAppointments();
    } catch (err: any) {
      setError(err.message || 'Failed to check in');
    }
  }
};

// SuperAdmin Dashboard Component
const SuperAdminDashboard = () => {
  const { user } = useAuthStore();
  const navigate = useNavigate();
  const [hospitals, setHospitals] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const [stats, setStats] = useState({
    totalHospitals: 0,
    activeHospitals: 0,
    totalUsers: 0,
    trialHospitals: 0,
  });

  useEffect(() => {
    fetchHospitals();
  }, []);

  const fetchHospitals = async () => {
    try {
      const response = await apiClient.getAllTenants();
      const hospitalList = response.data || [];
      setHospitals(hospitalList);

      // Calculate stats
      setStats({
        totalHospitals: hospitalList.length,
        activeHospitals: hospitalList.filter((h: any) => h.isActive).length,
        totalUsers: hospitalList.reduce((acc: number, h: any) => acc + (h.userCount || 0), 0),
        trialHospitals: hospitalList.filter((h: any) => h.subscriptionPlan === 'Trial').length,
      });
    } catch (err: any) {
      console.error('Failed to fetch hospitals:', err);
    } finally {
      setLoading(false);
    }
  };

  const getSubscriptionBadge = (plan: string) => {
    const planMap: Record<string, string> = {
      Trial: 'badge-warning',
      Basic: 'badge-info',
      Professional: 'badge-primary',
      Enterprise: 'badge-success',
    };
    return planMap[plan] || 'badge-secondary';
  };

  return (
    <div className="page-container">
      <div className="welcome-section">
        <h2>Super Admin Dashboard</h2>
        <p>Welcome back, {user?.firstName}! Manage all hospitals from here.</p>
      </div>

      {/* SuperAdmin Stats */}
      <div className="stats-grid">
        <div className="stat-card stat-card--primary">
          <h3>Total Hospitals</h3>
          <p className="stat-number">{stats.totalHospitals}</p>
          <p className="stat-label">Registered hospitals</p>
        </div>
        <div className="stat-card stat-card--success">
          <h3>Active Hospitals</h3>
          <p className="stat-number">{stats.activeHospitals}</p>
          <p className="stat-label">Currently active</p>
        </div>
        <div className="stat-card stat-card--warning">
          <h3>Trial Accounts</h3>
          <p className="stat-number">{stats.trialHospitals}</p>
          <p className="stat-label">On trial plan</p>
        </div>
        <div className="stat-card stat-card--info">
          <h3>Total Users</h3>
          <p className="stat-number">{stats.totalUsers}</p>
          <p className="stat-label">Across all hospitals</p>
        </div>
      </div>

      {/* Hospitals Overview */}
      <div className="card">
        <div className="card-header">
          <h3 className="card-title">Hospitals Overview</h3>
          <button className="btn btn-primary" onClick={() => navigate('/hospitals')}>
            Manage Hospitals
          </button>
        </div>

        {loading && <div className="loading">Loading hospitals...</div>}

        {!loading && hospitals.length === 0 && (
          <div className="empty-state">
            <p>No hospitals registered yet.</p>
            <button className="btn btn-primary mt-4" onClick={() => navigate('/hospitals')}>
              Add First Hospital
            </button>
          </div>
        )}

        {!loading && hospitals.length > 0 && (
          <div className="table-container">
            <table>
              <thead>
                <tr>
                  <th>Hospital Name</th>
                  <th>Type</th>
                  <th>Location</th>
                  <th>Subscription</th>
                  <th>Status</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {hospitals.slice(0, 10).map((hospital) => (
                  <tr key={hospital.tenantId}>
                    <td className="font-medium">{hospital.clinicName}</td>
                    <td>{hospital.clinicType || 'N/A'}</td>
                    <td className="text-muted">
                      {hospital.city ? `${hospital.city}, ${hospital.state || ''}` : 'N/A'}
                    </td>
                    <td>
                      <span className={`badge ${getSubscriptionBadge(hospital.subscriptionPlan)}`}>
                        {hospital.subscriptionPlan}
                      </span>
                    </td>
                    <td>
                      {hospital.isActive ? (
                        <span className="badge badge-success">Active</span>
                      ) : (
                        <span className="badge badge-danger">Inactive</span>
                      )}
                    </td>
                    <td>
                      <button
                        className="btn btn-sm btn-secondary"
                        onClick={() => navigate(`/hospitals/${hospital.tenantId}/users`)}
                      >
                        View Users
                      </button>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>
        )}

        {hospitals.length > 10 && (
          <div className="card-footer">
            <button className="btn btn-link" onClick={() => navigate('/hospitals')}>
              View all {hospitals.length} hospitals →
            </button>
          </div>
        )}
      </div>

      {/* Quick Actions */}
      <div className="quick-actions">
        <h3>Quick Actions</h3>
        <div className="action-buttons">
          <button className="btn btn-primary" onClick={() => navigate('/hospitals')}>
            Manage Hospitals
          </button>
          <button className="btn btn-secondary" onClick={() => navigate('/settings')}>
            System Settings
          </button>
        </div>
      </div>
    </div>
  );
};
