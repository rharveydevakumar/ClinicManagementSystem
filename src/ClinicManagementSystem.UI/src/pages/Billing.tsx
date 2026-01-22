import { useState } from 'react';
import { apiClient } from '../api/client';
import './Pages.css';

export const Billing = () => {
  const [showForm, setShowForm] = useState(false);
  const [success, setSuccess] = useState('');
  const [error, setError] = useState('');
  const [formData, setFormData] = useState({
    patientId: '',
    consultationId: '',
    notes: '',
  });

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement>) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value,
    });
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');
    try {
      await apiClient.createInvoice({
        ...formData,
        lineItems: [],
      });
      setSuccess('Invoice created successfully!');
      setFormData({
        patientId: '',
        consultationId: '',
        notes: '',
      });
      setShowForm(false);
    } catch (err: any) {
      setError(err.message || 'Failed to create invoice');
    }
  };

  return (
    <div className="page-container">
      <h1>Billing & Invoices</h1>

      <div style={{ marginBottom: '1.5rem' }}>
        <button
          className="btn-action"
          onClick={() => setShowForm(!showForm)}
          style={{ marginBottom: '1rem' }}
        >
          {showForm ? 'Cancel' : 'Create New Invoice'}
        </button>
      </div>

      {success && <div className="success">{success}</div>}
      {error && <div className="error">{error}</div>}

      {showForm && (
        <div className="form-container">
          <form onSubmit={handleSubmit}>
            <div className="form-group">
              <label htmlFor="patientId">Patient ID</label>
              <input
                id="patientId"
                name="patientId"
                type="text"
                value={formData.patientId}
                onChange={handleChange}
                placeholder="Enter patient ID"
                required
              />
            </div>
            <div className="form-group">
              <label htmlFor="consultationId">Consultation ID (Optional)</label>
              <input
                id="consultationId"
                name="consultationId"
                type="text"
                value={formData.consultationId}
                onChange={handleChange}
                placeholder="Enter consultation ID"
              />
            </div>
            <div className="form-group">
              <label htmlFor="notes">Notes</label>
              <textarea
                id="notes"
                name="notes"
                value={formData.notes}
                onChange={handleChange}
                placeholder="Enter invoice notes"
              />
            </div>
            <button type="submit" className="btn-action">
              Create Invoice
            </button>
          </form>
        </div>
      )}

      <div style={{ marginTop: '2rem' }}>
        <h3 style={{ color: '#2c3e50' }}>Payment Methods</h3>
        <div className="stats-grid" style={{ marginTop: '1rem' }}>
          <div className="stat-card">
            <h4 style={{ margin: 0 }}>Cash</h4>
            <p style={{ margin: '0.5rem 0 0 0', color: '#7f8c8d' }}>Direct payment accepted</p>
          </div>
          <div className="stat-card">
            <h4 style={{ margin: 0 }}>Card</h4>
            <p style={{ margin: '0.5rem 0 0 0', color: '#7f8c8d' }}>Debit/Credit cards</p>
          </div>
          <div className="stat-card">
            <h4 style={{ margin: 0 }}>UPI</h4>
            <p style={{ margin: '0.5rem 0 0 0', color: '#7f8c8d' }}>Digital payment</p>
          </div>
          <div className="stat-card">
            <h4 style={{ margin: 0 }}>Cheque</h4>
            <p style={{ margin: '0.5rem 0 0 0', color: '#7f8c8d' }}>Post-dated options</p>
          </div>
        </div>
      </div>

      <div style={{ marginTop: '2rem', padding: '2rem', backgroundColor: '#f8f9fa', borderRadius: '8px', textAlign: 'center' }}>
        <p style={{ color: '#7f8c8d' }}>
          Billing module is ready for testing. Use the form above to create new invoices and manage payments.
        </p>
      </div>
    </div>
  );
};
