import { useState } from 'react';
import { apiClient } from '../api/client';
import './Pages.css';

interface Patient {
  patientId: string;
  firstName: string;
  lastName: string;
  email: string;
}

interface Doctor {
  doctorId: string;
  firstName: string;
  lastName: string;
  specialization: string;
}

interface Appointment {
  appointmentId: string;
  patientId: string;
  doctorId: string;
  appointmentDate: string;
}

export const Consultations = () => {
  const [showForm, setShowForm] = useState(false);
  const [success, setSuccess] = useState('');
  const [error, setError] = useState('');
  
  // Search states
  const [patientSearch, setPatientSearch] = useState('');
  const [doctorSearch, setDoctorSearch] = useState('');
  const [_appointmentSearch, _setAppointmentSearch] = useState('');

  const [patients, setPatients] = useState<Patient[]>([]);
  const [doctors, setDoctors] = useState<Doctor[]>([]);
  const [_appointments, _setAppointments] = useState<Appointment[]>([]);

  const [showPatientDropdown, setShowPatientDropdown] = useState(false);
  const [showDoctorDropdown, setShowDoctorDropdown] = useState(false);
  const [_showAppointmentDropdown, _setShowAppointmentDropdown] = useState(false);
  
  const [formData, setFormData] = useState({
    appointmentId: '',
    patientId: '',
    doctorId: '',
    patientName: '',
    doctorName: '',
    chiefComplaint: '',
    finalDiagnosis: '',
    treatmentPlan: '',
  });

  // Search patients
  const handlePatientSearch = async (value: string) => {
    setPatientSearch(value);
    setFormData({ ...formData, patientName: value, patientId: '' });
    
    if (value.length >= 2) {
      try {
        const response = await apiClient.searchPatients(value);
        setPatients(response.data?.patients || []);
        setShowPatientDropdown(true);
      } catch (err: any) {
        console.error('Failed to search patients:', err);
      }
    } else {
      setPatients([]);
      setShowPatientDropdown(false);
    }
  };

  // Search doctors
  const handleDoctorSearch = async (value: string) => {
    setDoctorSearch(value);
    setFormData({ ...formData, doctorName: value, doctorId: '' });
    
    if (value.length >= 2) {
      try {
        const response = await apiClient.searchDoctors(value);
        setDoctors(response.data?.doctors || []);
        setShowDoctorDropdown(true);
      } catch (err: any) {
        console.error('Failed to search doctors:', err);
      }
    } else {
      setDoctors([]);
      setShowDoctorDropdown(false);
    }
  };

  // Select patient
  const selectPatient = (patient: Patient) => {
    setFormData({
      ...formData,
      patientId: patient.patientId,
      patientName: `${patient.firstName} ${patient.lastName}`,
    });
    setPatientSearch(`${patient.firstName} ${patient.lastName}`);
    setShowPatientDropdown(false);
  };

  // Select doctor
  const selectDoctor = (doctor: Doctor) => {
    setFormData({
      ...formData,
      doctorId: doctor.doctorId,
      doctorName: `${doctor.firstName} ${doctor.lastName} (${doctor.specialization})`,
    });
    setDoctorSearch(`${doctor.firstName} ${doctor.lastName}`);
    setShowDoctorDropdown(false);
  };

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
    
    if (!formData.patientId || !formData.doctorId) {
      setError('Please select a patient and doctor');
      return;
    }

    try {
      await apiClient.createConsultation({
        appointmentId: formData.appointmentId,
        patientId: formData.patientId,
        doctorId: formData.doctorId,
        chiefComplaint: formData.chiefComplaint,
        finalDiagnosis: formData.finalDiagnosis,
        treatmentPlan: formData.treatmentPlan,
      });
      setSuccess('Consultation created successfully!');
      setFormData({
        appointmentId: '',
        patientId: '',
        doctorId: '',
        patientName: '',
        doctorName: '',
        chiefComplaint: '',
        finalDiagnosis: '',
        treatmentPlan: '',
      });
      setPatientSearch('');
      setDoctorSearch('');
      setShowForm(false);
    } catch (err: any) {
      setError(err.message || 'Failed to create consultation');
    }
  };

  return (
    <div className="page-container">
      <h1>Consultations Management</h1>

      <div style={{ marginBottom: '1.5rem' }}>
        <button
          className="btn-action"
          onClick={() => setShowForm(!showForm)}
          style={{ marginBottom: '1rem' }}
        >
          {showForm ? 'Cancel' : 'Create New Consultation'}
        </button>
      </div>

      {success && <div className="success">{success}</div>}
      {error && <div className="error">{error}</div>}

      {showForm && (
        <div className="form-container">
          <form onSubmit={handleSubmit}>
            {/* Patient Search */}
            <div className="form-group" style={{ position: 'relative' }}>
              <label htmlFor="patientSearch">Search Patient by Name</label>
              <input
                id="patientSearch"
                type="text"
                value={patientSearch}
                onChange={(e) => handlePatientSearch(e.target.value)}
                onFocus={() => patients.length > 0 && setShowPatientDropdown(true)}
                placeholder="Type patient name (minimum 2 characters)"
                autoComplete="off"
              />
              {showPatientDropdown && patients.length > 0 && (
                <div
                  style={{
                    position: 'absolute',
                    top: '100%',
                    left: 0,
                    right: 0,
                    backgroundColor: 'white',
                    border: '1px solid #ddd',
                    borderRadius: '4px',
                    maxHeight: '200px',
                    overflowY: 'auto',
                    zIndex: 1000,
                    marginTop: '4px',
                    boxShadow: '0 4px 6px rgba(0,0,0,0.1)',
                  }}
                >
                  {patients.map((patient) => (
                    <div
                      key={patient.patientId}
                      onClick={() => selectPatient(patient)}
                      style={{
                        padding: '10px 12px',
                        cursor: 'pointer',
                        borderBottom: '1px solid #eee',
                        transition: 'background-color 0.2s',
                      }}
                      onMouseEnter={(e) => {
                        e.currentTarget.style.backgroundColor = '#f0f0f0';
                      }}
                      onMouseLeave={(e) => {
                        e.currentTarget.style.backgroundColor = 'white';
                      }}
                    >
                      <strong>{patient.firstName} {patient.lastName}</strong>
                      <div style={{ fontSize: '0.85em', color: '#666' }}>{patient.email}</div>
                    </div>
                  ))}
                </div>
              )}
              {patientSearch && patients.length === 0 && patientSearch.length >= 2 && (
                <div style={{ color: '#e74c3c', fontSize: '0.9em', marginTop: '4px' }}>
                  No patients found
                </div>
              )}
            </div>

            {/* Doctor Search */}
            <div className="form-group" style={{ position: 'relative' }}>
              <label htmlFor="doctorSearch">Search Doctor by Name</label>
              <input
                id="doctorSearch"
                type="text"
                value={doctorSearch}
                onChange={(e) => handleDoctorSearch(e.target.value)}
                onFocus={() => doctors.length > 0 && setShowDoctorDropdown(true)}
                placeholder="Type doctor name (minimum 2 characters)"
                autoComplete="off"
              />
              {showDoctorDropdown && doctors.length > 0 && (
                <div
                  style={{
                    position: 'absolute',
                    top: '100%',
                    left: 0,
                    right: 0,
                    backgroundColor: 'white',
                    border: '1px solid #ddd',
                    borderRadius: '4px',
                    maxHeight: '200px',
                    overflowY: 'auto',
                    zIndex: 1000,
                    marginTop: '4px',
                    boxShadow: '0 4px 6px rgba(0,0,0,0.1)',
                  }}
                >
                  {doctors.map((doctor) => (
                    <div
                      key={doctor.doctorId}
                      onClick={() => selectDoctor(doctor)}
                      style={{
                        padding: '10px 12px',
                        cursor: 'pointer',
                        borderBottom: '1px solid #eee',
                        transition: 'background-color 0.2s',
                      }}
                      onMouseEnter={(e) => {
                        e.currentTarget.style.backgroundColor = '#f0f0f0';
                      }}
                      onMouseLeave={(e) => {
                        e.currentTarget.style.backgroundColor = 'white';
                      }}
                    >
                      <strong>{doctor.firstName} {doctor.lastName}</strong>
                      <div style={{ fontSize: '0.85em', color: '#666' }}>
                        {doctor.specialization}
                      </div>
                    </div>
                  ))}
                </div>
              )}
              {doctorSearch && doctors.length === 0 && doctorSearch.length >= 2 && (
                <div style={{ color: '#e74c3c', fontSize: '0.9em', marginTop: '4px' }}>
                  No doctors found
                </div>
              )}
            </div>

            {/* Optional Appointment ID */}
            <div className="form-group">
              <label htmlFor="appointmentId">Appointment ID (Optional)</label>
              <input
                id="appointmentId"
                name="appointmentId"
                type="text"
                value={formData.appointmentId}
                onChange={handleChange}
                placeholder="Link to existing appointment (optional)"
              />
            </div>

            {/* Chief Complaint */}
            <div className="form-group">
              <label htmlFor="chiefComplaint">Chief Complaint</label>
              <textarea
                id="chiefComplaint"
                name="chiefComplaint"
                value={formData.chiefComplaint}
                onChange={handleChange}
                placeholder="Enter patient complaint"
                required
              />
            </div>

            {/* Final Diagnosis */}
            <div className="form-group">
              <label htmlFor="finalDiagnosis">Final Diagnosis</label>
              <textarea
                id="finalDiagnosis"
                name="finalDiagnosis"
                value={formData.finalDiagnosis}
                onChange={handleChange}
                placeholder="Enter final diagnosis"
                required
              />
            </div>

            {/* Treatment Plan */}
            <div className="form-group">
              <label htmlFor="treatmentPlan">Treatment Plan</label>
              <textarea
                id="treatmentPlan"
                name="treatmentPlan"
                value={formData.treatmentPlan}
                onChange={handleChange}
                placeholder="Enter treatment plan"
              />
            </div>

            <button type="submit" className="btn-action">
              Create Consultation
            </button>
          </form>
        </div>
      )}

      <div style={{ marginTop: '2rem', padding: '2rem', backgroundColor: '#f8f9fa', borderRadius: '8px' }}>
        <h3>📝 How to Create a Consultation</h3>
        <ol style={{ lineHeight: '1.8' }}>
          <li><strong>Search Patient:</strong> Type the patient's name (minimum 2 characters). Select from the dropdown list.</li>
          <li><strong>Search Doctor:</strong> Type the doctor's name to find available doctors. Select from the dropdown list.</li>
          <li><strong>Link Appointment (Optional):</strong> Add the appointment ID if this consultation is linked to an appointment.</li>
          <li><strong>Enter Details:</strong> Fill in chief complaint, diagnosis, and treatment plan.</li>
          <li><strong>Submit:</strong> Click "Create Consultation" to save.</li>
        </ol>
      </div>
    </div>
  );
};
