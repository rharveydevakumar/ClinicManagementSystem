import { useState, useEffect } from 'react';
import { useBrandingStore } from '../store/branding';
import './Pages.css';

export const Settings = () => {
  const { branding, fetchBranding } = useBrandingStore();
  const [activeTab, setActiveTab] = useState<'branding' | 'security' | 'general'>('branding');

  useEffect(() => {
    fetchBranding();
  }, []);

  const tabStyle = (isActive: boolean) => ({
    padding: '0.75rem 1.5rem',
    backgroundColor: isActive ? branding?.primaryColor || '#9333ea' : '#f0f0f0',
    color: isActive ? 'white' : '#2c3e50',
    border: 'none',
    borderRadius: '4px 4px 0 0',
    cursor: 'pointer',
    fontWeight: isActive ? 'bold' : 'normal',
    transition: 'all 0.3s ease',
  });

  return (
    <div className="page-container">
      <h1>Settings & Configuration</h1>

      <div style={{ marginBottom: '2rem', borderBottom: '2px solid #e0e0e0' }}>
        <div style={{ display: 'flex', gap: '0.5rem' }}>
          <button
            onClick={() => setActiveTab('branding')}
            style={tabStyle(activeTab === 'branding')}
          >
            Branding
          </button>
          <button
            onClick={() => setActiveTab('security')}
            style={tabStyle(activeTab === 'security')}
          >
            Security
          </button>
          <button
            onClick={() => setActiveTab('general')}
            style={tabStyle(activeTab === 'general')}
          >
            General
          </button>
        </div>
      </div>

      {activeTab === 'branding' && (
        <div style={{
          padding: '2rem',
          backgroundColor: '#f8f9fa',
          borderRadius: '4px',
        }}>
          <h3 style={{ color: '#2c3e50' }}>Branding Configuration</h3>
          {branding && (
            <div>
              <div style={{
                display: 'grid',
                gridTemplateColumns: '1fr 1fr',
                gap: '2rem',
                marginTop: '1rem'
              }}>
                <div>
                  <h4 style={{ color: '#2c3e50' }}>Clinic Information</h4>
                  <p><strong>Clinic Name:</strong> {branding.clinicName}</p>
                  <p><strong>Email:</strong> {branding.email}</p>
                  <p><strong>Phone:</strong> {branding.phoneNumber}</p>
                  <p><strong>Website:</strong> {branding.website || 'Not set'}</p>
                </div>
                <div>
                  <h4 style={{ color: '#2c3e50' }}>Address</h4>
                  <p>{branding.address}</p>
                  <p>{branding.city}, {branding.state} {branding.zipCode}</p>
                  <p>{branding.country}</p>
                </div>
              </div>

              <div style={{
                display: 'grid',
                gridTemplateColumns: 'repeat(3, 1fr)',
                gap: '1rem',
                marginTop: '2rem'
              }}>
                {branding.logoUrl && (
                  <div style={{
                    padding: '1rem',
                    backgroundColor: 'white',
                    borderRadius: '4px',
                    border: '1px solid #ddd',
                    textAlign: 'center'
                  }}>
                    <p style={{ fontSize: '0.9rem', color: '#7f8c8d', marginBottom: '0.5rem' }}>Logo</p>
                    <img
                      src={branding.logoUrl}
                      alt="Logo"
                      style={{ maxWidth: '100%', maxHeight: '80px' }}
                    />
                  </div>
                )}
                <div style={{
                  padding: '1rem',
                  backgroundColor: branding.primaryColor,
                  borderRadius: '4px',
                  color: 'white',
                  textAlign: 'center'
                }}>
                  <p style={{ fontSize: '0.9rem', marginBottom: '0.5rem' }}>Primary Color</p>
                  <p style={{ fontSize: '1.2rem', fontWeight: 'bold' }}>{branding.primaryColor}</p>
                </div>
                <div style={{
                  padding: '1rem',
                  backgroundColor: branding.secondaryColor,
                  borderRadius: '4px',
                  color: 'white',
                  textAlign: 'center'
                }}>
                  <p style={{ fontSize: '0.9rem', marginBottom: '0.5rem' }}>Secondary Color</p>
                  <p style={{ fontSize: '1.2rem', fontWeight: 'bold' }}>{branding.secondaryColor}</p>
                </div>
              </div>
            </div>
          )}
          <p style={{
            marginTop: '2rem',
            padding: '1rem',
            backgroundColor: '#e3f2fd',
            borderRadius: '4px',
            color: '#1976d2'
          }}>
            To edit branding settings, navigate to the Branding page via the Settings menu in the header.
          </p>
        </div>
      )}

      {activeTab === 'security' && (
        <div style={{
          padding: '2rem',
          backgroundColor: '#f8f9fa',
          borderRadius: '4px',
        }}>
          <h3 style={{ color: '#2c3e50' }}>Security Settings</h3>
          <div style={{ marginTop: '1rem' }}>
            <div style={{
              padding: '1rem',
              backgroundColor: 'white',
              borderRadius: '4px',
              marginBottom: '1rem',
              border: '1px solid #ddd'
            }}>
              <h4 style={{ margin: '0 0 0.5rem 0', color: '#2c3e50' }}>Change Password</h4>
              <p style={{ color: '#7f8c8d' }}>Update your account password regularly for security.</p>
              <button className="btn-action" style={{ marginTop: '0.5rem' }}>
                Change Password
              </button>
            </div>

            <div style={{
              padding: '1rem',
              backgroundColor: 'white',
              borderRadius: '4px',
              marginBottom: '1rem',
              border: '1px solid #ddd'
            }}>
              <h4 style={{ margin: '0 0 0.5rem 0', color: '#2c3e50' }}>Two-Factor Authentication</h4>
              <p style={{ color: '#7f8c8d' }}>Add an extra layer of security to your account.</p>
              <button className="btn-action" style={{ marginTop: '0.5rem', backgroundColor: '#27ae60' }}>
                Enable 2FA
              </button>
            </div>

            <div style={{
              padding: '1rem',
              backgroundColor: 'white',
              borderRadius: '4px',
              border: '1px solid #ddd'
            }}>
              <h4 style={{ margin: '0 0 0.5rem 0', color: '#2c3e50' }}>Active Sessions</h4>
              <p style={{ color: '#7f8c8d' }}>Manage your active login sessions across devices.</p>
              <button className="btn-action" style={{ marginTop: '0.5rem', backgroundColor: '#e74c3c' }}>
                Manage Sessions
              </button>
            </div>
          </div>
        </div>
      )}

      {activeTab === 'general' && (
        <div style={{
          padding: '2rem',
          backgroundColor: '#f8f9fa',
          borderRadius: '4px',
        }}>
          <h3 style={{ color: '#2c3e50' }}>General Settings</h3>
          <div style={{ marginTop: '1rem' }}>
            <div style={{
              padding: '1rem',
              backgroundColor: 'white',
              borderRadius: '4px',
              marginBottom: '1rem',
              border: '1px solid #ddd'
            }}>
              <h4 style={{ margin: '0 0 0.5rem 0', color: '#2c3e50' }}>Language</h4>
              <select style={{
                padding: '0.5rem',
                border: '1px solid #ddd',
                borderRadius: '4px',
                marginTop: '0.5rem'
              }}>
                <option>English</option>
                <option>Spanish</option>
                <option>French</option>
                <option>German</option>
              </select>
            </div>

            <div style={{
              padding: '1rem',
              backgroundColor: 'white',
              borderRadius: '4px',
              marginBottom: '1rem',
              border: '1px solid #ddd'
            }}>
              <h4 style={{ margin: '0 0 0.5rem 0', color: '#2c3e50' }}>Timezone</h4>
              <select style={{
                padding: '0.5rem',
                border: '1px solid #ddd',
                borderRadius: '4px',
                marginTop: '0.5rem'
              }}>
                <option>UTC-5 (EST)</option>
                <option>UTC-6 (CST)</option>
                <option>UTC-7 (MST)</option>
                <option>UTC-8 (PST)</option>
              </select>
            </div>

            <div style={{
              padding: '1rem',
              backgroundColor: 'white',
              borderRadius: '4px',
              border: '1px solid #ddd'
            }}>
              <h4 style={{ margin: '0 0 0.5rem 0', color: '#2c3e50' }}>Notifications</h4>
              <label style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginTop: '0.5rem' }}>
                <input type="checkbox" defaultChecked />
                <span>Email notifications for new appointments</span>
              </label>
              <label style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginTop: '0.5rem' }}>
                <input type="checkbox" defaultChecked />
                <span>SMS reminders for consultations</span>
              </label>
            </div>
          </div>
        </div>
      )}
    </div>
  );
};
