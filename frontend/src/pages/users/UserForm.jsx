import { useState, useEffect } from 'react';
import { userService } from '../../api/userService';
import { roleService } from '../../api/roleService';
import toast from 'react-hot-toast';
import { FiX, FiEye, FiEyeOff } from 'react-icons/fi';

const UserForm = ({ user, onClose, onSuccess }) => {
  const isEdit = !!user;
  
  const [roles, setRoles] = useState([]);
  const [formData, setFormData] = useState({
    username: '',
    email: '',
    password: '',
    roleId: '',
    isActive: true
  });
  
  const [isLoading, setIsLoading] = useState(false);
  const [showPassword, setShowPassword] = useState(false);
  const [errors, setErrors] = useState({});

  useEffect(() => {
    const fetchRoles = async () => {
      try {
        const response = await roleService.getActive();
        if (response.success) {
          setRoles(response.data);
        }
      } catch (error) {
        console.error("Failed to fetch roles");
      }
    };
    fetchRoles();

    if (user) {
      setFormData({
        id: user.id,
        username: user.username,
        email: user.email,
        roleId: user.roleId,
        isActive: user.isActive
      });
    }
  }, [user]);

  const validate = () => {
    const newErrors = {};
    if (!isEdit && !formData.username.trim()) newErrors.username = 'Required';
    if (!formData.email.trim()) newErrors.email = 'Required';
    else if (!/^\S+@\S+\.\S+$/.test(formData.email)) newErrors.email = 'Invalid email';
    
    if (!isEdit && !formData.password) newErrors.password = 'Required';
    if (!formData.roleId) newErrors.roleId = 'Required';
    
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target;
    setFormData({ 
      ...formData, 
      [name]: type === 'checkbox' ? checked : value 
    });
    if (errors[name]) setErrors({ ...errors, [name]: '' });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validate()) return;
    
    setIsLoading(true);
    try {
      if (isEdit) {
        const updateData = {
          id: formData.id,
          email: formData.email,
          roleId: formData.roleId,
          isActive: formData.isActive
        };
        await userService.update(formData.id, updateData);
        toast.success('User updated successfully');
      } else {
        await userService.create(formData);
        toast.success('User created successfully');
      }
      onSuccess();
    } catch (error) {
      const msg = error.response?.data?.message || 'Operation failed';
      if (error.response?.data?.errors) {
        error.response.data.errors.forEach(err => toast.error(err));
      } else {
        toast.error(msg);
      }
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="modal-overlay animate-fade-in">
      <div className="modal-content">
        <div className="modal-header">
          <h3>{isEdit ? 'Edit User Role/Email' : 'Add New User'}</h3>
          <button className="modal-close" onClick={onClose}><FiX size={24} /></button>
        </div>
        
        <form onSubmit={handleSubmit}>
          <div className="modal-body">
            
            <div className="form-group">
              <label>Username {isEdit ? '' : <span style={{color: 'var(--danger-500)'}}>*</span>}</label>
              <input
                type="text"
                name="username"
                value={formData.username}
                onChange={handleChange}
                disabled={isEdit || isLoading}
                className={errors.username ? 'error' : ''}
              />
              {errors.username && <small className="text-danger">{errors.username}</small>}
              {isEdit && <small className="text-muted">Username cannot be changed.</small>}
            </div>

            <div className="form-group">
              <label>Email <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <input
                type="email"
                name="email"
                value={formData.email}
                onChange={handleChange}
                disabled={isLoading}
                className={errors.email ? 'error' : ''}
              />
              {errors.email && <small className="text-danger">{errors.email}</small>}
            </div>

            {!isEdit && (
              <div className="form-group">
                <label>Temporary Password <span style={{color: 'var(--danger-500)'}}>*</span></label>
                <div className="password-input-wrapper">
                  <input
                    type={showPassword ? "text" : "password"}
                    name="password"
                    value={formData.password}
                    onChange={handleChange}
                    disabled={isLoading}
                    className={errors.password ? 'error' : ''}
                  />
                  <button 
                    type="button" 
                    className="password-toggle-btn"
                    onClick={() => setShowPassword(!showPassword)}
                    tabIndex="-1"
                  >
                    {showPassword ? <FiEyeOff /> : <FiEye />}
                  </button>
                </div>
                <small className="text-muted">Min 8 chars, uppercase, lowercase, number, special char. User must change it on first login.</small>
                {errors.password && <div className="text-danger mt-1" style={{fontSize: '0.875rem'}}>{errors.password}</div>}
              </div>
            )}

            <div className="form-group">
              <label>Role <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <select
                name="roleId"
                value={formData.roleId}
                onChange={handleChange}
                disabled={isLoading}
                className={errors.roleId ? 'error' : ''}
              >
                <option value="">Select Role</option>
                {roles.map(r => <option key={r.id} value={r.id}>{r.name}</option>)}
              </select>
              {errors.roleId && <small className="text-danger">{errors.roleId}</small>}
            </div>

            {isEdit && formData.username !== 'admin' && (
              <div className="form-group" style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', marginTop: '1rem' }}>
                <input
                  type="checkbox"
                  id="isActive"
                  name="isActive"
                  checked={formData.isActive}
                  onChange={handleChange}
                  disabled={isLoading}
                  style={{ width: '1rem', height: '1rem' }}
                />
                <label htmlFor="isActive" style={{ marginBottom: 0, fontWeight: '500' }}>Account is Active</label>
              </div>
            )}

          </div>
          
          <div className="modal-footer">
            <button type="button" className="btn-secondary" onClick={onClose} disabled={isLoading}>
              Cancel
            </button>
            <button type="submit" className="btn-primary" style={{ minWidth: '100px' }} disabled={isLoading}>
              {isLoading ? <span className="loading-spinner" style={{width: '16px', height: '16px'}}></span> : 'Save User'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default UserForm;
