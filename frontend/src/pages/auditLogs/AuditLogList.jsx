import { useState, useEffect } from 'react';
import { auditLogService } from '../../api/auditLogService';
import toast from 'react-hot-toast';
import { FiClock, FiUser, FiActivity } from 'react-icons/fi';
import dayjs from 'dayjs';

const AuditLogList = () => {
  const [logs, setLogs] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(true);
  
  const [page, setPage] = useState(1);
  const pageSize = 15;
  const [entityFilter, setEntityFilter] = useState('');

  const fetchLogs = async (currentPage = page, entity = entityFilter) => {
    setIsLoading(true);
    try {
      const response = await auditLogService.getPaginated(currentPage, pageSize, '', entity);
      if (response.success) {
        setLogs(response.data.items);
        setTotalCount(response.data.totalCount);
      }
    } catch (error) {
      toast.error('Failed to load audit logs');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    fetchLogs(page, entityFilter);
  }, [page, entityFilter]);

  const totalPages = Math.ceil(totalCount / pageSize);

  const getActionColor = (action) => {
    switch (action?.toLowerCase()) {
      case 'create': return 'text-success';
      case 'update': return 'text-primary';
      case 'delete': return 'text-danger';
      case 'login': return 'text-success';
      case 'logout': return 'text-muted';
      default: return 'text-secondary';
    }
  };

  return (
    <div className="list-container animate-fade-in">
      <div className="list-header">
        <div>
          <h2>System Audit Logs</h2>
          <p>Monitor and track system activities and data changes</p>
        </div>
      </div>

      <div className="list-controls card mt-4" style={{ display: 'flex', gap: '1rem', padding: '1rem' }}>
        <div style={{ flex: 1 }}>
          <select 
            value={entityFilter} 
            onChange={(e) => { setEntityFilter(e.target.value); setPage(1); }}
            style={{ width: '200px', padding: '0.5rem', borderRadius: '4px', border: '1px solid var(--secondary-200)' }}
          >
            <option value="">All Entities</option>
            <option value="User">Users</option>
            <option value="Employee">Employees</option>
            <option value="Department">Departments</option>
            <option value="Role">Roles</option>
            <option value="Setting">Settings</option>
            <option value="Auth">Authentication</option>
          </select>
        </div>
      </div>

      <div className="table-container card mt-4">
        <table className="data-table">
          <thead>
            <tr>
              <th><FiClock /> Timestamp</th>
              <th><FiUser /> User</th>
              <th><FiActivity /> Action</th>
              <th>Entity</th>
              <th>Details</th>
              <th>IP Address</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr><td colSpan="6" className="text-center py-4">Loading data...</td></tr>
            ) : logs.length === 0 ? (
              <tr><td colSpan="6" className="text-center py-4">No audit logs found</td></tr>
            ) : (
              logs.map((log) => (
                <tr key={log.id}>
                  <td style={{ whiteSpace: 'nowrap' }}>
                    {dayjs(log.timestamp).format('MMM D, YYYY HH:mm:ss')}
                  </td>
                  <td className="font-medium">{log.username || 'System'}</td>
                  <td className={getActionColor(log.action)}>
                    <span style={{ textTransform: 'capitalize', fontWeight: '500' }}>
                      {log.action}
                    </span>
                  </td>
                  <td>
                    {log.entityName} {log.entityId && <small className="text-muted">({log.entityId.substring(0,8)}...)</small>}
                  </td>
                  <td style={{ maxWidth: '300px', overflow: 'hidden', textOverflow: 'ellipsis', whiteSpace: 'nowrap' }}>
                    {log.newValues && <span title={log.newValues} className="text-sm">New: {log.newValues}</span>}
                    {log.oldValues && log.newValues && <br />}
                    {log.oldValues && <span title={log.oldValues} className="text-sm text-muted">Old: {log.oldValues}</span>}
                  </td>
                  <td className="text-muted text-sm">{log.ipAddress || '-'}</td>
                </tr>
              ))
            )}
          </tbody>
        </table>

        {!isLoading && totalPages > 1 && (
          <div className="pagination">
            <button disabled={page === 1} onClick={() => setPage(page - 1)} className="page-btn">Previous</button>
            <span className="page-info">Page {page} of {totalPages}</span>
            <button disabled={page === totalPages} onClick={() => setPage(page + 1)} className="page-btn">Next</button>
          </div>
        )}
      </div>
    </div>
  );
};

export default AuditLogList;
