import { useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { useAuthStore } from '../store/auth';
import { apiClient } from '../api/client';
import './Pages.css';

interface Doctor {
  doctorId: string;
  firstName: string;
  lastName: string;
  specialization: string;
  isAvailable: boolean;
}

interface Hospital {
  tenantId: string;
  clinicName: string;
  clinicType?: string;
  city?: string;
  state?: string;
}

export const HospitalDashboard = () => {
  const location = useLocation();
  const navigate = useNavigate();
  const { user } = useAuthStore();
  const hospital: Hospital | null = location.state?.hospital;

  const [doctors, setDoctors] = useState<Doctor[]>([]);
  const [searchTerm, setSearchTerm] = useState('');
  const [loading, setLoading] = useState(false);
  const [selectedDoctor, setSelectedDoctor] = useState<Doctor | null>(null);

  if (!hospital) {
    return (
      <div className="page-container">
        <div className="error">Hospital not selected. Please select a hospital first.</div>
        <button onClick={() => navigate('/hospital-selection')} style={{ marginTop: '20px' }}>
          Back to Hospital Selection
        </button>
      </div>
    );
  }

  const handleSearchDoctors = async (value: string) => {
    setSearchTerm(value);
    if (value.length >= 2) {
      setLoading(true);
      try {
        const response = await apiClient.searchDoctors(value);
        setDoctors(response.data?.doctors || response.data || []);
      } catch (err) {
        console.error('Error searching doctors:', err);
        setDoctors([]);
      } finally {
        setLoading(false);
      }
    } else {
      setDoctors([]);
    }
  };

  const handleSelectDoctor = (doctor: Doctor) => {
    setSelectedDoctor(doctor);
    setSearchTerm('');
    setDoctors([]);
  };

  const handleViewAppointments = () => {
    if (selectedDoctor) {
      navigate('/doctor-appointments', { state: { doctor: selectedDoctor, hospital } });
    }
  };

  const handleViewConsultations = () => {
    if (selectedDoctor) {
      navigate('/doctor-consultations', { state: { doctor: selectedDoctor, hospital } });
    }
  };

  return (
    <div className="page-container">
      <h1>{hospital.clinicName}</h1>
      <div className="welcome-section">
        <h2>Welcome, {user?.firstName}!</h2>
        <p>
          {hospital.city}, {hospital.state}
        </p>
      </div>

      <div style={{ maxWidth: '600px', margin: '30px auto' }}>
        <h3>Search Doctor</h3>
        <div style={{ position: 'relative' }}>
          <input
            type="text"
            placeholder="Search by doctor name or specialization (min 2 chars)..."
            value={searchTerm}
            onChange={(e) => handleSearchDoctors(e.target.value)}
            style={{
              width: '100%',
              padding: '12px',
              fontSize: '14px',
              border: '1px solid #ccc',
              borderRadius: '4px',
              marginBottom: '10px',
            }}
          />
          {loading && <div style={{ color: '#3498db' }}>Searching...</div>}

          {doctors.length > 0 && (
            <div
              style={{
                border: '1px solid #ddd',
                borderRadius: '4px',
                maxHeight: '300px',
                overflowY: 'auto',
                backgroundColor: '#f9f9f9',
              }}
            >
              {doctors.map((doctor) => (
                <div
                  key={doctor.doctorId}
                  onClick={() => handleSelectDoctor(doctor)}
                  style={{
                    padding: '12px',
                    borderBottom: '1px solid #eee',
                    cursor: 'pointer',
                    transition: 'background 0.2s',
                  }}
                  onMouseEnter={(e) => (e.currentTarget.style.backgroundColor = '#f0f0f0')}
                  onMouseLeave={(e) => (e.currentTarget.style.backgroundColor = '#f9f9f9')}
                >
                  <div style={{ fontWeight: 'bold' }}>
                    Dr. {doctor.firstName} {doctor.lastName}
                  </div>
                  <div style={{ fontSize: '12px', color: '#666' }}>
                    {doctor.specialization}
                    {doctor.isAvailable && <span style={{ color: '#27ae60' }}> • Available</span>}
                  </div>
                </div>
              ))}
            </div>
          )}

          {searchTerm.length >= 2 && doctors.length === 0 && !loading && (
            <div style={{ color: '#e74c3c', padding: '10px' }}>No doctors found</div>
          )}
        </div>
      </div>

      {selectedDoctor && (
        <div
          style={{
            maxWidth: '600px',
            margin: '30px auto',
            padding: '20px',
            backgroundColor: '#f0f7ff',
            borderRadius: '8px',
            border: '2px solid #3498db',
          }}
        >
          <h3>Selected Doctor</h3>
          <div style={{ marginBottom: '15px' }}>
            <p>
              <strong>Name:</strong> Dr. {selectedDoctor.firstName} {selectedDoctor.lastName}
            </p>
            <p>
              <strong>Specialization:</strong> {selectedDoctor.specialization}
            </p>
            <p>
              <strong>Status:</strong>{' '}
              {selectedDoctor.isAvailable ? (
                <span style={{ color: '#27ae60' }}>Available</span>
              ) : (
                <span style={{ color: '#e74c3c' }}>Not Available</span>
              )}
            </p>
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '10px' }}>
            <button
              onClick={handleViewAppointments}
              style={{
                padding: '10px 20px',
                backgroundColor: '#3498db',
                color: 'white',
                border: 'none',
                borderRadius: '4px',
                cursor: 'pointer',
                fontSize: '14px',
              }}
            >
              View Appointments
            </button>
            <button
              onClick={handleViewConsultations}
              style={{
                padding: '10px 20px',
                backgroundColor: '#27ae60',
                color: 'white',
                border: 'none',
                borderRadius: '4px',
                cursor: 'pointer',
                fontSize: '14px',
              }}
            >
              View Consultations
            </button>
          </div>

          <button
            onClick={() => {
              setSelectedDoctor(null);
              setSearchTerm('');
            }}
            style={{
              width: '100%',
              marginTop: '10px',
              padding: '10px',
              backgroundColor: '#95a5a6',
              color: 'white',
              border: 'none',
              borderRadius: '4px',
              cursor: 'pointer',
            }}
          >
            Clear Selection
          </button>
        </div>
      )}

      <button
        onClick={() => navigate('/hospital-selection')}
        style={{
          display: 'block',
          margin: '30px auto 0',
          padding: '10px 20px',
          backgroundColor: '#95a5a6',
          color: 'white',
          border: 'none',
          borderRadius: '4px',
          cursor: 'pointer',
        }}
      >
        Back to Hospital Selection
      </button>
    </div>
  );
};
