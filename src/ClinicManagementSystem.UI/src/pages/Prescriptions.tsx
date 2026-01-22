import { useState } from 'react';
import { apiClient } from '../api/client';
import './Pages.css';

export const Prescriptions = () => {
  const [showForm, setShowForm] = useState(false);
  const [success, setSuccess] = useState('');
  const [error, setError] = useState('');
  const [formData, setFormData] = useState({
    consultationId: '',
    patientId: '',
    doctorId: '',
    generalInstructions: '',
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
      await apiClient.createPrescription({
        ...formData,
        medicines: [],
      });
      setSuccess('Prescription created successfully!');
      setFormData({
        consultationId: '',
        patientId: '',
        doctorId: '',
        generalInstructions: '',
      });
      setShowForm(false);
    } catch (err: any) {
      setError(err.message || 'Failed to create prescription');
    }
  };

  return (
    <div className="page-container">
      <h1>Prescriptions Management</h1>

      <div style={{ marginBottom: '1.5rem' }}>
        <button
          className="btn-action"
          onClick={() => setShowForm(!showForm)}
          style={{ marginBottom: '1rem' }}
        >
          {showForm ? 'Cancel' : 'Create New Prescription'}
        </button>
      </div>

      {success && <div className="success">{success}</div>}
      {error && <div className="error">{error}</div>}

      {showForm && (
        <div className="form-container">
          <form onSubmit={handleSubmit}>
            <div className="form-group">
              <label htmlFor="consultationId">Consultation ID</label>
              <input
                id="consultationId"
                name="consultationId"
                type="text"
                value={formData.consultationId}
                onChange={handleChange}
                placeholder="Enter consultation ID"
                required
              />
            </div>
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
              <label htmlFor="doctorId">Doctor ID</label>
              <input
                id="doctorId"
                name="doctorId"
                type="text"
                value={formData.doctorId}
                onChange={handleChange}
                placeholder="Enter doctor ID"
                required
              />
            </div>
            <div className="form-group">
              <label htmlFor="generalInstructions">General Instructions</label>
              <textarea
                id="generalInstructions"
                name="generalInstructions"
                value={formData.generalInstructions}
                onChange={handleChange}
                placeholder="Enter general instructions for the prescription"
              />
            </div>
            <button type="submit" className="btn-action">
              Create Prescription
            </button>
          </form>
        </div>
      )}

      <div style={{ marginTop: '2rem', padding: '2rem', backgroundColor: '#f8f9fa', borderRadius: '8px', textAlign: 'center' }}>
        <p style={{ color: '#7f8c8d' }}>
          Prescriptions module is ready for testing. Use the form above to create new prescriptions.
        </p>
      </div>
    </div>
  );
};
