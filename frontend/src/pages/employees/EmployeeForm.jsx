import { useState, useEffect, useRef } from 'react';
import { employeeService } from '../../api/employeeService';
import toast from 'react-hot-toast';
import { FiX, FiUpload, FiUser } from 'react-icons/fi';

const EmployeeForm = ({ employee, departments, onClose, onSuccess }) => {
  const isEdit = !!employee;
  const fileInputRef = useRef(null);
  
  const [formData, setFormData] = useState({
    employeeCode: '',
    firstName: '',
    lastName: '',
    email: '',
    phone: '',
    departmentId: '',
    designation: '',
    salary: 0,
    joiningDate: new Date().toISOString().split('T')[0],
    status: 'Active'
  });
  
  const [photoFile, setPhotoFile] = useState(null);
  const [photoPreview, setPhotoPreview] = useState(null);
  const [isLoading, setIsLoading] = useState(false);
  const [errors, setErrors] = useState({});

  useEffect(() => {
    if (employee) {
      setFormData({
        id: employee.id,
        employeeCode: employee.employeeCode,
        firstName: employee.firstName,
        lastName: employee.lastName,
        email: employee.email,
        phone: employee.phone || '',
        departmentId: employee.departmentId,
        designation: employee.designation || '',
        salary: employee.salary,
        joiningDate: employee.joiningDate.split('T')[0],
        status: employee.status
      });
      if (employee.photoPath) {
        const url = employee.photoPath.startsWith('http') 
          ? employee.photoPath 
          : `http://localhost:5000${employee.photoPath}`;
        setPhotoPreview(url);
      }
    }
  }, [employee]);

  const validate = () => {
    const newErrors = {};
    if (!formData.employeeCode.trim()) newErrors.employeeCode = 'Required';
    if (!formData.firstName.trim()) newErrors.firstName = 'Required';
    if (!formData.lastName.trim()) newErrors.lastName = 'Required';
    if (!formData.email.trim()) newErrors.email = 'Required';
    else if (!/^\S+@\S+\.\S+$/.test(formData.email)) newErrors.email = 'Invalid email format';
    
    if (!formData.departmentId) newErrors.departmentId = 'Required';
    if (formData.salary < 0) newErrors.salary = 'Cannot be negative';
    if (!formData.joiningDate) newErrors.joiningDate = 'Required';
    
    setErrors(newErrors);
    return Object.keys(newErrors).length === 0;
  };

  const handleChange = (e) => {
    const { name, value } = e.target;
    setFormData({ ...formData, [name]: value });
    if (errors[name]) setErrors({ ...errors, [name]: '' });
  };

  const handlePhotoChange = (e) => {
    if (e.target.files && e.target.files[0]) {
      const file = e.target.files[0];
      if (file.size > 5 * 1024 * 1024) {
        toast.error('File size exceeds 5MB limit');
        return;
      }
      setPhotoFile(file);
      setPhotoPreview(URL.createObjectURL(file));
    }
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validate()) return;
    
    setIsLoading(true);
    try {
      let savedEmployeeId = null;

      if (isEdit) {
        await employeeService.update(formData.id, formData);
        savedEmployeeId = formData.id;
        toast.success('Employee updated successfully');
      } else {
        const response = await employeeService.create(formData);
        savedEmployeeId = response.data.id;
        toast.success('Employee created successfully');
      }

      // If there's a new photo to upload
      if (photoFile && savedEmployeeId) {
        await employeeService.uploadPhoto(savedEmployeeId, photoFile);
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
      <div className="modal-content large">
        <div className="modal-header">
          <h3>{isEdit ? 'Edit Employee' : 'Add New Employee'}</h3>
          <button className="modal-close" onClick={onClose}><FiX size={24} /></button>
        </div>
        
        <form onSubmit={handleSubmit}>
          <div className="modal-body form-grid">
            
            <div className="full-width photo-upload-container">
              <div className="photo-preview">
                {photoPreview ? (
                  <img src={photoPreview} alt="Preview" />
                ) : (
                  <FiUser size={40} color="var(--secondary-400)" />
                )}
              </div>
              <div>
                <input 
                  type="file" 
                  accept="image/jpeg, image/png" 
                  ref={fileInputRef} 
                  onChange={handlePhotoChange} 
                  style={{ display: 'none' }} 
                />
                <button type="button" className="upload-btn" onClick={() => fileInputRef.current.click()}>
                  <FiUpload /> Choose Photo
                </button>
                <p className="text-muted text-sm mt-2">JPG or PNG. Max size 5MB.</p>
              </div>
            </div>

            <div className="form-group">
              <label>Employee Code <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <input
                type="text"
                name="employeeCode"
                value={formData.employeeCode}
                onChange={handleChange}
                disabled={isEdit || isLoading}
                className={errors.employeeCode ? 'error' : ''}
              />
              {errors.employeeCode && <small className="text-danger">{errors.employeeCode}</small>}
            </div>

            <div className="form-group">
              <label>Department <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <select
                name="departmentId"
                value={formData.departmentId}
                onChange={handleChange}
                disabled={isLoading}
                className={errors.departmentId ? 'error' : ''}
              >
                <option value="">Select Department</option>
                {departments.map(d => <option key={d.id} value={d.id}>{d.name}</option>)}
              </select>
              {errors.departmentId && <small className="text-danger">{errors.departmentId}</small>}
            </div>

            <div className="form-group">
              <label>First Name <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <input
                type="text"
                name="firstName"
                value={formData.firstName}
                onChange={handleChange}
                disabled={isLoading}
                className={errors.firstName ? 'error' : ''}
              />
              {errors.firstName && <small className="text-danger">{errors.firstName}</small>}
            </div>

            <div className="form-group">
              <label>Last Name <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <input
                type="text"
                name="lastName"
                value={formData.lastName}
                onChange={handleChange}
                disabled={isLoading}
                className={errors.lastName ? 'error' : ''}
              />
              {errors.lastName && <small className="text-danger">{errors.lastName}</small>}
            </div>

            <div className="form-group">
              <label>Email <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <input
                type="email"
                name="email"
                value={formData.email}
                onChange={handleChange}
                disabled={isEdit || isLoading}
                className={errors.email ? 'error' : ''}
              />
              {errors.email && <small className="text-danger">{errors.email}</small>}
            </div>

            <div className="form-group">
              <label>Phone Number</label>
              <input
                type="text"
                name="phone"
                value={formData.phone}
                onChange={handleChange}
                disabled={isLoading}
              />
            </div>

            <div className="form-group">
              <label>Designation</label>
              <input
                type="text"
                name="designation"
                value={formData.designation}
                onChange={handleChange}
                disabled={isLoading}
              />
            </div>

            <div className="form-group">
              <label>Salary <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <input
                type="number"
                name="salary"
                value={formData.salary}
                onChange={handleChange}
                disabled={isLoading}
                min="0"
                step="0.01"
                className={errors.salary ? 'error' : ''}
              />
              {errors.salary && <small className="text-danger">{errors.salary}</small>}
            </div>

            <div className="form-group">
              <label>Joining Date <span style={{color: 'var(--danger-500)'}}>*</span></label>
              <input
                type="date"
                name="joiningDate"
                value={formData.joiningDate}
                onChange={handleChange}
                disabled={isEdit || isLoading}
                className={errors.joiningDate ? 'error' : ''}
              />
              {errors.joiningDate && <small className="text-danger">{errors.joiningDate}</small>}
            </div>

            {isEdit && (
              <div className="form-group">
                <label>Status <span style={{color: 'var(--danger-500)'}}>*</span></label>
                <select
                  name="status"
                  value={formData.status}
                  onChange={handleChange}
                  disabled={isLoading}
                >
                  <option value="Active">Active</option>
                  <option value="OnLeave">On Leave</option>
                  <option value="Terminated">Terminated</option>
                </select>
              </div>
            )}
            
          </div>
          
          <div className="modal-footer">
            <button type="button" className="btn-secondary" onClick={onClose} disabled={isLoading}>
              Cancel
            </button>
            <button type="submit" className="btn-primary" style={{ minWidth: '100px' }} disabled={isLoading}>
              {isLoading ? <span className="loading-spinner" style={{width: '16px', height: '16px'}}></span> : 'Save Employee'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default EmployeeForm;
