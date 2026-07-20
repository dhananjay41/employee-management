import { useState, useEffect } from 'react';
import { useAuthStore } from '../../store/authStore';
import { dashboardService } from '../../api/dashboardService';
import { FiUsers, FiBriefcase, FiUserCheck, FiActivity } from 'react-icons/fi';
import toast from 'react-hot-toast';
import dayjs from 'dayjs';
import './Dashboard.css';

const Dashboard = () => {
  const { user } = useAuthStore();
  const [isLoading, setIsLoading] = useState(true);
  const [stats, setStats] = useState({
    totalEmployees: 0,
    totalDepartments: 0,
    activeEmployees: 0,
    recentActivityCount: 0,
    recentEmployees: []
  });

  useEffect(() => {
    const fetchStats = async () => {
      try {
        const response = await dashboardService.getStats();
        if (response.success) {
          setStats(response.data);
        }
      } catch (error) {
        toast.error('Failed to load dashboard stats');
      } finally {
        setIsLoading(false);
      }
    };
    fetchStats();
  }, []);

  const statCards = [
    { title: 'Total Employees', value: stats.totalEmployees, icon: <FiUsers />, color: 'var(--primary-500)', bgColor: 'var(--primary-50)' },
    { title: 'Departments', value: stats.totalDepartments, icon: <FiBriefcase />, color: 'var(--warning-500)', bgColor: 'var(--warning-50)' },
    { title: 'Active Employees', value: stats.activeEmployees, icon: <FiUserCheck />, color: 'var(--success-500)', bgColor: 'var(--success-50)' },
    { title: 'Recent Activities', value: stats.recentActivityCount, icon: <FiActivity />, color: 'var(--secondary-500)', bgColor: 'var(--secondary-50)' },
  ];

  if (isLoading) {
    return <div className="animate-fade-in p-8 flex justify-center"><div className="loading-spinner"></div></div>;
  }

  return (
    <div className="dashboard-container animate-fade-in">
      <div className="welcome-banner" style={{ color: "black" }}>
        <div>
          <h1 className="welcome-title">Welcome back, {user?.username}!</h1>
          <p className="welcome-subtitle" style={{ color: "gray" }}>Here is what's happening with your workforce today.</p>
        </div>
      </div>

      <div className="stats-grid">
        {statCards.map((stat, index) => (
          <div key={index} className="stat-card card">
            <div className="stat-icon-wrapper" style={{ backgroundColor: stat.bgColor, color: stat.color }}>
              {stat.icon}
            </div>
            <div className="stat-details">
              <h3>{stat.title}</h3>
              <p className="stat-value">{stat.value}</p>
            </div>
          </div>
        ))}
      </div>

      <div className="dashboard-widgets">
        <div className="widget card">
          <div className="widget-header">
            <h3>Recent Employees</h3>
          </div>
          <div className="widget-content" style={{ padding: '0' }}>
            {stats.recentEmployees.length === 0 ? (
              <div className="placeholder-content"><p>No recent employees found.</p></div>
            ) : (
              <table className="data-table">
                <thead>
                  <tr>
                    <th>Employee</th>
                    <th>Designation</th>
                    <th>Added On</th>
                  </tr>
                </thead>
                <tbody>
                  {stats.recentEmployees.map(emp => (
                    <tr key={emp.id}>
                      <td>
                        <div className="font-medium">{emp.fullName}</div>
                        <div className="text-sm text-muted">{emp.employeeCode}</div>
                      </td>
                      <td>{emp.designation || 'N/A'}</td>
                      <td>{dayjs(emp.createdAt).format('MMM D, YYYY')}</td>
                    </tr>
                  ))}
                </tbody>
              </table>
            )}
          </div>
        </div>

        <div className="widget card">
          <div className="widget-header">
            <h3>Quick Actions</h3>
          </div>
          <div className="widget-content" style={{ display: 'flex', flexDirection: 'column', gap: '1rem', padding: '1.5rem' }}>
            <p className="text-muted text-sm">Use the sidebar to navigate to full modules. More widgets coming soon.</p>
          </div>
        </div>
      </div>
    </div>
  );
};

export default Dashboard;
