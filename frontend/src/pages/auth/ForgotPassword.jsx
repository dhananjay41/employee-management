import { useState } from 'react';
import { Link } from 'react-router-dom';
import toast from 'react-hot-toast';
import axiosInstance from '../../api/axios';
import { FiMail, FiArrowLeft } from 'react-icons/fi';

const ForgotPassword = () => {
  const [email, setEmail] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const [isSubmitted, setIsSubmitted] = useState(false);

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!email) {
      toast.error('Please enter your email address');
      return;
    }

    setIsLoading(true);
    try {
      const response = await axiosInstance.post('/auth/forgot-password', { email });
      if (response.data.success) {
        setIsSubmitted(true);
        toast.success('Password reset link sent to your email.');
      }
    } catch (error) {
      const message = error.response?.data?.message || 'Failed to process request. Please try again.';
      toast.error(message);
    } finally {
      setIsLoading(false);
    }
  };

  if (isSubmitted) {
    return (
      <div className="login-form-container animate-fade-in">
        <div className="login-header">
          <h2>Check Your Email</h2>
          <p>We've sent a password reset link to <strong>{email}</strong>.</p>
        </div>
        <div className="login-form">
          <p style={{ textAlign: 'center', color: 'var(--text-muted)', marginBottom: '1.5rem' }}>
            Please check your inbox and spam folder. The link will expire in 15 minutes.
            (For this demo, check the backend console logs for the reset token!)
          </p>
          <Link to="/login" className="btn-primary" style={{ textDecoration: 'none' }}>
            Back to Login
          </Link>
        </div>
      </div>
    );
  }

  return (
    <div className="login-form-container animate-fade-in">
      <div className="login-header">
        <h2>Forgot Password?</h2>
        <p>Enter your email and we'll send you a reset link.</p>
      </div>

      <form onSubmit={handleSubmit} className="login-form">
        <div className="form-group">
          <label htmlFor="email">Email Address</label>
          <div className="input-with-icon">
            <FiMail className="input-icon" />
            <input
              type="email"
              id="email"
              value={email}
              onChange={(e) => setEmail(e.target.value)}
              placeholder="Enter your email"
              disabled={isLoading}
              autoComplete="email"
            />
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
            'Send Reset Link'
          )}
        </button>

        <div style={{ textAlign: 'center', marginTop: '1rem' }}>
          <Link to="/login" className="forgot-password" style={{ display: 'inline-flex', alignItems: 'center', gap: '0.25rem' }}>
            <FiArrowLeft /> Back to login
          </Link>
        </div>
      </form>
    </div>
  );
};

export default ForgotPassword;
