import { FiAlertTriangle, FiX } from 'react-icons/fi';

const ConfirmModal = ({ isOpen, title, message, onConfirm, onCancel, isLoading }) => {
  if (!isOpen) return null;

  return (
    <div className="modal-overlay animate-fade-in">
      <div className="modal-content" style={{ maxWidth: '400px' }}>
        <div className="modal-header">
          <div style={{ display: 'flex', alignItems: 'center', gap: '0.5rem' }}>
            <FiAlertTriangle color="var(--danger-500)" size={24} />
            <h3 style={{ margin: 0 }}>{title}</h3>
          </div>
          <button className="modal-close" onClick={onCancel} disabled={isLoading}>
            <FiX size={24} />
          </button>
        </div>
        
        <div className="modal-body">
          <p>{message}</p>
        </div>
        
        <div className="modal-footer" style={{ marginTop: '1.5rem' }}>
          <button type="button" className="btn-secondary" onClick={onCancel} disabled={isLoading}>
            Cancel
          </button>
          <button 
            type="button" 
            className="btn-primary" 
            onClick={onConfirm} 
            disabled={isLoading}
            style={{ backgroundColor: 'var(--danger-500)', minWidth: '100px' }}
          >
            {isLoading ? <span className="loading-spinner" style={{width: '16px', height: '16px'}}></span> : 'Delete'}
          </button>
        </div>
      </div>
    </div>
  );
};

export default ConfirmModal;
