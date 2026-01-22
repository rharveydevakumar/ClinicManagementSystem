import { useState, useEffect } from 'react';
import { apiClient } from '../api/client';
import './Pages.css';

interface DrugForm {
  drugName: string;
  genericName: string;
  drugType: string;
  strength: string;
  manufacturer: string;
  defaultDosage: string;
  defaultDuration: string;
  defaultInstructions: string;
  quantityInStock: string;
  minimumStockLevel: string;
  unitPrice: string;
}

interface Drug {
  drugId: string;
  drugName: string;
  genericName?: string;
  drugType?: string;
  strength?: string;
  manufacturer?: string;
  quantityInStock: number;
  minimumStockLevel: number;
  unitPrice: number;
  stockStatus: string;
}

export const Inventory = () => {
  const [drugs, setDrugs] = useState<Drug[]>([]);
  const [loading, setLoading] = useState(true);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [showForm, setShowForm] = useState(false);
  const [searchTerm, setSearchTerm] = useState('');
  const [filterStatus, setFilterStatus] = useState('all');

  const [formData, setFormData] = useState<DrugForm>({
    drugName: '',
    genericName: '',
    drugType: 'Tablet',
    strength: '',
    manufacturer: '',
    defaultDosage: '',
    defaultDuration: '',
    defaultInstructions: '',
    quantityInStock: '',
    minimumStockLevel: '10',
    unitPrice: '',
  });

  const drugTypes = ['Tablet', 'Capsule', 'Syrup', 'Injection', 'Ointment', 'Liquid', 'Powder'];

  useEffect(() => {
    fetchDrugs();
  }, []);

  const fetchDrugs = async () => {
    try {
      setLoading(true);
      const response = await apiClient.getAllDrugs();
      setDrugs(response.data || []);
      setError('');
    } catch (err: any) {
      setError(err.message || 'Failed to load drugs');
    } finally {
      setLoading(false);
    }
  };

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

    if (!formData.drugName.trim()) {
      setError('Drug name is required');
      return;
    }

    try {
      await apiClient.createDrug({
        drugName: formData.drugName,
        genericName: formData.genericName,
        drugType: formData.drugType,
        strength: formData.strength,
        manufacturer: formData.manufacturer,
        defaultDosage: formData.defaultDosage,
        defaultDuration: formData.defaultDuration,
        defaultInstructions: formData.defaultInstructions,
        quantityInStock: parseInt(formData.quantityInStock) || 0,
        minimumStockLevel: parseInt(formData.minimumStockLevel) || 10,
        unitPrice: parseFloat(formData.unitPrice) || 0,
      });

      setSuccess('Drug added successfully!');
      setFormData({
        drugName: '',
        genericName: '',
        drugType: 'Tablet',
        strength: '',
        manufacturer: '',
        defaultDosage: '',
        defaultDuration: '',
        defaultInstructions: '',
        quantityInStock: '',
        minimumStockLevel: '10',
        unitPrice: '',
      });
      setShowForm(false);
      fetchDrugs();
    } catch (err: any) {
      setError(err.message || 'Failed to add drug');
    }
  };

  const filteredDrugs = drugs.filter(drug => {
    const matchesSearch =
      drug.drugName.toLowerCase().includes(searchTerm.toLowerCase()) ||
      drug.genericName?.toLowerCase().includes(searchTerm.toLowerCase());

    const matchesStatus =
      filterStatus === 'all' ||
      (filterStatus === 'low' && drug.quantityInStock <= drug.minimumStockLevel) ||
      (filterStatus === 'good' && drug.quantityInStock > drug.minimumStockLevel);

    return matchesSearch && matchesStatus;
  });

  const getStockStatusColor = (quantity: number, minimum: number) => {
    if (quantity <= minimum) return '#e74c3c';
    if (quantity <= minimum * 1.5) return '#f39c12';
    return '#27ae60';
  };

  const getStockStatusLabel = (quantity: number, minimum: number) => {
    if (quantity <= minimum) return 'Critical';
    if (quantity <= minimum * 1.5) return 'Low';
    return 'Good';
  };

  return (
    <div className="page-container">
      <h1>Inventory Management</h1>

      <div style={{ marginBottom: '1.5rem', display: 'flex', gap: '1rem', alignItems: 'center' }}>
        <button
          className="btn-action"
          onClick={() => setShowForm(!showForm)}
        >
          {showForm ? 'Cancel' : '+ Add Drug'}
        </button>

        <input
          type="text"
          placeholder="Search drugs..."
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
          value={filterStatus}
          onChange={(e) => setFilterStatus(e.target.value)}
          style={{
            padding: '0.5rem',
            borderRadius: '4px',
            border: '1px solid #ddd',
          }}
        >
          <option value="all">All Stocks</option>
          <option value="good">Good Stock</option>
          <option value="low">Low Stock</option>
        </select>
      </div>

      {success && <div className="success">{success}</div>}
      {error && <div className="error">{error}</div>}

      {showForm && (
        <div className="form-container">
          <h2>Add New Drug</h2>
          <form onSubmit={handleSubmit}>
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '1rem' }}>
              <div className="form-group">
                <label htmlFor="drugName">Drug Name *</label>
                <input
                  id="drugName"
                  name="drugName"
                  type="text"
                  value={formData.drugName}
                  onChange={handleChange}
                  placeholder="e.g., Aspirin"
                  required
                />
              </div>

              <div className="form-group">
                <label htmlFor="genericName">Generic Name</label>
                <input
                  id="genericName"
                  name="genericName"
                  type="text"
                  value={formData.genericName}
                  onChange={handleChange}
                  placeholder="e.g., Acetylsalicylic Acid"
                />
              </div>

              <div className="form-group">
                <label htmlFor="drugType">Drug Type</label>
                <select
                  id="drugType"
                  name="drugType"
                  value={formData.drugType}
                  onChange={handleChange}
                >
                  {drugTypes.map(type => (
                    <option key={type} value={type}>{type}</option>
                  ))}
                </select>
              </div>

              <div className="form-group">
                <label htmlFor="strength">Strength</label>
                <input
                  id="strength"
                  name="strength"
                  type="text"
                  value={formData.strength}
                  onChange={handleChange}
                  placeholder="e.g., 500mg"
                />
              </div>

              <div className="form-group">
                <label htmlFor="manufacturer">Manufacturer</label>
                <input
                  id="manufacturer"
                  name="manufacturer"
                  type="text"
                  value={formData.manufacturer}
                  onChange={handleChange}
                  placeholder="e.g., Pharma Company"
                />
              </div>

              <div className="form-group">
                <label htmlFor="defaultDosage">Default Dosage</label>
                <input
                  id="defaultDosage"
                  name="defaultDosage"
                  type="text"
                  value={formData.defaultDosage}
                  onChange={handleChange}
                  placeholder="e.g., 1-0-1"
                />
              </div>

              <div className="form-group">
                <label htmlFor="defaultDuration">Default Duration</label>
                <input
                  id="defaultDuration"
                  name="defaultDuration"
                  type="text"
                  value={formData.defaultDuration}
                  onChange={handleChange}
                  placeholder="e.g., 5 days"
                />
              </div>

              <div className="form-group">
                <label htmlFor="defaultInstructions">Instructions</label>
                <input
                  id="defaultInstructions"
                  name="defaultInstructions"
                  type="text"
                  value={formData.defaultInstructions}
                  onChange={handleChange}
                  placeholder="e.g., After food"
                />
              </div>

              <div className="form-group">
                <label htmlFor="quantityInStock">Quantity in Stock *</label>
                <input
                  id="quantityInStock"
                  name="quantityInStock"
                  type="number"
                  value={formData.quantityInStock}
                  onChange={handleChange}
                  placeholder="0"
                  min="0"
                  required
                />
              </div>

              <div className="form-group">
                <label htmlFor="minimumStockLevel">Minimum Stock Level</label>
                <input
                  id="minimumStockLevel"
                  name="minimumStockLevel"
                  type="number"
                  value={formData.minimumStockLevel}
                  onChange={handleChange}
                  placeholder="10"
                  min="1"
                />
              </div>

              <div className="form-group">
                <label htmlFor="unitPrice">Unit Price ($)</label>
                <input
                  id="unitPrice"
                  name="unitPrice"
                  type="number"
                  value={formData.unitPrice}
                  onChange={handleChange}
                  placeholder="0.00"
                  step="0.01"
                  min="0"
                />
              </div>
            </div>

            <div style={{ marginTop: '1.5rem', display: 'flex', gap: '0.5rem' }}>
              <button type="submit" className="btn-action">Add Drug</button>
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
        <div style={{ textAlign: 'center', padding: '2rem' }}>Loading...</div>
      ) : filteredDrugs.length === 0 ? (
        <div style={{ textAlign: 'center', padding: '2rem', color: '#666' }}>
          No drugs found
        </div>
      ) : (
        <div style={{
          overflowX: 'auto',
          backgroundColor: '#fff',
          borderRadius: '8px',
          boxShadow: '0 2px 4px rgba(0,0,0,0.1)',
        }}>
          <table style={{ width: '100%', borderCollapse: 'collapse' }}>
            <thead>
              <tr style={{ backgroundColor: '#f8f9fa', borderBottom: '2px solid #ddd' }}>
                <th style={{ padding: '1rem', textAlign: 'left' }}>Drug Name</th>
                <th style={{ padding: '1rem', textAlign: 'left' }}>Generic Name</th>
                <th style={{ padding: '1rem', textAlign: 'left' }}>Type</th>
                <th style={{ padding: '1rem', textAlign: 'left' }}>Strength</th>
                <th style={{ padding: '1rem', textAlign: 'center' }}>Stock</th>
                <th style={{ padding: '1rem', textAlign: 'center' }}>Min Level</th>
                <th style={{ padding: '1rem', textAlign: 'center' }}>Status</th>
                <th style={{ padding: '1rem', textAlign: 'right' }}>Unit Price</th>
              </tr>
            </thead>
            <tbody>
              {filteredDrugs.map(drug => (
                <tr key={drug.drugId} style={{ borderBottom: '1px solid #eee' }}>
                  <td style={{ padding: '1rem', fontWeight: '500' }}>{drug.drugName}</td>
                  <td style={{ padding: '1rem', fontSize: '0.9rem', color: '#666' }}>
                    {drug.genericName || '-'}
                  </td>
                  <td style={{ padding: '1rem', fontSize: '0.9rem' }}>{drug.drugType || '-'}</td>
                  <td style={{ padding: '1rem', fontSize: '0.9rem' }}>{drug.strength || '-'}</td>
                  <td style={{ padding: '1rem', textAlign: 'center', fontWeight: '500' }}>
                    {drug.quantityInStock}
                  </td>
                  <td style={{ padding: '1rem', textAlign: 'center' }}>{drug.minimumStockLevel}</td>
                  <td style={{ padding: '1rem', textAlign: 'center' }}>
                    <span
                      style={{
                        backgroundColor: getStockStatusColor(drug.quantityInStock, drug.minimumStockLevel),
                        color: '#fff',
                        padding: '0.25rem 0.75rem',
                        borderRadius: '20px',
                        fontSize: '0.85rem',
                        fontWeight: '500',
                      }}
                    >
                      {getStockStatusLabel(drug.quantityInStock, drug.minimumStockLevel)}
                    </span>
                  </td>
                  <td style={{ padding: '1rem', textAlign: 'right' }}>
                    ${drug.unitPrice.toFixed(2)}
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      )}

      <div style={{
        marginTop: '2rem',
        padding: '1rem',
        backgroundColor: '#f8f9fa',
        borderRadius: '8px',
      }}>
        <h3>Summary</h3>
        <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fit, minmax(200px, 1fr))', gap: '1rem' }}>
          <div>
            <p style={{ color: '#666', margin: 0 }}>Total Drugs</p>
            <p style={{ fontSize: '1.5rem', fontWeight: 'bold', margin: '0.5rem 0 0' }}>
              {drugs.length}
            </p>
          </div>
          <div>
            <p style={{ color: '#666', margin: 0 }}>Total Value</p>
            <p style={{ fontSize: '1.5rem', fontWeight: 'bold', margin: '0.5rem 0 0' }}>
              ${drugs.reduce((sum, d) => sum + (d.quantityInStock * d.unitPrice), 0).toFixed(2)}
            </p>
          </div>
          <div>
            <p style={{ color: '#666', margin: 0 }}>Low Stock Items</p>
            <p style={{ fontSize: '1.5rem', fontWeight: 'bold', margin: '0.5rem 0 0', color: '#f39c12' }}>
              {drugs.filter(d => d.quantityInStock <= d.minimumStockLevel * 1.5).length}
            </p>
          </div>
          <div>
            <p style={{ color: '#666', margin: 0 }}>Critical Stock</p>
            <p style={{ fontSize: '1.5rem', fontWeight: 'bold', margin: '0.5rem 0 0', color: '#e74c3c' }}>
              {drugs.filter(d => d.quantityInStock <= d.minimumStockLevel).length}
            </p>
          </div>
        </div>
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
            backgroundColor: '#27ae60',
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
            e.currentTarget.style.backgroundColor = '#229954';
            e.currentTarget.style.transform = 'scale(1.1)';
          }}
          onMouseLeave={(e) => {
            e.currentTarget.style.backgroundColor = '#27ae60';
            e.currentTarget.style.transform = 'scale(1)';
          }}
          title="Add New Drug"
        >
          +
        </button>
      )}
    </div>
  );
};
