import { useState, useEffect } from 'react';
import { departmentService } from '../../api/departmentService';
import toast from 'react-hot-toast';
import { FiX } from 'react-icons/fi';

const DepartmentForm = ({ department, onClose, onSuccess }) => {
  const isEdit = !!department;
  const [formData, setFormData] = useState({
    name: '',
    code: '',
    description: '',
    isActive: true
  });
  const [isLoading, setIsLoading] = useState(false);
  const [errors, setErrors] = useState({});

  useEffect(() => {
    if (department) {
      setFormData({
        id: department.id,
        name: department.name || '',
        code: department.code || '',
        description: department.description || '',
        isActive: department.isActive
      });
    }
  }, [department]);

  const validate = () => {
    const newErrors = {};
    if (!formData.name.trim()) newErrors.name = 'Name is required';
    if (!formData.code.trim()) newErrors.code = 'Code is required';
    else if (!/^[A-Z0-9]+$/.test(formData.code)) {
      newErrors.code = 'Code must contain only uppercase letters and numbers';
    }
    
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target;
    setFormData({
      ...formData,
      [name]: type === 'checkbox' ? checked : value
    });
    // Clear error on change
    if (errors[name]) {
      setErrors({ ...errors, [name]: '' });
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    
    if (!validate()) return;
    
    setIsLoading(true);
    try {
      if (isEdit) {
        await departmentService.update(formData.id, formData);
        toast.success('Department updated successfully');
      } else {
        await departmentService.create(formData);
        toast.success('Department created successfully');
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
          <h3>{isEdit ? 'Edit Department' : 'Add New Department'}</h3>
          <button className="modal-close" onClick={onClose}><FiX size={24} /></button>
        </div>
        
        <form onSubmit={handleSubmit}>
          <div className="modal-body" style={{ display: 'flex', flexDirection: 'column', gap: '1rem' }}>
            <div className="form-group">
              <label htmlFor="name">Department Name <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <input
                type="text"
                id="name"
                name="name"
                value={formData.name}
                onChange={handleChange}
                placeholder="e.g. Engineering"
                className={errors.name ? 'error' : ''}
                disabled={isLoading}
              />
              {errors.name && <small style={{color: 'var(--danger-500)'}}>{errors.name}</small>}
            </div>

            <div className="form-group">
              <label htmlFor="code">Department Code <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <input
                type="text"
                id="code"
                name="code"
                value={formData.code}
                onChange={handleChange}
                placeholder="e.g. ENG (Uppercase only)"
                className={errors.code ? 'error' : ''}
                disabled={isLoading}
                style={{ textTransform: 'uppercase' }}
              />
              {errors.code && <small style={{color: 'var(--danger-500)'}}>{errors.code}</small>}
            </div>

            <div className="form-group">
              <label htmlFor="description">Description</label>
              <textarea
                id="description"
                name="description"
                value={formData.description}
                onChange={handleChange}
                placeholder="Brief description of the department..."
                disabled={isLoading}
                rows={3}
                style={{ resize: 'vertical' }}
              />
            </div>
          </div>
          
          <div className="modal-footer">
            <button type="button" className="btn-secondary" onClick={onClose} disabled={isLoading}>
              Cancel
            </button>
            <button type="submit" className="btn-primary" style={{ minWidth: '100px' }} disabled={isLoading}>
              {isLoading ? <span className="loading-spinner" style={{width: '16px', height: '16px'}}></span> : 'Save'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default DepartmentForm;
