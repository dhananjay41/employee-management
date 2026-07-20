import { useState, useEffect } from 'react';
import { roleService } from '../../api/roleService';
import toast from 'react-hot-toast';
import { FiX } from 'react-icons/fi';

const RoleForm = ({ role, onClose, onSuccess }) => {
  const isEdit = !!role;
  const isAdmin = role?.name?.toLowerCase() === 'admin';
  
  const [formData, setFormData] = useState({
    name: '',
    description: '',
    isActive: true,
    permissionIds: []
  });
  
  const [allPermissions, setAllPermissions] = useState([]);
  const [groupedPermissions, setGroupedPermissions] = useState({});
  const [isLoading, setIsLoading] = useState(false);
  const [errors, setErrors] = useState({});

  useEffect(() => {
    const fetchData = async () => {
      try {
        const res = await roleService.getAllPermissions();
        if (res.success) {
          const perms = res.data;
          setAllPermissions(perms);
          
          // Group by module
          const grouped = perms.reduce((acc, p) => {
            if (!acc[p.module]) acc[p.module] = [];
            acc[p.module].push(p);
            return acc;
          }, {});
          setGroupedPermissions(grouped);
        }
      } catch (e) {
        toast.error("Failed to load permissions");
      }
    };
    fetchData();

    if (role) {
      setFormData({
        id: role.id,
        name: role.name,
        description: role.description || '',
        isActive: role.isActive,
        permissionIds: role.permissions?.map(p => p.id) || []
      });
    }
  }, [role]);

  const validate = () => {
    const newErrors = {};
    if (!formData.name.trim()) newErrors.name = 'Role name is required';
    if (formData.permissionIds.length === 0) newErrors.permissions = 'Select at least one permission';
    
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

  const handlePermissionToggle = (permId) => {
    setFormData(prev => {
      const isSelected = prev.permissionIds.includes(permId);
      const newIds = isSelected 
        ? prev.permissionIds.filter(id => id !== permId)
        : [...prev.permissionIds, permId];
      
      if (errors.permissions && newIds.length > 0) setErrors({ ...errors, permissions: '' });
      return { ...prev, permissionIds: newIds };
    });
  };

  const toggleModulePermissions = (moduleName, isSelectAll) => {
    const modulePermIds = groupedPermissions[moduleName].map(p => p.id);
    setFormData(prev => {
      let newIds = [...prev.permissionIds];
      if (isSelectAll) {
        // Add all from module that aren't already included
        modulePermIds.forEach(id => {
          if (!newIds.includes(id)) newIds.push(id);
        });
      } else {
        // Remove all from module
        newIds = newIds.filter(id => !modulePermIds.includes(id));
      }
      return { ...prev, permissionIds: newIds };
    });
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    if (!validate()) return;
    
    setIsLoading(true);
    try {
      if (isEdit) {
        await roleService.update(formData.id, formData);
        toast.success('Role updated successfully');
      } else {
        await roleService.create(formData);
        toast.success('Role created successfully');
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
      <div className="modal-content" style={{ maxWidth: '800px', width: '90%' }}>
        <div className="modal-header">
          <h3>{isEdit ? 'Edit Role' : 'Create New Role'}</h3>
          <button className="modal-close" onClick={onClose}><FiX size={24} /></button>
        </div>
        
        <form onSubmit={handleSubmit}>
          <div className="modal-body" style={{ maxHeight: '70vh', overflowY: 'auto' }}>
            
            <div className="grid-2-col" style={{ marginBottom: '1.5rem' }}>
              <div className="form-group">
                <label>Role Name <span style={{color: 'var(--danger-500)'}}>*</span></label>
                <input
                  type="text"
                  name="name"
                  value={formData.name}
                  onChange={handleChange}
                  disabled={isAdmin || isLoading}
                  className={errors.name ? 'error' : ''}
                  placeholder="e.g. HR Manager"
                />
                {errors.name && <small className="text-danger">{errors.name}</small>}
                {isAdmin && <small className="text-muted">Admin role name cannot be changed.</small>}
              </div>

              <div className="form-group">
                <label>Status</label>
                <div style={{ display: 'flex', alignItems: 'center', height: '42px' }}>
                  <label className="switch" style={{ margin: 0 }}>
                    <input 
                      type="checkbox" 
                      name="isActive"
                      checked={formData.isActive}
                      onChange={handleChange}
                      disabled={isAdmin || isLoading}
                    />
                    <span className="slider round"></span>
                  </label>
                  <span style={{ marginLeft: '10px' }}>{formData.isActive ? 'Active' : 'Inactive'}</span>
                </div>
                {isAdmin && <small className="text-muted" style={{display: 'block'}}>Admin must remain active.</small>}
              </div>
            </div>

            <div className="form-group">
              <label>Description</label>
              <textarea
                name="description"
                value={formData.description}
                onChange={handleChange}
                disabled={isLoading}
                rows={2}
                placeholder="Brief description of what this role can do"
              />
            </div>

            <hr style={{ margin: '1.5rem 0', borderColor: 'var(--secondary-200)' }} />
            
            <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '1rem' }}>
              <h4 style={{ margin: 0 }}>Permissions Configuration <span style={{color: 'var(--danger-500)'}}>*</span></h4>
              {errors.permissions && <span className="text-danger" style={{fontSize: '0.875rem'}}>{errors.permissions}</span>}
            </div>

            <div className="permissions-grid" style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: '1rem' }}>
              {Object.entries(groupedPermissions).map(([module, perms]) => {
                const modulePermIds = perms.map(p => p.id);
                const isAllSelected = modulePermIds.every(id => formData.permissionIds.includes(id));
                const isSomeSelected = modulePermIds.some(id => formData.permissionIds.includes(id)) && !isAllSelected;

                return (
                  <div key={module} className="card" style={{ padding: '1rem', border: '1px solid var(--secondary-200)' }}>
                    <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', marginBottom: '0.75rem', borderBottom: '1px solid var(--secondary-100)', paddingBottom: '0.5rem' }}>
                      <h5 style={{ margin: 0, textTransform: 'capitalize' }}>{module}</h5>
                      <label style={{ display: 'flex', alignItems: 'center', gap: '0.25rem', fontSize: '0.875rem', cursor: 'pointer', margin: 0 }}>
                        <input 
                          type="checkbox" 
                          checked={isAllSelected}
                          ref={input => { if (input) input.indeterminate = isSomeSelected; }}
                          onChange={(e) => toggleModulePermissions(module, e.target.checked)}
                          disabled={isLoading}
                        />
                        Select All
                      </label>
                    </div>
                    <div style={{ display: 'flex', flexDirection: 'column', gap: '0.5rem' }}>
                      {perms.map(p => (
                        <label key={p.id} style={{ display: 'flex', alignItems: 'center', gap: '0.5rem', margin: 0, fontSize: '0.875rem', cursor: 'pointer' }}>
                          <input 
                            type="checkbox"
                            checked={formData.permissionIds.includes(p.id)}
                            onChange={() => handlePermissionToggle(p.id)}
                            disabled={isLoading}
                          />
                          {p.name.split('.')[1] || p.name}
                        </label>
                      ))}
                    </div>
                  </div>
                );
              })}
            </div>
          </div>
          
          <div className="modal-footer">
            <button type="button" className="btn-secondary" onClick={onClose} disabled={isLoading}>Cancel</button>
            <button type="submit" className="btn-primary" style={{ minWidth: '100px' }} disabled={isLoading}>
              {isLoading ? <span className="loading-spinner" style={{width: '16px', height: '16px'}}></span> : 'Save Role'}
            </button>
          </div>
        </form>
      </div>
    </div>
  );
};

export default RoleForm;
