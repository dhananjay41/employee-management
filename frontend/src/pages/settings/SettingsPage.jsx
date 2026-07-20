import { useState, useEffect } from 'react';
import { settingService } from '../../api/settingService';
import { useAuthStore } from '../../store/authStore';
import toast from 'react-hot-toast';
import { FiSave, FiEye, FiEyeOff } from 'react-icons/fi';

const SettingsPage = () => {
  const { hasPermission } = useAuthStore();
  const [settings, setSettings] = useState([]);
  const [groupedSettings, setGroupedSettings] = useState({});
  const [formData, setFormData] = useState({});
  const [isLoading, setIsLoading] = useState(true);
  const [isSaving, setIsSaving] = useState(false);
  const [showPasswords, setShowPasswords] = useState({});

  useEffect(() => {
    fetchSettings();
  }, []);

  const fetchSettings = async () => {
    setIsLoading(true);
    try {
      const response = await settingService.getAll();
      if (response.success) {
        const data = response.data;
        setSettings(data);
        
        const initialForm = {};
        const grouped = data.reduce((acc, s) => {
          const groupName = s.group || 'General';
          if (!acc[groupName]) acc[groupName] = [];
          acc[groupName].push(s);
          initialForm[s.key] = s.value;
          return acc;
        }, {});
        
        setGroupedSettings(grouped);
        setFormData(initialForm);
      }
    } catch (error) {
      toast.error('Failed to load settings');
    } finally {
      setIsLoading(false);
    }
  };

  const handleChange = (e) => {
    const { name, value, type, checked } = e.target;
    setFormData(prev => ({
      ...prev,
      [name]: type === 'checkbox' ? (checked ? 'true' : 'false') : value
    }));
  };

  const handleSave = async (e) => {
    e.preventDefault();
    setIsSaving(true);
    
    // Find what changed
    const changedSettings = [];
    settings.forEach(s => {
      if (s.value !== formData[s.key]) {
        changedSettings.push({ key: s.key, value: formData[s.key] });
      }
    });

    if (changedSettings.length === 0) {
      toast.info('No changes to save');
      setIsSaving(false);
      return;
    }

    try {
      const response = await settingService.updateBatch(changedSettings);
      if (response.success) {
        toast.success('Settings updated successfully');
        fetchSettings(); // Refresh to ensure sync
      }
    } catch (error) {
      toast.error(error.response?.data?.message || 'Failed to save settings');
    } finally {
      setIsSaving(false);
    }
  };

  const renderInput = (setting) => {
    const val = formData[setting.key] || '';
    
    if (val === 'true' || val === 'false') {
      return (
        <div style={{ display: 'flex', alignItems: 'center', height: '42px' }}>
          <label className="switch" style={{ margin: 0 }}>
            <input 
              type="checkbox" 
              name={setting.key}
              checked={val === 'true'}
              onChange={handleChange}
              disabled={!hasPermission('Setting.Edit')}
            />
            <span className="slider round"></span>
          </label>
        </div>
      );
    }

    if (setting.key.toLowerCase().includes('password') || setting.key.toLowerCase().includes('secret')) {
      const isVisible = showPasswords[setting.key];
      return (
        <div className="password-input-wrapper">
          <input 
            type={isVisible ? "text" : "password"} 
            name={setting.key} 
            value={val} 
            onChange={handleChange}
            disabled={!hasPermission('Setting.Edit')}
          />
          <button
            type="button"
            className="password-toggle-btn"
            onClick={() => setShowPasswords(prev => ({ ...prev, [setting.key]: !prev[setting.key] }))}
            tabIndex="-1"
          >
            {isVisible ? <FiEyeOff /> : <FiEye />}
          </button>
        </div>
      );
    }

    if (setting.key.toLowerCase().includes('days') || setting.key.toLowerCase().includes('timeout') || setting.key.toLowerCase().includes('max')) {
      return (
        <input 
          type="number" 
          name={setting.key} 
          value={val} 
          onChange={handleChange}
          disabled={!hasPermission('Setting.Edit')}
        />
      );
    }

    return (
      <input 
        type="text" 
        name={setting.key} 
        value={val} 
        onChange={handleChange}
        disabled={!hasPermission('Setting.Edit')}
      />
    );
  };

  return (
    <div className="settings-container animate-fade-in">
      <div className="list-header mb-4">
        <div>
          <h2>System Settings</h2>
          <p>Configure global application parameters</p>
        </div>
      </div>

      {isLoading ? (
        <div className="card text-center py-4">Loading settings...</div>
      ) : (
        <form onSubmit={handleSave}>
          <div className="grid-2-col">
            {Object.entries(groupedSettings).map(([groupName, groupSettings]) => (
              <div key={groupName} className="card" style={{ marginBottom: '1.5rem', height: 'fit-content' }}>
                <h3 style={{ borderBottom: '1px solid var(--secondary-100)', paddingBottom: '0.75rem', marginBottom: '1.5rem', fontSize: '1.25rem' }}>
                  {groupName} Configuration
                </h3>
                
                {groupSettings.map(setting => (
                  <div key={setting.key} className="form-group" style={{ marginBottom: '1.5rem' }}>
                    <label style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                      {setting.key.replace(/([A-Z])/g, ' $1').replace(/^./, str => str.toUpperCase())}
                    </label>
                    {renderInput(setting)}
                    {setting.description && (
                      <small className="text-muted" style={{ display: 'block', marginTop: '0.25rem' }}>
                        {setting.description}
                      </small>
                    )}
                  </div>
                ))}
              </div>
            ))}
          </div>

          {hasPermission('Setting.Edit') && (
            <div className="card" style={{ display: 'flex', justifyContent: 'flex-end', marginTop: '1rem', background: 'var(--secondary-50)' }}>
              <button type="submit" className="btn-primary" disabled={isSaving} style={{ minWidth: '150px' }}>
                {isSaving ? <span className="loading-spinner"></span> : <><FiSave /> Save Changes</>}
              </button>
            </div>
          )}
        </form>
      )}
    </div>
  );
};

export default SettingsPage;
