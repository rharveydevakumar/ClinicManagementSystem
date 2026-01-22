import { useState, useEffect } from 'react';
import { apiClient } from '../api/client';
import './Pages.css';

export const Attendance = () => {
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [staffId, setStaffId] = useState('');
  const [attended, setAttended] = useState<{ staffId: string; status: string; timestamp: string }[]>([]);

  const handleCheckIn = async () => {
    if (!staffId) {
      setError('Please enter staff ID');
      return;
    }
    setError('');
    setSuccess('');
    setLoading(true);
    try {
      await apiClient.checkIn(staffId);
      setSuccess('Check-in successful!');
      setStaffId('');
      loadReport();
    } catch (err: any) {
      setError(err.message || 'Check-in failed');
    } finally {
      setLoading(false);
    }
  };

  const handleCheckOut = async () => {
    if (!staffId) {
      setError('Please enter staff ID');
      return;
    }
    setError('');
    setSuccess('');
    setLoading(true);
    try {
      await apiClient.checkOut(staffId);
      setSuccess('Check-out successful!');
      setStaffId('');
      loadReport();
    } catch (err: any) {
      setError(err.message || 'Check-out failed');
    } finally {
      setLoading(false);
    }
  };

  const loadReport = async () => {
    try {
      const data = await apiClient.getAttendanceReport('', '', '');
      setAttended(data || []);
    } catch (err: any) {
      console.error('Failed to load report:', err);
    }
  };

  useEffect(() => {
    loadReport();
  }, []);

  return (
    <div className="page-container">
      <h1>Staff Attendance</h1>

      <div style={{
        display: 'grid',
        gridTemplateColumns: 'repeat(auto-fit, minmax(300px, 1fr))',
        gap: '2rem',
        marginBottom: '2rem'
      }}>
        <div style={{
          padding: '2rem',
          backgroundColor: '#f8f9fa',
          borderRadius: '8px',
          border: '1px solid #e0e0e0'
        }}>
          <h3 style={{ marginTop: 0, color: '#2c3e50' }}>Check In</h3>
          {error && <div className="error">{error}</div>}
          {success && <div className="success">{success}</div>}
          <div className="form-group">
            <label htmlFor="staffId">Staff ID</label>
            <input
              id="staffId"
              type="text"
              value={staffId}
              onChange={(e) => setStaffId(e.target.value)}
              placeholder="Enter staff ID"
            />
          </div>
          <div style={{ display: 'flex', gap: '1rem' }}>
            <button
              className="btn-action"
              onClick={handleCheckIn}
              disabled={loading}
              style={{
                flex: 1,
                backgroundColor: '#27ae60',
                cursor: loading ? 'not-allowed' : 'pointer',
                opacity: loading ? 0.6 : 1
              }}
            >
              {loading ? 'Processing...' : 'Check In'}
            </button>
            <button
              className="btn-action"
              onClick={handleCheckOut}
              disabled={loading}
              style={{
                flex: 1,
                backgroundColor: '#e74c3c',
                cursor: loading ? 'not-allowed' : 'pointer',
                opacity: loading ? 0.6 : 1
              }}
            >
              {loading ? 'Processing...' : 'Check Out'}
            </button>
          </div>
        </div>

        <div style={{
          padding: '2rem',
          backgroundColor: '#f8f9fa',
          borderRadius: '8px',
          border: '1px solid #e0e0e0'
        }}>
          <h3 style={{ marginTop: 0, color: '#2c3e50' }}>Today's Summary</h3>
          <div style={{
            display: 'grid',
            gridTemplateColumns: '1fr 1fr',
            gap: '1rem'
          }}>
            <div style={{
              textAlign: 'center',
              padding: '1rem',
              backgroundColor: '#d4edda',
              borderRadius: '4px'
            }}>
              <p style={{ margin: 0, fontSize: '0.9rem', color: '#155724' }}>Present</p>
              <p style={{ margin: '0.5rem 0 0 0', fontSize: '1.5rem', fontWeight: 'bold', color: '#155724' }}>
                {attended.filter(a => a.status === 'present').length}
              </p>
            </div>
            <div style={{
              textAlign: 'center',
              padding: '1rem',
              backgroundColor: '#f8d7da',
              borderRadius: '4px'
            }}>
              <p style={{ margin: 0, fontSize: '0.9rem', color: '#721c24' }}>Absent</p>
              <p style={{ margin: '0.5rem 0 0 0', fontSize: '1.5rem', fontWeight: 'bold', color: '#721c24' }}>
                {attended.filter(a => a.status === 'absent').length}
              </p>
            </div>
          </div>
        </div>
      </div>

      <div style={{ marginTop: '2rem' }}>
        <h3 style={{ color: '#2c3e50' }}>Attendance Report</h3>
        {attended && attended.length > 0 ? (
          <table className="data-table">
            <thead>
              <tr>
                <th>Staff ID</th>
                <th>Status</th>
                <th>Timestamp</th>
              </tr>
            </thead>
            <tbody>
              {attended.map((record, idx) => (
                <tr key={idx}>
                  <td>{record.staffId}</td>
                  <td>
                    <span
                      className={`badge badge-${record.status === 'present' ? 'success' : 'danger'}`}
                      style={{ textTransform: 'capitalize' }}
                    >
                      {record.status}
                    </span>
                  </td>
                  <td>{new Date(record.timestamp).toLocaleString()}</td>
                </tr>
              ))}
            </tbody>
          </table>
        ) : (
          <p style={{ color: '#7f8c8d', fontStyle: 'italic' }}>No attendance records found.</p>
        )}
      </div>
    </div>
  );
};
