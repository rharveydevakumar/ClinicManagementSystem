import { useState, useEffect } from 'react';
import { apiClient } from '../api/client';
import './Pages.css';

interface Doctor {
  doctorId: string;
  firstName: string;
  lastName: string;
  email: string;
  phoneNumber?: string;
  specialization?: string;
  registrationNumber?: string;
  experience?: number;
  consultationFee?: number;
  followUpFee?: number;
  isActive: boolean;
  totalConsultations?: number;
}

export const Doctors = () => {
  const [doctors, setDoctors] = useState<Doctor[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [success, setSuccess] = useState('');
  const [error, setError] = useState('');
  const [searchTerm, setSearchTerm] = useState('');
  const [filterSpecialization, setFilterSpecialization] = useState('all');
  const [formData, setFormData] = useState({
    firstName: '',
    lastName: '',
    email: '',
    phoneNumber: '',
    specialization: '',
    registrationNumber: '',
    qualification: '',
    experience: '',
    consultationFee: '',
    followUpFee: '',
  });

  const handleChange = (e: React.ChangeEvent<HTMLInputElement | HTMLSelectElement>) => {
    const { name, value } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: value,
    }));
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setError('');
    setSuccess('');

    if (!formData.firstName.trim() || !formData.lastName.trim() || !formData.email.trim()) {
      setError('First name, last name, and email are required');
      return;
    }

    try {
      await apiClient.createDoctor({
        firstName: formData.firstName,
        lastName: formData.lastName,
        email: formData.email,
        phoneNumber: formData.phoneNumber,
        specialization: formData.specialization,
        registrationNumber: formData.registrationNumber,
        qualification: formData.qualification,
        yearsOfExperience: parseInt(formData.experience) || 0,
        consultationFee: parseFloat(formData.consultationFee) || 0,
        followUpFee: parseFloat(formData.followUpFee) || 0,
      });
      setSuccess('Doctor registered successfully!');
      setFormData({
        firstName: '',
        lastName: '',
        email: '',
        phoneNumber: '',
        specialization: '',
        registrationNumber: '',
        qualification: '',
        experience: '',
        consultationFee: '',
        followUpFee: '',
      });
      setShowForm(false);
      fetchDoctors();
    } catch (err: any) {
      setError(err.message || 'Failed to register doctor');
    }
  };

  const filteredDoctors = doctors.filter(doctor => {
    const matchesSearch = doctor.firstName.toLowerCase().includes(searchTerm.toLowerCase()) ||
                          doctor.lastName.toLowerCase().includes(searchTerm.toLowerCase()) ||
                          doctor.email.toLowerCase().includes(searchTerm.toLowerCase()) ||
                          doctor.phoneNumber?.includes(searchTerm);
    
    const matchesSpec = filterSpecialization === 'all' || doctor.specialization === filterSpecialization;
    
    return matchesSearch && matchesSpec;
  });

  const specializations = [
    'Cardiology',
    'Dermatology',
    'Neurology',
    'Orthopedics',
    'Pediatrics',
    'Psychiatry',
    'Radiology',
    'Surgery',
    'General Practice',
    'ENT',
    'Ophthalmology',
    'Gynecology',
  ];

  useEffect(() => {
    fetchDoctors();
  }, []);

  const fetchDoctors = async () => {
    try {
      setLoading(true);
      const response = await apiClient.searchDoctors();
      setDoctors(response.data?.doctors || []);
    } catch (err: any) {
      console.error('Failed to load doctors:', err);
      setDoctors([]);
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="page-container">
      <h1>Doctor Management</h1>

      <div style={{ marginBottom: '1.5rem', display: 'flex', gap: '1rem', alignItems: 'center' }}>
        <button
          className="btn-action"
          onClick={() => setShowForm(!showForm)}
        >
          {showForm ? 'Cancel' : '+ Register Doctor'}
        </button>

        <input
          type="text"
          placeholder="Search doctors..."
          value={searchTerm}
          onChange={(e) => setSearchTerm(e.target.value)}
          style={{
            flex: 1,
            padding: '0.5rem',
            borderRadius: '4px',
            border: '1px solid #ddd',
          }}
        />

        <select
          value={filterSpecialization}
          onChange={(e) => setFilterSpecialization(e.target.value)}
          style={{
            padding: '0.5rem',
            borderRadius: '4px',
            border: '1px solid #ddd',
          }}
        >
          <option value="all">All Specializations</option>
          {specializations.map(spec => (
            <option key={spec} value={spec}>{spec}</option>
          ))}
        </select>
      </div>

      {success && <div className="success">{success}</div>}
      {error && <div className="error">{error}</div>}

      {showForm && (
        <div className="form-container">
          <h2>Register New Doctor</h2>
          <form onSubmit={handleSubmit}>
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem' }}>
              <div className="form-group">
                <label htmlFor="firstName">First Name *</label>
                <input
                  id="firstName"
                  name="firstName"
                  type="text"
                  value={formData.firstName}
                  onChange={handleChange}
                  placeholder="Enter first name"
                  required
                />
              </div>
              <div className="form-group">
                <label htmlFor="lastName">Last Name *</label>
                <input
                  id="lastName"
                  name="lastName"
                  type="text"
                  value={formData.lastName}
                  onChange={handleChange}
                  placeholder="Enter last name"
                  required
                />
              </div>

              <div className="form-group">
                <label htmlFor="email">Email *</label>
                <input
                  id="email"
                  name="email"
                  type="email"
                  value={formData.email}
                  onChange={handleChange}
                  placeholder="Enter email"
                  required
                />
              </div>

              <div className="form-group">
                <label htmlFor="phoneNumber">Phone Number</label>
                <input
                  id="phoneNumber"
                  name="phoneNumber"
                  type="tel"
                  value={formData.phoneNumber}
                  onChange={handleChange}
                  placeholder="Enter phone number"
                />
              </div>

              <div className="form-group">
                <label htmlFor="specialization">Specialization</label>
                <select
                  id="specialization"
                  name="specialization"
                  value={formData.specialization}
                  onChange={handleChange}
                >
                  <option value="">Select specialization</option>
                  {specializations.map((spec) => (
                    <option key={spec} value={spec}>
                      {spec}
                    </option>
                  ))}
                </select>
              </div>

              <div className="form-group">
                <label htmlFor="qualification">Qualification</label>
                <input
                  id="qualification"
                  name="qualification"
                  type="text"
                  value={formData.qualification}
                  onChange={handleChange}
                  placeholder="e.g., MBBS, MD"
                />
              </div>

              <div className="form-group">
                <label htmlFor="registrationNumber">Registration Number</label>
                <input
                  id="registrationNumber"
                  name="registrationNumber"
                  type="text"
                  value={formData.registrationNumber}
                  onChange={handleChange}
                  placeholder="Medical council registration"
                />
              </div>

              <div className="form-group">
                <label htmlFor="experience">Years of Experience</label>
                <input
                  id="experience"
                  name="experience"
                  type="number"
                  value={formData.experience}
                  onChange={handleChange}
                  placeholder="0"
                  min="0"
                />
              </div>

              <div className="form-group">
                <label htmlFor="consultationFee">Consultation Fee ($)</label>
                <input
                  id="consultationFee"
                  name="consultationFee"
                  type="number"
                  value={formData.consultationFee}
                  onChange={handleChange}
                  placeholder="0.00"
                  step="0.01"
                  min="0"
                />
              </div>

              <div className="form-group">
                <label htmlFor="followUpFee">Follow-up Fee ($)</label>
                <input
                  id="followUpFee"
                  name="followUpFee"
                  type="number"
                  value={formData.followUpFee}
                  onChange={handleChange}
                  placeholder="0.00"
                  step="0.01"
                  min="0"
                />
              </div>
            </div>

            <div style={{ marginTop: '1.5rem', display: 'flex', gap: '0.5rem' }}>
              <button type="submit" className="btn-action">Register Doctor</button>
              <button
                type="button"
                className="btn-secondary"
                onClick={() => setShowForm(false)}
              >
                Cancel
              </button>
            </div>
          </form>
        </div>
      )}

      {loading ? (
        <div style={{ textAlign: 'center', padding: '2rem' }}>Loading doctors...</div>
      ) : filteredDoctors.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '2rem', color: '#666' }}>
          {doctors.length === 0 ? 'No doctors registered yet' : 'No doctors match your search'}
        </div>
      ) : (
        <div style={{
          display: 'grid',
          gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))',
          gap: '1rem',
          marginTop: '2rem',
        }}>
          {filteredDoctors.map(doctor => (
            <div
              key={doctor.doctorId}
              style={{
                padding: '1.5rem',
                backgroundColor: '#fff',
                borderRadius: '8px',
                boxShadow: '0 2px 4px rgba(0,0,0,0.1)',
                borderLeft: '4px solid #3498db',
              }}
            >
              <h3 style={{ margin: '0 0 0.5rem 0', color: '#2c3e50' }}>
                Dr. {doctor.firstName} {doctor.lastName}
              </h3>
              <p style={{ margin: '0.25rem 0', color: '#666', fontSize: '0.9rem' }}>
                <strong>{doctor.specialization || 'General'}</strong>
              </p>
              {doctor.registrationNumber && (
                <p style={{ margin: '0.25rem 0', color: '#999', fontSize: '0.85rem' }}>
                  Reg: {doctor.registrationNumber}
                </p>
              )}
              <p style={{ margin: '0.5rem 0 0.25rem 0', color: '#666', fontSize: '0.9rem' }}>
                📧 {doctor.email}
              </p>
              {doctor.phoneNumber && (
                <p style={{ margin: '0.25rem 0', color: '#666', fontSize: '0.9rem' }}>
                  📱 {doctor.phoneNumber}
                </p>
              )}
              {doctor.experience !== undefined && (
                <p style={{ margin: '0.5rem 0 0', color: '#27ae60', fontSize: '0.9rem' }}>
                  ⭐ {doctor.experience} years experience
                </p>
              )}
              {(doctor.consultationFee || doctor.followUpFee) && (
                <div style={{ marginTop: '0.75rem', fontSize: '0.85rem', color: '#555' }}>
                  {doctor.consultationFee && <p style={{ margin: '0.25rem 0' }}>Consultation: ${doctor.consultationFee}</p>}
                  {doctor.followUpFee && <p style={{ margin: '0.25rem 0' }}>Follow-up: ${doctor.followUpFee}</p>}
                </div>
              )}
              <span
                style={{
                  display: 'inline-block',
                  marginTop: '0.75rem',
                  padding: '0.25rem 0.75rem',
                  backgroundColor: doctor.isActive ? '#27ae60' : '#e74c3c',
                  color: '#fff',
                  borderRadius: '20px',
                  fontSize: '0.8rem',
                }}
              >
                {doctor.isActive ? 'Active' : 'Inactive'}
              </span>
            </div>
          ))}
        </div>
      )}

      <div style={{
        marginTop: '2rem',
        padding: '1rem',
        backgroundColor: '#f8f9fa',
        borderRadius: '8px',
      }}>
        <p style={{ margin: 0, color: '#666' }}>
          Total Doctors: <strong>{filteredDoctors.length} / {doctors.length}</strong>
        </p>
      </div>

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
            backgroundColor: '#3498db',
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
            e.currentTarget.style.backgroundColor = '#2980b9';
            e.currentTarget.style.transform = 'scale(1.1)';
          }}
          onMouseLeave={(e) => {
            e.currentTarget.style.backgroundColor = '#3498db';
            e.currentTarget.style.transform = 'scale(1)';
          }}
          title="Add New Doctor"
        >
          +
        </button>
      )}
    </div>
  );
}

