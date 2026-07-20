import { Outlet, Navigate, NavLink, useLocation } from 'react-router-dom';
import { useAuthStore } from '../store/authStore';
import { FiLogOut, FiMenu, FiX, FiHome, FiUsers, FiBriefcase, FiSettings, FiShield, FiActivity } from 'react-icons/fi';
import { useState } from 'react';
import './MainLayout.css';

const MainLayout = () => {
  const [sidebarOpen, setSidebarOpen] = useState(false);
  const { user, logout, hasPermission } = useAuthStore();
  const location = useLocation();

  if (!user) {
    return <Navigate to="/login" replace />;
  }

  const handleLogout = () => {
    logout();
  };

    const navItems = [
      { name: 'Dashboard', path: '/', icon: <FiHome />, permission: 'Dashboard.View' },
      { name: 'Departments', path: '/departments', icon: <FiBriefcase />, permission: 'Department.View' },
      { name: 'Employees', path: '/employees', icon: <FiUsers />, permission: 'Employee.View' },
      { name: 'Users', path: '/users', icon: <FiUsers />, permission: 'User.View' },
      { name: 'Roles & Permissions', path: '/roles', icon: <FiShield />, permission: 'Role.View' },
      { name: 'Audit Logs', path: '/audit-logs', icon: <FiActivity />, permission: 'AuditLog.View' },
      { name: 'System Settings', path: '/settings', icon: <FiSettings />, permission: 'Setting.View' },
    ];

  return (
    <div className="main-layout">
      {/* Mobile sidebar overlay */}
      {sidebarOpen && (
        <div className="sidebar-overlay" onClick={() => setSidebarOpen(false)}></div>
      )}

      {/* Sidebar */}
      <aside className={`sidebar ${sidebarOpen ? 'open' : ''}`}>
        <div className="sidebar-header">
          <div className="sidebar-logo">
            <svg viewBox="0 0 24 24" fill="none" stroke="currentColor" strokeWidth="2" strokeLinecap="round" strokeLinejoin="round">
              <rect x="3" y="3" width="18" height="18" rx="2" ry="2"></rect>
              <line x1="3" y1="9" x2="21" y2="9"></line>
              <line x1="9" y1="21" x2="9" y2="9"></line>
            </svg>
            <span>EMS Portal</span>
          </div>
          <button className="mobile-close-btn" onClick={() => setSidebarOpen(false)}>
            <FiX size={24} />
          </button>
        </div>

        <div className="sidebar-nav">
          {navItems.map((item) => {
            // Check permission before rendering menu item
            if (item.permission && !hasPermission(item.permission)) return null;
            
            return (
              <NavLink 
                key={item.path} 
                to={item.path} 
                className={({ isActive }) => `nav-item ${isActive ? 'active' : ''}`}
                onClick={() => setSidebarOpen(false)}
              >
                {item.icon}
                <span>{item.name}</span>
              </NavLink>
            );
          })}
        </div>

        <div className="sidebar-footer">
          <div className="user-info">
            <div className="user-avatar">{user.username.charAt(0).toUpperCase()}</div>
            <div className="user-details">
              <div className="user-name">{user.username}</div>
              <div className="user-role">{user.role}</div>
            </div>
          </div>
          <button className="logout-btn" onClick={handleLogout} title="Logout">
            <FiLogOut size={20} />
          </button>
        </div>
      </aside>

      {/* Main Content */}
      <main className="main-content">
        <header className="top-header">
          <button className="mobile-menu-btn" onClick={() => setSidebarOpen(true)}>
            <FiMenu size={24} />
          </button>
          <div className="header-title">
            <h2>{navItems.find(item => item.path === location.pathname)?.name || 'Dashboard'}</h2>
          </div>
        </header>

        <div className="page-content">
          <Outlet />
        </div>
      </main>
    </div>
  );
};

export default MainLayout;
