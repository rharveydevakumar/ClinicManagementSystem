import { useState, useEffect } from 'react';
import { apiClient } from '../api/client';
import './Pages.css';

interface ReportData {
  appointmentCount: number;
  consultationCount: number;
  invoiceCount: number;
  totalRevenue: number;
  patientCount: number;
  doctorCount: number;
}

export const Reports = () => {
  const [reportData, setReportData] = useState<ReportData | null>(null);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [reportType, setReportType] = useState<'summary' | 'appointments' | 'revenue' | 'patients'>('summary');

  useEffect(() => {
    fetchReportData();
  }, [reportType]);

  const fetchReportData = async () => {
    setLoading(true);
    try {
      const response = await apiClient.getDashboardSummary();
      setReportData(response.data);
      setError('');
    } catch (err: any) {
      setError(err.message || 'Failed to load report data');
    } finally {
      setLoading(false);
    }
  };

  const renderReport = () => {
    if (!reportData) return null;

    switch (reportType) {
      case 'summary':
        return (
          <div className="report-grid">
            <div className="report-card">
              <h3>Total Appointments</h3>
              <p className="report-number">{reportData.appointmentCount}</p>
            </div>
            <div className="report-card">
              <h3>Total Consultations</h3>
              <p className="report-number">{reportData.consultationCount}</p>
            </div>
            <div className="report-card">
              <h3>Total Invoices</h3>
              <p className="report-number">{reportData.invoiceCount}</p>
            </div>
            <div className="report-card">
              <h3>Total Revenue</h3>
              <p className="report-number">${reportData.totalRevenue.toFixed(2)}</p>
            </div>
            <div className="report-card">
              <h3>Total Patients</h3>
              <p className="report-number">{reportData.patientCount}</p>
            </div>
            <div className="report-card">
              <h3>Total Doctors</h3>
              <p className="report-number">{reportData.doctorCount}</p>
            </div>
          </div>
        );

      case 'appointments':
        return (
          <div className="report-section">
            <h3>Appointment Statistics</h3>
            <table className="report-table">
              <thead>
                <tr>
                  <th>Metric</th>
                  <th>Value</th>
                </tr>
              </thead>
              <tbody>
                <tr>
                  <td>Total Appointments</td>
                  <td>{reportData.appointmentCount}</td>
                </tr>
                <tr>
                  <td>Appointments per Doctor (Avg)</td>
                  <td>
                    {reportData.doctorCount > 0
                      ? (reportData.appointmentCount / reportData.doctorCount).toFixed(2)
                      : 0}
                  </td>
                </tr>
                <tr>
                  <td>Appointments per Patient (Avg)</td>
                  <td>
                    {reportData.patientCount > 0
                      ? (reportData.appointmentCount / reportData.patientCount).toFixed(2)
                      : 0}
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        );

      case 'revenue':
        return (
          <div className="report-section">
            <h3>Revenue Report</h3>
            <table className="report-table">
              <thead>
                <tr>
                  <th>Metric</th>
                  <th>Amount</th>
                </tr>
              </thead>
              <tbody>
                <tr>
                  <td>Total Revenue</td>
                  <td>${reportData.totalRevenue.toFixed(2)}</td>
                </tr>
                <tr>
                  <td>Total Invoices</td>
                  <td>{reportData.invoiceCount}</td>
                </tr>
                <tr>
                  <td>Average Invoice Value</td>
                  <td>
                    ${
                      reportData.invoiceCount > 0
                        ? (reportData.totalRevenue / reportData.invoiceCount).toFixed(2)
                        : 0
                    }
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        );

      case 'patients':
        return (
          <div className="report-section">
            <h3>Patient Report</h3>
            <table className="report-table">
              <thead>
                <tr>
                  <th>Metric</th>
                  <th>Value</th>
                </tr>
              </thead>
              <tbody>
                <tr>
                  <td>Total Patients</td>
                  <td>{reportData.patientCount}</td>
                </tr>
                <tr>
                  <td>Consultations per Patient (Avg)</td>
                  <td>
                    {reportData.patientCount > 0
                      ? (reportData.consultationCount / reportData.patientCount).toFixed(2)
                      : 0}
                  </td>
                </tr>
                <tr>
                  <td>Revenue per Patient (Avg)</td>
                  <td>
                    ${
                      reportData.patientCount > 0
                        ? (reportData.totalRevenue / reportData.patientCount).toFixed(2)
                        : 0
                    }
                  </td>
                </tr>
              </tbody>
            </table>
          </div>
        );

      default:
        return null;
    }
  };

  return (
    <div className="page-container">
      <h1>Reports & Analytics</h1>

      <div className="report-filters" style={{ marginBottom: '2rem' }}>
        <label htmlFor="reportType" style={{ marginRight: '1rem' }}>
          Report Type:
        </label>
        <select
          id="reportType"
          value={reportType}
          onChange={(e) => setReportType(e.target.value as any)}
          style={{
            padding: '0.5rem 1rem',
            borderRadius: '4px',
            border: '1px solid #ddd',
            fontSize: '1rem',
            cursor: 'pointer',
          }}
        >
          <option value="summary">Summary Report</option>
          <option value="appointments">Appointment Statistics</option>
          <option value="revenue">Revenue Report</option>
          <option value="patients">Patient Report</option>
        </select>
      </div>

      {loading && <div className="loading">Loading report data...</div>}
      {error && <div className="error">{error}</div>}

      {!loading && !error && reportData && (
        <div>
          {renderReport()}
          <div style={{ marginTop: '2rem', textAlign: 'center' }}>
            <button
              onClick={fetchReportData}
              className="btn-action"
              style={{ padding: '0.75rem 1.5rem' }}
            >
              Refresh Report
            </button>
          </div>
        </div>
      )}
    </div>
  );
};
