import { useState, useEffect } from 'react';
import { apiClient } from '../api/client';
import type { AppointmentResponse } from '../types';
import './Pages.css';

interface Patient {
  patientId: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
}

interface Doctor {
  doctorId: string;
  firstName: string;
  lastName: string;
  specialization: string;
}

export const Appointments = () => {
  const [appointments, setAppointments] = useState<AppointmentResponse[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [success, setSuccess] = useState('');

  // Search states
  const [patientSearch, setPatientSearch] = useState('');
  const [doctorSearch, setDoctorSearch] = useState('');
  
  const [patients, setPatients] = useState<Patient[]>([]);
  const [doctors, setDoctors] = useState<Doctor[]>([]);
  
  const [showPatientDropdown, setShowPatientDropdown] = useState(false);
  const [showDoctorDropdown, setShowDoctorDropdown] = useState(false);

  const [formData, setFormData] = useState({
    patientId: '',
    patientName: '',
    doctorId: '',
    doctorName: '',
    appointmentDate: '',
    slotStartTime: '',
    slotEndTime: '',
    chiefComplaint: '',
  });

  useEffect(() => {
    fetchAppointments();
  }, []);

  const fetchAppointments = async () => {
    try {
      const response = await apiClient.getTodayAppointments();
      setAppointments(response.data?.appointments || []);
    } catch (err: any) {
      setError(err.message || 'Failed to load appointments');
    } finally {
      setLoading(false);
    }
  };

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
      await apiClient.createAppointment({
        patientId: formData.patientId,
        doctorId: formData.doctorId,
        appointmentDate: formData.appointmentDate,
        slotStartTime: formData.slotStartTime,
        slotEndTime: formData.slotEndTime,
        chiefComplaint: formData.chiefComplaint,
      });
      setSuccess('Appointment created successfully!');
      setShowForm(false);
      setFormData({
        patientId: '',
        patientName: '',
        doctorId: '',
        doctorName: '',
        appointmentDate: '',
        slotStartTime: '',
        slotEndTime: '',
        chiefComplaint: '',
      });
      setPatientSearch('');
      setDoctorSearch('');
      fetchAppointments();
    } catch (err: any) {
      setError(err.message || 'Failed to create appointment');
    }
  };

  return (
    <div className="page-container">
      <div className="page-header">
        <h1>Appointments Management</h1>
        <button
          className="btn btn-primary"
          onClick={() => setShowForm(!showForm)}
        >
          {showForm ? 'Cancel' : 'Create New Appointment'}
        </button>
      </div>

      {success && <div className="success">{success}</div>}
      {error && <div className="error">{error}</div>}

      {showForm && (
        <div className="card mb-6">
          <form onSubmit={handleSubmit}>
            {/* Patient Search */}
            <div className="form-group autocomplete-wrapper">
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
                <div className="autocomplete-dropdown">
                  {patients.map((patient) => (
                    <div
                      key={patient.patientId}
                      onClick={() => selectPatient(patient)}
                      className="autocomplete-item"
                    >
                      <div className="autocomplete-item-title">{patient.firstName} {patient.lastName}</div>
                      <div className="autocomplete-item-subtitle">{patient.email}</div>
                    </div>
                  ))}
                </div>
              )}
              {patientSearch && patients.length === 0 && patientSearch.length >= 2 && (
                <div className="autocomplete-no-results">No patients found</div>
              )}
            </div>

            {/* Doctor Search - Available Doctors */}
            <div className="form-group autocomplete-wrapper">
              <label htmlFor="doctorSearch">Search Available Doctor by Name</label>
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
                <div className="autocomplete-dropdown">
                  {doctors.map((doctor) => (
                    <div
                      key={doctor.doctorId}
                      onClick={() => selectDoctor(doctor)}
                      className="autocomplete-item"
                    >
                      <div className="autocomplete-item-title">{doctor.firstName} {doctor.lastName}</div>
                      <div className="autocomplete-item-subtitle">{doctor.specialization}</div>
                    </div>
                  ))}
                </div>
              )}
              {doctorSearch && doctors.length === 0 && doctorSearch.length >= 2 && (
                <div className="autocomplete-no-results">No doctors found</div>
              )}
            </div>

            {/* Appointment Date */}
            <div className="form-group">
              <label htmlFor="appointmentDate">Appointment Date</label>
              <input
                id="appointmentDate"
                name="appointmentDate"
                type="date"
                value={formData.appointmentDate}
                onChange={handleChange}
                required
              />
            </div>

            {/* Start Time */}
            <div className="form-group">
              <label htmlFor="slotStartTime">Start Time</label>
              <input
                id="slotStartTime"
                name="slotStartTime"
                type="time"
                value={formData.slotStartTime}
                onChange={handleChange}
                required
              />
            </div>

            {/* End Time */}
            <div className="form-group">
              <label htmlFor="slotEndTime">End Time</label>
              <input
                id="slotEndTime"
                name="slotEndTime"
                type="time"
                value={formData.slotEndTime}
                onChange={handleChange}
                required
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
                placeholder="Enter chief complaint"
              />
            </div>

            <button type="submit" className="btn btn-primary">
              Create Appointment
            </button>
          </form>
        </div>
      )}

      {loading && <div className="loading">Loading appointments...</div>}

      {!loading && appointments.length > 0 && (
        <div className="table-container">
          <table>
            <thead>
              <tr>
                <th>Appointment #</th>
                <th>Patient</th>
                <th>Doctor</th>
                <th>Date</th>
                <th>Time</th>
                <th>Status</th>
                <th>Chief Complaint</th>
              </tr>
            </thead>
            <tbody>
              {appointments.map((apt) => (
                <tr key={apt.appointmentId}>
                  <td>{apt.appointmentNumber}</td>
                  <td>{apt.patientName}</td>
                  <td>{apt.doctorName}</td>
                  <td>{apt.appointmentDate}</td>
                  <td>{apt.slotStartTime}</td>
                  <td>
                    <span className={`badge badge-${apt.status.toLowerCase()}`}>
                      {apt.status}
                    </span>
                  </td>
                  <td>{apt.chiefComplaint || '-'}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      {!loading && appointments.length === 0 && (
        <div className="empty-state">
          <p>No appointments found. Create one to get started!</p>
        </div>
      )}

      <div className="info-box">
        <h3>How to Create an Appointment</h3>
        <ol>
          <li><strong>Search Patient:</strong> Type the patient's name (minimum 2 characters). Select from the dropdown list.</li>
          <li><strong>Search Available Doctor:</strong> Type the doctor's name to find available doctors with their specialization. Select from the list.</li>
          <li><strong>Set Date & Time:</strong> Choose the appointment date and start/end times based on doctor's availability.</li>
          <li><strong>Add Chief Complaint:</strong> (Optional) Add any notes about the visit.</li>
          <li><strong>Submit:</strong> Click "Create Appointment" to save.</li>
        </ol>
      </div>
    </div>
  );
};
