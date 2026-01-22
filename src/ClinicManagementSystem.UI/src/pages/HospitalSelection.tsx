import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuthStore } from '../store/auth';
import { apiClient } from '../api/client';
import './Pages.css';

interface Hospital {
  tenantId: string;
  clinicName: string;
  clinicType?: string;
  email?: string;
  phone?: string;
  address?: string;
  city?: string;
  state?: string;
  country?: string;
  subscriptionStatus: string;
  subscriptionPlan?: string;
  isActive: boolean;
}

export const HospitalSelection = () => {
  const { user, setTenant } = useAuthStore();
  const navigate = useNavigate();
  const [hospitals, setHospitals] = useState<Hospital[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');

  useEffect(() => {
    const fetchHospitals = async () => {
      try {
        const response = await apiClient.getAllTenants();
        setHospitals(response.data?.hospitals || response.data || []);
      } catch (err: any) {
        console.error('Error fetching hospitals:', err);
        setError(err.message || 'Failed to load hospitals');
      } finally {
        setLoading(false);
      }
    };

    if (user?.role === 'SuperAdmin') {
      fetchHospitals();
    } else {
      setError('Only SuperAdmin can access this page');
      setLoading(false);
    }
  }, [user]);

  const handleSelectHospital = (hospital: Hospital) => {
    // Update tenant context
    if (setTenant) {
      setTenant(hospital.tenantId);
    }
    // Navigate to hospital dashboard
    navigate('/hospital-dashboard', { state: { hospital } });
  };

  return (
    <div className="page-container">
      <h1>Select Hospital</h1>
      <div className="welcome-section">
        <h2>Welcome, {user?.firstName}!</h2>
        <p>Select a hospital to manage</p>
      </div>

      {loading && <div className="loading">Loading hospitals...</div>}
      {error && <div className="error">{error}</div>}

      {!loading && !error && (
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: '20px', marginTop: '20px' }}>
          {hospitals.map((hospital) => (
            <div
              key={hospital.tenantId}
              style={{
                border: '1px solid #ddd',
                borderRadius: '8px',
                padding: '20px',
                cursor: 'pointer',
                transition: 'all 0.3s ease',
                backgroundColor: '#f9f9f9',
              }}
              onMouseEnter={(e) => {
                e.currentTarget.style.boxShadow = '0 4px 12px rgba(0,0,0,0.15)';
                e.currentTarget.style.transform = 'translateY(-2px)';
              }}
              onMouseLeave={(e) => {
                e.currentTarget.style.boxShadow = 'none';
                e.currentTarget.style.transform = 'translateY(0)';
              }}
              onClick={() => handleSelectHospital(hospital)}
            >
              <h3 style={{ margin: '0 0 10px 0', color: '#333' }}>{hospital.clinicName}</h3>
              <div style={{ fontSize: '14px', color: '#666', marginBottom: '10px' }}>
                <p><strong>Type:</strong> {hospital.clinicType || 'N/A'}</p>
                <p><strong>Location:</strong> {hospital.city}, {hospital.state}</p>
                <p><strong>Status:</strong> {hospital.subscriptionStatus}</p>
                <p><strong>Plan:</strong> {hospital.subscriptionPlan || 'N/A'}</p>
              </div>
              {hospital.isActive ? (
                <span style={{ color: '#27ae60', fontWeight: 'bold' }}>✓ Active</span>
              ) : (
                <span style={{ color: '#e74c3c', fontWeight: 'bold' }}>✗ Inactive</span>
              )}
            </div>
          ))}
        </div>
      )}

      {!loading && !error && hospitals.length === 0 && (
        <div style={{ textAlign: 'center', marginTop: '40px', color: '#999' }}>
          <p>No hospitals available</p>
        </div>
      )}
    </div>
  );
};
