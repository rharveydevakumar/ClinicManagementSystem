import { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import { apiClient } from '../api/client';
import { useAuthStore } from '../store/auth';
import type { TenantResponse, CreateTenantRequest } from '../types';
import './Pages.css';

export const HospitalManagement = () => {
  const { user } = useAuthStore();
  const navigate = useNavigate();
  const [hospitals, setHospitals] = useState<TenantResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [success, setSuccess] = useState('');
  const [error, setError] = useState('');
  const [formData, setFormData] = useState<CreateTenantRequest>({
    clinicName: '',
    clinicType: '',
    email: '',
    phone: '',
    address: '',
    city: '',
    state: '',
    country: '',
    pinCode: '',
    subscriptionPlan: 'Trial',
    maxUsers: 5,
    maxPatientsPerMonth: 500,
  });

  useEffect(() => {
    if (user?.role !== 'SuperAdmin') {
      setError('Access denied. SuperAdmin only.');
      setLoading(false);
      return;
    }
    fetchHospitals();
  }, [user]);

  const fetchHospitals = async () => {
    try {
      const response = await apiClient.getAllTenants();
      setHospitals(response.data || []);
    } catch (err: any) {
      setError(err.message || 'Failed to load hospitals');
    } finally {
      setLoading(false);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const { name, value, type } = e.target;
    setFormData({
      ...formData,
      [name]: type === 'number' ? parseInt(value) || 0 : value,
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    try {
      await apiClient.createTenant(formData);
      setSuccess('Hospital created successfully!');
      setFormData({
        clinicName: '',
        clinicType: '',
        email: '',
        phone: '',
        address: '',
        city: '',
        state: '',
        country: '',
        pinCode: '',
        subscriptionPlan: 'Trial',
        maxUsers: 5,
        maxPatientsPerMonth: 500,
      });
      setShowForm(false);
      fetchHospitals();
    } catch (err: any) {
      setError(err.response?.data?.message || err.message || 'Failed to create hospital');
    }
  };

  const handleViewUsers = (hospital: TenantResponse) => {
    navigate(`/hospitals/${hospital.tenantId}/users`, { state: { hospital } });
  };

  const clinicTypes = ['SingleDoctor', 'MultiDoctor', 'Hospital'];
  const subscriptionPlans = ['Trial', 'Basic', 'Professional', 'Enterprise'];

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
        <h1>Hospital Management</h1>
        <button
          className="btn btn-primary"
          onClick={() => setShowForm(!showForm)}
        >
          {showForm ? 'Cancel' : 'Add New Hospital'}
        </button>
      </div>

      {success && <div className="success">{success}</div>}
      {error && <div className="error">{error}</div>}

      {showForm && (
        <div className="card mb-6">
          <h2 className="card-title mb-4">Register New Hospital</h2>
          <form onSubmit={handleSubmit}>
            <div className="form-row">
              <div className="form-group">
                <label htmlFor="clinicName">Hospital Name *</label>
                <input
                  id="clinicName"
                  name="clinicName"
                  type="text"
                  value={formData.clinicName}
                  onChange={handleChange}
                  placeholder="Enter hospital name"
                  required
                />
              </div>
              <div className="form-group">
                <label htmlFor="clinicType">Type</label>
                <select
                  id="clinicType"
                  name="clinicType"
                  value={formData.clinicType}
                  onChange={handleChange}
                >
                  <option value="">Select type</option>
                  {clinicTypes.map((type) => (
                    <option key={type} value={type}>
                      {type}
                    </option>
                  ))}
                </select>
              </div>
            </div>
            <div className="form-row">
              <div className="form-group">
                <label htmlFor="email">Email</label>
                <input
                  id="email"
                  name="email"
                  type="email"
                  value={formData.email}
                  onChange={handleChange}
                  placeholder="Enter email"
                />
              </div>
              <div className="form-group">
                <label htmlFor="phone">Phone</label>
                <input
                  id="phone"
                  name="phone"
                  type="tel"
                  value={formData.phone}
                  onChange={handleChange}
                  placeholder="Enter phone"
                />
              </div>
            </div>
            <div className="form-group">
              <label htmlFor="address">Address</label>
              <input
                id="address"
                name="address"
                type="text"
                value={formData.address}
                onChange={handleChange}
                placeholder="Enter address"
              />
            </div>
            <div className="form-row">
              <div className="form-group">
                <label htmlFor="city">City</label>
                <input
                  id="city"
                  name="city"
                  type="text"
                  value={formData.city}
                  onChange={handleChange}
                  placeholder="Enter city"
                />
              </div>
              <div className="form-group">
                <label htmlFor="state">State</label>
                <input
                  id="state"
                  name="state"
                  type="text"
                  value={formData.state}
                  onChange={handleChange}
                  placeholder="Enter state"
                />
              </div>
              <div className="form-group">
                <label htmlFor="country">Country</label>
                <input
                  id="country"
                  name="country"
                  type="text"
                  value={formData.country}
                  onChange={handleChange}
                  placeholder="Enter country"
                />
              </div>
            </div>
            <div className="form-row">
              <div className="form-group">
                <label htmlFor="pinCode">Pin Code</label>
                <input
                  id="pinCode"
                  name="pinCode"
                  type="text"
                  value={formData.pinCode}
                  onChange={handleChange}
                  placeholder="Enter pin code"
                />
              </div>
              <div className="form-group">
                <label htmlFor="subscriptionPlan">Subscription Plan</label>
                <select
                  id="subscriptionPlan"
                  name="subscriptionPlan"
                  value={formData.subscriptionPlan}
                  onChange={handleChange}
                >
                  {subscriptionPlans.map((plan) => (
                    <option key={plan} value={plan}>
                      {plan}
                    </option>
                  ))}
                </select>
              </div>
              <div className="form-group">
                <label htmlFor="maxUsers">Max Users</label>
                <input
                  id="maxUsers"
                  name="maxUsers"
                  type="number"
                  value={formData.maxUsers}
                  onChange={handleChange}
                  min="1"
                />
              </div>
            </div>
            <button type="submit" className="btn btn-primary">
              Create Hospital
            </button>
          </form>
        </div>
      )}

      {loading && <div className="loading">Loading hospitals...</div>}

      {!loading && hospitals.length === 0 && !error && (
        <div className="empty-state">
          <p>No hospitals registered yet. Click "Add New Hospital" to get started.</p>
        </div>
      )}

      {!loading && hospitals.length > 0 && (
        <div className="stats-grid">
          {hospitals.map((hospital) => (
            <div key={hospital.tenantId} className="card">
              <div className="card-header">
                <h3 className="card-title">{hospital.clinicName}</h3>
                {hospital.isActive ? (
                  <span className="badge badge-success">Active</span>
                ) : (
                  <span className="badge badge-danger">Inactive</span>
                )}
              </div>
              <div className="card-body">
                <p className="text-secondary mb-2"><strong>Type:</strong> {hospital.clinicType || 'N/A'}</p>
                <p className="text-secondary mb-2"><strong>Location:</strong> {hospital.city ? `${hospital.city}, ${hospital.state || ''}` : 'N/A'}</p>
                <p className="text-secondary mb-2"><strong>Email:</strong> {hospital.email || 'N/A'}</p>
                <p className="text-secondary mb-2"><strong>Plan:</strong> {hospital.subscriptionPlan || 'N/A'}</p>
                <p className="text-secondary"><strong>Status:</strong> {hospital.subscriptionStatus}</p>
              </div>
              <div className="card-footer">
                <button
                  onClick={() => handleViewUsers(hospital)}
                  className="btn btn-primary btn-sm"
                >
                  Manage Users
                </button>
              </div>
            </div>
          ))}
        </div>
      )}

      {/* Floating Action Button */}
      {!showForm && (
        <button
          onClick={() => setShowForm(true)}
          style={{
            position: 'fixed',
            bottom: '2rem',
            right: '2rem',
            width: '60px',
            height: '60px',
            borderRadius: '50%',
            backgroundColor: '#9b59b6',
            color: '#fff',
            border: 'none',
            fontSize: '1.5rem',
            cursor: 'pointer',
            boxShadow: '0 4px 12px rgba(0,0,0,0.2)',
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            zIndex: 999,
            transition: 'all 0.3s ease',
          }}
          onMouseEnter={(e) => {
            e.currentTarget.style.backgroundColor = '#8e44ad';
            e.currentTarget.style.transform = 'scale(1.1)';
          }}
          onMouseLeave={(e) => {
            e.currentTarget.style.backgroundColor = '#9b59b6';
            e.currentTarget.style.transform = 'scale(1)';
          }}
          title="Add New Hospital"
        >
          +
        </button>
      )}
    </div>
  );
};
