import { useState, useEffect } from 'react';
import { useParams, useLocation, useNavigate } from 'react-router-dom';
import { apiClient } from '../api/client';
import { useAuthStore } from '../store/auth';
import type { TenantResponse, UserResponse, CreateUserForTenantRequest } from '../types';
import './Pages.css';

export const HospitalUsers = () => {
  const { tenantId } = useParams<{ tenantId: string }>();
  const location = useLocation();
  const navigate = useNavigate();
  const { user } = useAuthStore();

  const [hospital, setHospital] = useState<TenantResponse | null>(
    (location.state as { hospital?: TenantResponse })?.hospital || null
  );
  const [users, setUsers] = useState<UserResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [success, setSuccess] = useState('');
  const [error, setError] = useState('');
  const [formData, setFormData] = useState<CreateUserForTenantRequest>({
    email: '',
    password: '',
    firstName: '',
    lastName: '',
    phone: '',
    gender: '',
    role: 'Admin',
  });

  useEffect(() => {
    if (user?.role !== 'SuperAdmin') {
      setError('Access denied. SuperAdmin only.');
      setLoading(false);
      return;
    }

    if (!tenantId) {
      setError('No hospital selected');
      setLoading(false);
      return;
    }

    fetchData();
  }, [user, tenantId]);

  const fetchData = async () => {
    try {
      // Fetch hospital details if not in state
      if (!hospital && tenantId) {
        const hospitalResponse = await apiClient.getTenantById(tenantId);
        setHospital(hospitalResponse.data);
      }

      // Fetch users
      if (tenantId) {
        const usersResponse = await apiClient.getTenantUsers(tenantId);
        setUsers(usersResponse.data || []);
      }
    } catch (err: any) {
      setError(err.message || 'Failed to load data');
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');

    if (!tenantId) {
      setError('No hospital selected');
      return;
    }

    try {
      await apiClient.createUserForTenant(tenantId, formData);
      setSuccess('User created successfully!');
      setFormData({
        email: '',
        password: '',
        firstName: '',
        lastName: '',
        phone: '',
        gender: '',
        role: 'Admin',
      });
      setShowForm(false);
      fetchData();
    } catch (err: any) {
      setError(err.response?.data?.message || err.message || 'Failed to create user');
    }
  };

  const roles = ['Admin', 'Doctor', 'Nurse', 'Receptionist', 'Pharmacist', 'Lab Technician'];

  if (user?.role !== 'SuperAdmin') {
    return (
      <div className="page-container">
        <h1>Access Denied</h1>
        <p>Only SuperAdmin can access this page.</p>
      </div>
    );
  }

  return (
    <div className="page-container">
      <div className="page-header">
        <div className="action-buttons">
          <button onClick={() => navigate('/hospitals')} className="btn btn-ghost">
            ← Back
          </button>
          <h1>{hospital?.clinicName || 'Hospital'} - Users</h1>
        </div>
        <button
          className="btn btn-primary"
          onClick={() => setShowForm(!showForm)}
        >
          {showForm ? 'Cancel' : 'Add New User'}
        </button>
      </div>

      {hospital && (
        <div className="alert alert-info mb-6">
          <strong>Location:</strong> {hospital.city ? `${hospital.city}, ${hospital.state || ''}` : 'N/A'} |
          <strong> Plan:</strong> {hospital.subscriptionPlan || 'N/A'} |
          <strong> Status:</strong> {hospital.subscriptionStatus}
        </div>
      )}

      {success && <div className="success">{success}</div>}
      {error && <div className="error">{error}</div>}

      {showForm && (
        <div className="card mb-6">
          <h2 className="card-title mb-4">Add New User</h2>
          <form onSubmit={handleSubmit}>
            <div className="form-row">
              <div className="form-group">
                <label htmlFor="firstName">First Name *</label>
                <input
                  id="firstName"
                  name="firstName"
                  type="text"
                  value={formData.firstName}
                  onChange={handleChange}
                  placeholder="Enter first name"
                  required
                />
              </div>
              <div className="form-group">
                <label htmlFor="lastName">Last Name</label>
                <input
                  id="lastName"
                  name="lastName"
                  type="text"
                  value={formData.lastName}
                  onChange={handleChange}
                  placeholder="Enter last name"
                />
              </div>
            </div>
            <div className="form-row">
              <div className="form-group">
                <label htmlFor="email">Email *</label>
                <input
                  id="email"
                  name="email"
                  type="email"
                  value={formData.email}
                  onChange={handleChange}
                  placeholder="Enter email"
                  required
                />
              </div>
              <div className="form-group">
                <label htmlFor="password">Password *</label>
                <input
                  id="password"
                  name="password"
                  type="password"
                  value={formData.password}
                  onChange={handleChange}
                  placeholder="Enter password"
                  required
                  minLength={6}
                />
              </div>
            </div>
            <div className="form-row">
              <div className="form-group">
                <label htmlFor="phone">Phone *</label>
                <input
                  id="phone"
                  name="phone"
                  type="tel"
                  value={formData.phone}
                  onChange={handleChange}
                  placeholder="Enter phone"
                  required
                />
              </div>
              <div className="form-group">
                <label htmlFor="gender">Gender</label>
                <select
                  id="gender"
                  name="gender"
                  value={formData.gender}
                  onChange={handleChange}
                >
                  <option value="">Select gender</option>
                  <option value="Male">Male</option>
                  <option value="Female">Female</option>
                  <option value="Other">Other</option>
                </select>
              </div>
              <div className="form-group">
                <label htmlFor="role">Role *</label>
                <select
                  id="role"
                  name="role"
                  value={formData.role}
                  onChange={handleChange}
                  required
                >
                  {roles.map((role) => (
                    <option key={role} value={role}>
                      {role}
                    </option>
                  ))}
                </select>
              </div>
            </div>
            <button type="submit" className="btn btn-primary">
              Create User
            </button>
          </form>
        </div>
      )}

      {loading && <div className="loading">Loading users...</div>}

      {!loading && users.length === 0 && !error && (
        <div className="empty-state">
          <p>No users registered yet. Click "Add New User" to get started.</p>
        </div>
      )}

      {!loading && users.length > 0 && (
        <div className="table-container">
          <table>
            <thead>
              <tr>
                <th>Name</th>
                <th>Email</th>
                <th>Phone</th>
                <th>Role</th>
                <th className="text-center">Status</th>
                <th>Last Login</th>
              </tr>
            </thead>
            <tbody>
              {users.map((u) => (
                <tr key={u.userId}>
                  <td>{u.fullName}</td>
                  <td>{u.email}</td>
                  <td>{u.phone || 'N/A'}</td>
                  <td>
                    <span className="badge badge-secondary">{u.role}</span>
                  </td>
                  <td className="text-center">
                    {u.isActive ? (
                      <span className="badge badge-success">Active</span>
                    ) : (
                      <span className="badge badge-danger">Inactive</span>
                    )}
                  </td>
                  <td className="text-muted">
                    {u.lastLoginAt ? new Date(u.lastLoginAt).toLocaleString() : 'Never'}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}
    </div>
  );
};
