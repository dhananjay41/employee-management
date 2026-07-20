import { useState, useEffect } from 'react';
import { roleService } from '../../api/roleService';
import { useAuthStore } from '../../store/authStore';
import toast from 'react-hot-toast';
import { FiPlus, FiEdit2, FiTrash2, FiShield } from 'react-icons/fi';
import RoleForm from './RoleForm';
import ConfirmModal from '../../components/ConfirmModal';

const RoleList = () => {
  const { hasPermission } = useAuthStore();
  const [roles, setRoles] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(true);
  
  const [page, setPage] = useState(1);
  const pageSize = 10;
  
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedRole, setSelectedRole] = useState(null);

  // Delete confirm state
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [roleToDelete, setRoleToDelete] = useState(null);
  const [isDeleting, setIsDeleting] = useState(false);

  const fetchRoles = async (currentPage = page) => {
    setIsLoading(true);
    try {
      const response = await roleService.getPaginated(currentPage, pageSize);
      if (response.success) {
        setRoles(response.data.items);
        setTotalCount(response.data.totalCount);
      }
    } catch (error) {
      toast.error('Failed to load roles');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    fetchRoles();
  }, [page]);

  const handleDeleteClick = (role) => {
    if (role.name.toLowerCase() === 'admin') {
      toast.error('Cannot delete the Admin role');
      return;
    }
    setRoleToDelete(role);
    setDeleteModalOpen(true);
  };

  const confirmDelete = async () => {
    if (!roleToDelete) return;
    setIsDeleting(true);
    try {
      await roleService.delete(roleToDelete.id);
      toast.success('Role deleted successfully');
      setDeleteModalOpen(false);
      setRoleToDelete(null);
      fetchRoles();
    } catch (error) {
      const msg = error.response?.data?.message || 'Failed to delete role';
      toast.error(msg);
    } finally {
      setIsDeleting(false);
    }
  };

  const openAddModal = () => {
    setSelectedRole(null);
    setIsModalOpen(true);
  };

  const openEditModal = (role) => {
    setSelectedRole(role);
    setIsModalOpen(true);
  };

  const handleModalSuccess = () => {
    setIsModalOpen(false);
    fetchRoles();
  };

  const totalPages = Math.ceil(totalCount / pageSize);

  return (
    <div className="list-container animate-fade-in">
      <div className="list-header">
        <div>
          <h2>Role Management</h2>
          <p>Configure system roles and permission access</p>
        </div>
        <div className="header-actions">
          {hasPermission('Role.Create') && (
            <button className="btn-primary" onClick={openAddModal}>
              <FiPlus /> Create Role
            </button>
          )}
        </div>
      </div>

      <div className="table-container card mt-4">
        <table className="data-table">
          <thead>
            <tr>
              <th>Role Name</th>
              <th>Description</th>
              <th>Status</th>
              <th>Permissions</th>
              <th className="actions-col">Actions</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr><td colSpan="5" className="text-center py-4">Loading data...</td></tr>
            ) : roles.length === 0 ? (
              <tr><td colSpan="5" className="text-center py-4">No roles found</td></tr>
            ) : (
              roles.map((role) => (
                <tr key={role.id}>
                  <td>
                    <div className="font-medium" style={{ display: 'flex', alignItems: 'center', gap: '0.5rem' }}>
                      <FiShield className={role.name.toLowerCase() === 'admin' ? 'text-primary' : 'text-muted'} />
                      {role.name}
                    </div>
                  </td>
                  <td className="text-muted">{role.description || '-'}</td>
                  <td>
                    <span className={`badge-${role.isActive ? 'success' : 'neutral'}`}>
                      {role.isActive ? 'Active' : 'Inactive'}
                    </span>
                  </td>
                  <td>
                    <span className="badge-neutral">{role.permissions?.length || 0} Permissions</span>
                  </td>
                  <td className="actions-cell">
                    {hasPermission('Role.Edit') && (
                      <button className="action-btn edit" onClick={() => openEditModal(role)} title="Edit Role">
                        <FiEdit2 />
                      </button>
                    )}
                    {hasPermission('Role.Delete') && role.name.toLowerCase() !== 'admin' && (
                      <button className="action-btn delete" onClick={() => handleDeleteClick(role)} title="Delete Role">
                        <FiTrash2 />
                      </button>
                    )}
                  </td>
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

      {isModalOpen && (
        <RoleForm 
          role={selectedRole} 
          onClose={() => setIsModalOpen(false)} 
          onSuccess={handleModalSuccess} 
        />
      )}

      <ConfirmModal
        isOpen={deleteModalOpen}
        title="Delete Role"
        message={`Are you sure you want to delete the role "${roleToDelete?.name}"? This action cannot be undone.`}
        onConfirm={confirmDelete}
        onCancel={() => setDeleteModalOpen(false)}
        isLoading={isDeleting}
      />
    </div>
  );
};

export default RoleList;
