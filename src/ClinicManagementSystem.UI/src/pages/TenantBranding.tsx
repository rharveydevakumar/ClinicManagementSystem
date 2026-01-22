import { useState, useEffect } from 'react';
import { useBrandingStore } from '../store/branding';
import { apiClient } from '../api/client';
import './Pages.css';

export const TenantBranding = () => {
  const { branding, loading, error, fetchBranding, updateBranding } = useBrandingStore();
  const [formData, setFormData] = useState<any>(branding || {});
  const [saveError, setSaveError] = useState('');
  const [saveSuccess, setSaveSuccess] = useState('');
  const [saving, setSaving] = useState(false);
  const [logoPreview, setLogoPreview] = useState<string | null>(branding?.logoUrl || null);
  const [faviconPreview, setFaviconPreview] = useState<string | null>(branding?.faviconUrl || null);

  useEffect(() => {
    fetchBranding();
  }, []);

  useEffect(() => {
    if (branding) {
      setFormData(branding);
      setLogoPreview(branding.logoUrl);
      setFaviconPreview(branding.faviconUrl);
    }
  }, [branding]);

  const handleChange = (
    e: React.ChangeEvent<HTMLInputElement | HTMLTextAreaElement | HTMLSelectElement>
  ) => {
    const { name, value, type } = e.target;
    setFormData({
      ...formData,
      [name]: type === 'checkbox' ? (e.target as HTMLInputElement).checked : value,
    });
  };

  const handleLogoUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onloadend = () => {
      setLogoPreview(reader.result as string);
    };
    reader.readAsDataURL(file);

    try {
      const result = await apiClient.uploadTenantLogo(file);
      setFormData({ ...formData, logoUrl: result.data.url });
      setSaveSuccess('Logo uploaded successfully!');
    } catch (err: any) {
      setSaveError('Failed to upload logo');
    }
  };

  const handleFaviconUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const file = e.target.files?.[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onloadend = () => {
      setFaviconPreview(reader.result as string);
    };
    reader.readAsDataURL(file);

    try {
      const result = await apiClient.uploadTenantFavicon(file);
      setFormData({ ...formData, faviconUrl: result.data.url });
      setSaveSuccess('Favicon uploaded successfully!');
    } catch (err: any) {
      setSaveError('Failed to upload favicon');
    }
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();
    setSaveError('');
    setSaveSuccess('');
    setSaving(true);

    try {
      await updateBranding(formData);
      setSaveSuccess('Branding settings updated successfully!');
    } catch (err: any) {
      setSaveError(err.message || 'Failed to update branding');
    } finally {
      setSaving(false);
    }
  };

  if (loading) {
    return <div className="page-container"><p>Loading branding configuration...</p></div>;
  }

  return (
    <div className="page-container">
      <h1>Clinic Branding & Settings</h1>

      {error && <div className="error">{error}</div>}
      {saveError && <div className="error">{saveError}</div>}
      {saveSuccess && <div className="success">{saveSuccess}</div>}

      <form onSubmit={handleSubmit} style={{ maxWidth: '900px' }}>
        {/* Clinic Information */}
        <div style={{ marginBottom: '2rem' }}>
          <h3 style={{ color: '#2c3e50', borderBottom: '2px solid #9333ea', paddingBottom: '0.5rem' }}>
            Clinic Information
          </h3>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem' }}>
            <div className="form-group">
              <label htmlFor="clinicName">Clinic Name</label>
              <input
                id="clinicName"
                name="clinicName"
                type="text"
                value={formData.clinicName || ''}
                onChange={handleChange}
                placeholder="Enter clinic name"
              />
            </div>
            <div className="form-group">
              <label htmlFor="phoneNumber">Phone Number</label>
              <input
                id="phoneNumber"
                name="phoneNumber"
                type="tel"
                value={formData.phoneNumber || ''}
                onChange={handleChange}
                placeholder="Enter phone number"
              />
            </div>
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem' }}>
            <div className="form-group">
              <label htmlFor="email">Email</label>
              <input
                id="email"
                name="email"
                type="email"
                value={formData.email || ''}
                onChange={handleChange}
                placeholder="Enter email"
              />
            </div>
            <div className="form-group">
              <label htmlFor="website">Website</label>
              <input
                id="website"
                name="website"
                type="url"
                value={formData.website || ''}
                onChange={handleChange}
                placeholder="Enter website URL"
              />
            </div>
          </div>

          <div className="form-group">
            <label htmlFor="address">Address</label>
            <input
              id="address"
              name="address"
              type="text"
              value={formData.address || ''}
              onChange={handleChange}
              placeholder="Enter address"
            />
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(4, 1fr)', gap: '1rem' }}>
            <div className="form-group">
              <label htmlFor="city">City</label>
              <input
                id="city"
                name="city"
                type="text"
                value={formData.city || ''}
                onChange={handleChange}
                placeholder="City"
              />
            </div>
            <div className="form-group">
              <label htmlFor="state">State</label>
              <input
                id="state"
                name="state"
                type="text"
                value={formData.state || ''}
                onChange={handleChange}
                placeholder="State"
              />
            </div>
            <div className="form-group">
              <label htmlFor="zipCode">Zip Code</label>
              <input
                id="zipCode"
                name="zipCode"
                type="text"
                value={formData.zipCode || ''}
                onChange={handleChange}
                placeholder="Zip Code"
              />
            </div>
            <div className="form-group">
              <label htmlFor="country">Country</label>
              <input
                id="country"
                name="country"
                type="text"
                value={formData.country || ''}
                onChange={handleChange}
                placeholder="Country"
              />
            </div>
          </div>
        </div>

        {/* Branding Assets */}
        <div style={{ marginBottom: '2rem' }}>
          <h3 style={{ color: '#2c3e50', borderBottom: '2px solid #9333ea', paddingBottom: '0.5rem' }}>
            Branding Assets
          </h3>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '2rem' }}>
            <div>
              <label style={{ display: 'block', marginBottom: '0.5rem', fontWeight: 'bold', color: '#2c3e50' }}>
                Logo
              </label>
              {logoPreview && (
                <img
                  src={logoPreview}
                  alt="Logo Preview"
                  style={{
                    maxWidth: '150px',
                    maxHeight: '100px',
                    marginBottom: '1rem',
                    border: '1px solid #ddd',
                    borderRadius: '4px',
                    padding: '0.5rem',
                  }}
                />
              )}
              <input
                type="file"
                accept="image/*"
                onChange={handleLogoUpload}
                style={{ display: 'block', marginBottom: '0.5rem' }}
              />
              <p style={{ fontSize: '0.85rem', color: '#7f8c8d' }}>
                Recommended size: 300x100px
              </p>
            </div>

            <div>
              <label style={{ display: 'block', marginBottom: '0.5rem', fontWeight: 'bold', color: '#2c3e50' }}>
                Favicon
              </label>
              {faviconPreview && (
                <img
                  src={faviconPreview}
                  alt="Favicon Preview"
                  style={{
                    maxWidth: '64px',
                    maxHeight: '64px',
                    marginBottom: '1rem',
                    border: '1px solid #ddd',
                    borderRadius: '4px',
                    padding: '0.5rem',
                  }}
                />
              )}
              <input
                type="file"
                accept="image/*"
                onChange={handleFaviconUpload}
                style={{ display: 'block', marginBottom: '0.5rem' }}
              />
              <p style={{ fontSize: '0.85rem', color: '#7f8c8d' }}>
                Recommended size: 64x64px (ICO or PNG)
              </p>
            </div>
          </div>
        </div>

        {/* Color Scheme */}
        <div style={{ marginBottom: '2rem' }}>
          <h3 style={{ color: '#2c3e50', borderBottom: '2px solid #9333ea', paddingBottom: '0.5rem' }}>
            Color Scheme
          </h3>

          <div style={{ display: 'grid', gridTemplateColumns: 'repeat(3, 1fr)', gap: '1rem' }}>
            <div className="form-group">
              <label htmlFor="primaryColor">Primary Color</label>
              <div style={{ display: 'flex', gap: '0.5rem', alignItems: 'center' }}>
                <input
                  id="primaryColor"
                  name="primaryColor"
                  type="color"
                  value={formData.primaryColor || '#9333ea'}
                  onChange={handleChange}
                  style={{ width: '60px', height: '40px', cursor: 'pointer' }}
                />
                <input
                  type="text"
                  value={formData.primaryColor || '#9333ea'}
                  readOnly
                  style={{ flex: 1, padding: '0.5rem', border: '1px solid #ddd', borderRadius: '4px' }}
                />
              </div>
            </div>

            <div className="form-group">
              <label htmlFor="secondaryColor">Secondary Color</label>
              <div style={{ display: 'flex', gap: '0.5rem', alignItems: 'center' }}>
                <input
                  id="secondaryColor"
                  name="secondaryColor"
                  type="color"
                  value={formData.secondaryColor || '#6366f1'}
                  onChange={handleChange}
                  style={{ width: '60px', height: '40px', cursor: 'pointer' }}
                />
                <input
                  type="text"
                  value={formData.secondaryColor || '#6366f1'}
                  readOnly
                  style={{ flex: 1, padding: '0.5rem', border: '1px solid #ddd', borderRadius: '4px' }}
                />
              </div>
            </div>

            <div className="form-group">
              <label htmlFor="accentColor">Accent Color</label>
              <div style={{ display: 'flex', gap: '0.5rem', alignItems: 'center' }}>
                <input
                  id="accentColor"
                  name="accentColor"
                  type="color"
                  value={formData.accentColor || '#ec4899'}
                  onChange={handleChange}
                  style={{ width: '60px', height: '40px', cursor: 'pointer' }}
                />
                <input
                  type="text"
                  value={formData.accentColor || '#ec4899'}
                  readOnly
                  style={{ flex: 1, padding: '0.5rem', border: '1px solid #ddd', borderRadius: '4px' }}
                />
              </div>
            </div>
          </div>

          <div style={{
            display: 'grid',
            gridTemplateColumns: 'repeat(3, 1fr)',
            gap: '1rem',
            marginTop: '1rem',
            padding: '1rem',
            backgroundColor: '#f8f9fa',
            borderRadius: '8px',
          }}>
            <div style={{
              padding: '1rem',
              backgroundColor: formData.primaryColor || '#9333ea',
              borderRadius: '4px',
              color: 'white',
              textAlign: 'center',
              fontWeight: 'bold',
            }}>
              Primary
            </div>
            <div style={{
              padding: '1rem',
              backgroundColor: formData.secondaryColor || '#6366f1',
              borderRadius: '4px',
              color: 'white',
              textAlign: 'center',
              fontWeight: 'bold',
            }}>
              Secondary
            </div>
            <div style={{
              padding: '1rem',
              backgroundColor: formData.accentColor || '#ec4899',
              borderRadius: '4px',
              color: 'white',
              textAlign: 'center',
              fontWeight: 'bold',
            }}>
              Accent
            </div>
          </div>
        </div>

        {/* Custom Domain */}
        <div style={{ marginBottom: '2rem' }}>
          <h3 style={{ color: '#2c3e50', borderBottom: '2px solid #9333ea', paddingBottom: '0.5rem' }}>
            Custom Domain
          </h3>

          <div className="form-group">
            <label style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginBottom: '1rem' }}>
              <input
                type="checkbox"
                name="enableCustomDomain"
                checked={formData.enableCustomDomain || false}
                onChange={handleChange}
                style={{ width: 'auto' }}
              />
              <span>Enable Custom Domain</span>
            </label>
          </div>

          {formData.enableCustomDomain && (
            <div className="form-group">
              <label htmlFor="customDomain">Custom Domain URL</label>
              <input
                id="customDomain"
                name="customDomain"
                type="text"
                value={formData.customDomain || ''}
                onChange={handleChange}
                placeholder="e.g., clinic.yourdomain.com"
              />
              <p style={{ fontSize: '0.85rem', color: '#7f8c8d', marginTop: '0.5rem' }}>
                Configure your DNS records to point to our server
              </p>
            </div>
          )}
        </div>

        {/* Footer Text */}
        <div style={{ marginBottom: '2rem' }}>
          <h3 style={{ color: '#2c3e50', borderBottom: '2px solid #9333ea', paddingBottom: '0.5rem' }}>
            Footer & Miscellaneous
          </h3>

          <div className="form-group">
            <label htmlFor="footerText">Footer Text</label>
            <textarea
              id="footerText"
              name="footerText"
              value={formData.footerText || ''}
              onChange={handleChange}
              placeholder="Enter footer text"
              rows={3}
            />
          </div>
        </div>

        <div style={{ display: 'flex', gap: '1rem', marginTop: '2rem' }}>
          <button
            type="submit"
            disabled={saving}
            className="btn-action"
            style={{
              flex: 1,
              cursor: saving ? 'not-allowed' : 'pointer',
              opacity: saving ? 0.6 : 1,
            }}
          >
            {saving ? 'Saving...' : 'Save Branding Settings'}
          </button>
        </div>
      </form>
    </div>
  );
};
