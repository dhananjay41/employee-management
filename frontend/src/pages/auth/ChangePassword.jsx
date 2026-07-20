import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useAuthStore } from '../../store/authStore';
import toast from 'react-hot-toast';
import axiosInstance from '../../api/axios';
import { FiLock, FiShield, FiEye, FiEyeOff } from 'react-icons/fi';

const ChangePassword = () => {
  const [currentPassword, setCurrentPassword] = useState('');
  const [newPassword, setNewPassword] = useState('');
  const [confirmPassword, setConfirmPassword] = useState('');
  const [showCurrentPassword, setShowCurrentPassword] = useState(false);
  const [showNewPassword, setShowNewPassword] = useState(false);
  const [showConfirmPassword, setShowConfirmPassword] = useState(false);
  const [isLoading, setIsLoading] = useState(false);
  const { logout } = useAuthStore();
  const navigate = useNavigate();

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!currentPassword || !newPassword || !confirmPassword) {
      toast.error('Please fill in all fields');
      return;
    }

    if (newPassword !== confirmPassword) {
      toast.error('New passwords do not match');
      return;
    }

    setIsLoading(true);
    try {
      const response = await axiosInstance.post('/auth/change-password', {
        currentPassword,
        newPassword
      });

      if (response.data.success) {
        toast.success(response.data.message || 'Password changed successfully! Please login again.');
        logout();
        navigate('/login');
      }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to change password.';
      if (error.response?.data?.errors) {
        error.response.data.errors.forEach(err => toast.error(err));
      } else {
        toast.error(message);
      }
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="login-form-container animate-fade-in">
      <div className="login-header">
        <FiShield style={{ fontSize: '3rem', color: 'var(--primary-600)', marginBottom: '1rem' }} />
        <h2>Action Required</h2>
        <p>For your security, you must change your password before continuing.</p>
      </div>

      <form onSubmit={handleSubmit} className="login-form">
        <div className="form-group">
          <label htmlFor="currentPassword">Current Password</label>
          <div className="input-with-icon password-input-wrapper">
            <FiLock className="input-icon" />
            <input
              type={showCurrentPassword ? "text" : "password"}
              id="currentPassword"
              value={currentPassword}
              onChange={(e) => setCurrentPassword(e.target.value)}
              placeholder="••••••••"
              disabled={isLoading}
            />
            <button 
              type="button" 
              className="password-toggle-btn"
              onClick={() => setShowCurrentPassword(!showCurrentPassword)}
              tabIndex="-1"
            >
              {showCurrentPassword ? <FiEyeOff /> : <FiEye />}
            </button>
          </div>
        </div>

        <div className="form-group">
          <label htmlFor="newPassword">New Password</label>
          <div className="input-with-icon password-input-wrapper">
            <FiLock className="input-icon" />
            <input
              type={showNewPassword ? "text" : "password"}
              id="newPassword"
              value={newPassword}
              onChange={(e) => setNewPassword(e.target.value)}
              placeholder="••••••••"
              disabled={isLoading}
            />
            <button 
              type="button" 
              className="password-toggle-btn"
              onClick={() => setShowNewPassword(!showNewPassword)}
              tabIndex="-1"
            >
              {showNewPassword ? <FiEyeOff /> : <FiEye />}
            </button>
          </div>
          <small style={{ color: 'var(--text-muted)', fontSize: '0.75rem', marginTop: '0.25rem' }}>
            Must be at least 8 chars with uppercase, lowercase, number & special character.
          </small>
        </div>

        <div className="form-group">
          <label htmlFor="confirmPassword">Confirm New Password</label>
          <div className="input-with-icon password-input-wrapper">
            <FiLock className="input-icon" />
            <input
              type={showConfirmPassword ? "text" : "password"}
              id="confirmPassword"
              value={confirmPassword}
              onChange={(e) => setConfirmPassword(e.target.value)}
              placeholder="••••••••"
              disabled={isLoading}
            />
            <button 
              type="button" 
              className="password-toggle-btn"
              onClick={() => setShowConfirmPassword(!showConfirmPassword)}
              tabIndex="-1"
            >
              {showConfirmPassword ? <FiEyeOff /> : <FiEye />}
            </button>
          </div>
        </div>

        <button 
          type="submit" 
          className="btn-primary login-btn" 
          disabled={isLoading}
        >
          {isLoading ? (
            <span className="loading-spinner"></span>
          ) : (
            'Update Password'
          )}
        </button>

        <button 
          type="button" 
          className="btn-primary login-btn" 
          style={{ backgroundColor: 'transparent', color: 'var(--secondary-600)', border: '1px solid var(--border-light)' }}
          onClick={() => { logout(); navigate('/login'); }}
          disabled={isLoading}
        >
          Cancel & Logout
        </button>
      </form>
    </div>
  );
};

export default ChangePassword;
