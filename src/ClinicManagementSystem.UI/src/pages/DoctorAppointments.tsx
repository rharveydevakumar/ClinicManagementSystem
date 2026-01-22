import { useEffect, useState } from 'react';
import { useLocation, useNavigate } from 'react-router-dom';
import { apiClient } from '../api/client';
import './Pages.css';

interface Doctor {
  doctorId: string;
  firstName: string;
  lastName: string;
  specialization: string;
}

interface Hospital {
  tenantId: string;
  clinicName: string;
}

interface Appointment {
  appointmentId: string;
  appointmentNumber: string;
  patientName: string;
  appointmentDate: string;
  slotStartTime: string;
  slotEndTime: string;
  status: string;
  appointmentType: string;
  chiefComplaint?: string;
  checkInTime?: string;
  consultationStartTime?: string;
  consultationEndTime?: string;
}

export const DoctorAppointments = () => {
  const location = useLocation();
  const navigate = useNavigate();
  const doctor: Doctor | null = location.state?.doctor;
  const hospital: Hospital | null = location.state?.hospital;

  const [appointments, setAppointments] = useState<Appointment[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [dateRange, setDateRange] = useState({ from: '', to: '' });

  useEffect(() => {
    if (!doctor) {
      setError('Doctor not selected');
      setLoading(false);
      return;
    }

    const fetchAppointments = async () => {
      setLoading(true);
      try {
        const response = await apiClient.getDoctorAppointments(
          doctor.doctorId,
          dateRange.from || undefined,
          dateRange.to || undefined
        );
        setAppointments(response.data?.appointments || response.data || []);
      } catch (err: any) {
        console.error('Error fetching appointments:', err);
        setError(err.message || 'Failed to load appointments');
      } finally {
        setLoading(false);
      }
    };

    fetchAppointments();
  }, [doctor, dateRange]);

  if (!doctor || !hospital) {
    return (
      <div className="page-container">
        <div className="error">Doctor or Hospital not selected</div>
        <button onClick={() => navigate('/hospital-selection')} style={{ marginTop: '20px' }}>
          Back to Hospital Selection
        </button>
      </div>
    );
  }

  const getStatusColor = (status: string) => {
    switch (status.toLowerCase()) {
      case 'booked':
        return '#3498db';
      case 'checkedin':
        return '#f39c12';
      case 'completed':
        return '#27ae60';
      case 'cancelled':
        return '#e74c3c';
      case 'noshow':
        return '#95a5a6';
      default:
        return '#34495e';
    }
  };

  return (
    <div className="page-container">
      <h1>Appointments - Dr. {doctor.firstName} {doctor.lastName}</h1>
      <div className="welcome-section">
        <h2>{hospital.clinicName}</h2>
        <p>{doctor.specialization}</p>
      </div>

      <div style={{ maxWidth: '800px', margin: '20px auto', display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '15px' }}>
        <div>
          <label>From Date:</label>
          <input
            type="date"
            value={dateRange.from}
            onChange={(e) => setDateRange({ ...dateRange, from: e.target.value })}
            style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }}
          />
        </div>
        <div>
          <label>To Date:</label>
          <input
            type="date"
            value={dateRange.to}
            onChange={(e) => setDateRange({ ...dateRange, to: e.target.value })}
            style={{ width: '100%', padding: '8px', borderRadius: '4px', border: '1px solid #ccc' }}
          />
        </div>
      </div>

      {loading && <div className="loading">Loading appointments...</div>}
      {error && <div className="error">{error}</div>}

      {!loading && !error && (
        <div style={{ maxWidth: '900px', margin: '20px auto' }}>
          {appointments.length > 0 ? (
            <div style={{ overflowX: 'auto' }}>
              <table style={{ width: '100%', borderCollapse: 'collapse' }}>
                <thead>
                  <tr style={{ backgroundColor: '#34495e', color: 'white' }}>
                    <th style={{ padding: '12px', textAlign: 'left' }}>Appointment #</th>
                    <th style={{ padding: '12px', textAlign: 'left' }}>Patient</th>
                    <th style={{ padding: '12px', textAlign: 'left' }}>Date & Time</th>
                    <th style={{ padding: '12px', textAlign: 'left' }}>Type</th>
                    <th style={{ padding: '12px', textAlign: 'center' }}>Status</th>
                    <th style={{ padding: '12px', textAlign: 'left' }}>Chief Complaint</th>
                  </tr>
                </thead>
                <tbody>
                  {appointments.map((apt, idx) => (
                    <tr key={apt.appointmentId} style={{ borderBottom: '1px solid #ddd', backgroundColor: idx % 2 === 0 ? '#f9f9f9' : 'white' }}>
                      <td style={{ padding: '12px' }}>
                        <strong>{apt.appointmentNumber}</strong>
                      </td>
                      <td style={{ padding: '12px' }}>{apt.patientName}</td>
                      <td style={{ padding: '12px' }}>
                        {new Date(apt.appointmentDate).toLocaleDateString()}
                        <br />
                        <small>{apt.slotStartTime} - {apt.slotEndTime}</small>
                      </td>
                      <td style={{ padding: '12px' }}>{apt.appointmentType}</td>
                      <td style={{ padding: '12px', textAlign: 'center' }}>
                        <span
                          style={{
                            padding: '4px 8px',
                            borderRadius: '4px',
                            backgroundColor: getStatusColor(apt.status),
                            color: 'white',
                            fontSize: '12px',
                            fontWeight: 'bold',
                          }}
                        >
                          {apt.status}
                        </span>
                      </td>
                      <td style={{ padding: '12px', fontSize: '12px' }}>{apt.chiefComplaint || '-'}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            </div>
          ) : (
            <div style={{ textAlign: 'center', color: '#999', marginTop: '40px' }}>
              <p>No appointments found for the selected date range</p>
            </div>
          )}
        </div>
      )}

      <button
        onClick={() => navigate('/hospital-dashboard', { state: { hospital } })}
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
        Back to Hospital Dashboard
      </button>
    </div>
  );
};
