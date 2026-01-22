import { Link, NavLink, useNavigate } from 'react-router-dom';
import { useAuthStore } from '../store/auth';
import { useBrandingStore } from '../store/branding';
import './Layout.css';
import { useEffect, useState, useRef } from 'react';

export const Layout = ({ children }: { children: React.ReactNode }) => {
  const { user, logout } = useAuthStore();
  const { branding, fetchBranding } = useBrandingStore();
  const navigate = useNavigate();
  const [openDropdown, setOpenDropdown] = useState<string | null>(null);
  const navRef = useRef<HTMLElement>(null);

  useEffect(() => {
    fetchBranding();
  }, []);

  // Close dropdown when clicking outside
  useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (navRef.current && !navRef.current.contains(event.target as Node)) {
        setOpenDropdown(null);
      }
    };

    document.addEventListener('mousedown', handleClickOutside);
    return () => document.removeEventListener('mousedown', handleClickOutside);
  }, []);

  const handleLogout = () => {
    logout();
    navigate('/login');
  };

  const toggleDropdown = (menu: string) => {
    setOpenDropdown(openDropdown === menu ? null : menu);
  };

  return (
    <div className="layout">
      <header className="header">
        <div className="header-content">
          <Link to="/" className="logo">
            {branding?.logoUrl ? (
              <img src={branding.logoUrl} alt={branding?.clinicName || 'Logo'} />
            ) : (
              <span>{branding?.clinicName || 'Clinic Management System'}</span>
            )}
          </Link>
          <nav className="nav" ref={navRef}>
            {user ? (
              <>
                <NavLink to="/dashboard">Dashboard</NavLink>

                {/* SuperAdmin - Hospitals */}
                {user.role === 'SuperAdmin' && (
                  <div className={`dropdown ${openDropdown === 'hospitals' ? 'dropdown--open' : ''}`}>
                    <button
                      className="dropdown-toggle"
                      onClick={() => toggleDropdown('hospitals')}
                    >
                      Hospitals <span className="dropdown-arrow">▼</span>
                    </button>
                    {openDropdown === 'hospitals' && (
                      <div className="dropdown-menu">
                        <NavLink to="/hospitals" onClick={() => setOpenDropdown(null)}>View Hospitals</NavLink>
                        <NavLink to="/hospitals" onClick={() => setOpenDropdown(null)}>+ Add Hospital</NavLink>
                        <NavLink to="/hospitals" onClick={() => setOpenDropdown(null)}>Manage Settings</NavLink>
                      </div>
                    )}
                  </div>
                )}

                {/* Doctor Management */}
                <div className={`dropdown ${openDropdown === 'doctors' ? 'dropdown--open' : ''}`}>
                  <button
                    className="dropdown-toggle"
                    onClick={() => toggleDropdown('doctors')}
                  >
                    Doctors <span className="dropdown-arrow">▼</span>
                  </button>
                  {openDropdown === 'doctors' && (
                    <div className="dropdown-menu">
                      <NavLink to="/doctors" onClick={() => setOpenDropdown(null)}>View Doctors</NavLink>
                      <NavLink to="/doctors" onClick={() => setOpenDropdown(null)}>+ Add Doctor</NavLink>
                      <NavLink to="/doctor-appointments" onClick={() => setOpenDropdown(null)}>Doctor Schedule</NavLink>
                    </div>
                  )}
                </div>

                {/* Patient Management */}
                <div className={`dropdown ${openDropdown === 'patients' ? 'dropdown--open' : ''}`}>
                  <button
                    className="dropdown-toggle"
                    onClick={() => toggleDropdown('patients')}
                  >
                    Patients <span className="dropdown-arrow">▼</span>
                  </button>
                  {openDropdown === 'patients' && (
                    <div className="dropdown-menu">
                      <NavLink to="/appointments" onClick={() => setOpenDropdown(null)}>Appointments</NavLink>
                      <NavLink to="/consultations" onClick={() => setOpenDropdown(null)}>Consultations</NavLink>
                      <NavLink to="/prescriptions" onClick={() => setOpenDropdown(null)}>Prescriptions</NavLink>
                    </div>
                  )}
                </div>

                {/* Billing */}
                <NavLink to="/billing">Billing</NavLink>

                {/* Inventory */}
                <div className={`dropdown ${openDropdown === 'inventory' ? 'dropdown--open' : ''}`}>
                  <button
                    className="dropdown-toggle"
                    onClick={() => toggleDropdown('inventory')}
                  >
                    Inventory <span className="dropdown-arrow">▼</span>
                  </button>
                  {openDropdown === 'inventory' && (
                    <div className="dropdown-menu">
                      <NavLink to="/inventory" onClick={() => setOpenDropdown(null)}>View Stock</NavLink>
                      <NavLink to="/inventory" onClick={() => setOpenDropdown(null)}>+ Add Item</NavLink>
                      <NavLink to="/inventory" onClick={() => setOpenDropdown(null)}>Low Stock Alerts</NavLink>
                    </div>
                  )}
                </div>

                {/* Admin */}
                <div className={`dropdown ${openDropdown === 'admin' ? 'dropdown--open' : ''}`}>
                  <button
                    className="dropdown-toggle"
                    onClick={() => toggleDropdown('admin')}
                  >
                    Admin <span className="dropdown-arrow">▼</span>
                  </button>
                  {openDropdown === 'admin' && (
                    <div className="dropdown-menu">
                      <NavLink to="/attendance" onClick={() => setOpenDropdown(null)}>Attendance</NavLink>
                      <NavLink to="/reports" onClick={() => setOpenDropdown(null)}>Reports</NavLink>
                      <NavLink to="/tenant-branding" onClick={() => setOpenDropdown(null)}>Branding</NavLink>
                      <NavLink to="/settings" onClick={() => setOpenDropdown(null)}>Settings</NavLink>
                    </div>
                  )}
                </div>
              </>
            ) : (
              <>
                <NavLink to="/login">Login</NavLink>
                <NavLink to="/register">Register</NavLink>
              </>
            )}
          </nav>
          {user && (
            <div className="user-info">
              <span className="user-name">{user.firstName} {user.lastName}</span>
              <span className="user-role">{user.role}</span>
              <button onClick={handleLogout} className="btn-logout">
                Logout
              </button>
            </div>
          )}
        </div>
      </header>
      <main className="main-content">{children}</main>
      <footer className="footer">
        <p>{branding?.footerText || '© 2026 Clinic Management System. All rights reserved.'}</p>
      </footer>
    </div>
  );
};
