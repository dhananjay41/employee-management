import { useState, useEffect } from 'react';
import { userService } from '../../api/userService';
import { useAuthStore } from '../../store/authStore';
import toast from 'react-hot-toast';
import { FiPlus, FiEdit2, FiTrash2, FiSearch, FiKey, FiShield } from 'react-icons/fi';
import dayjs from 'dayjs';
import UserForm from './UserForm';
import ConfirmModal from '../../components/ConfirmModal';
import './UserList.css';

const UserList = () => {
  const { hasPermission } = useAuthStore();
  const [users, setUsers] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(true);
  
  const [searchTerm, setSearchTerm] = useState('');
  const [page, setPage] = useState(1);
  const pageSize = 10;
  
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedUser, setSelectedUser] = useState(null);

  // Delete confirm state
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [userToDelete, setUserToDelete] = useState(null);
  const [isDeleting, setIsDeleting] = useState(false);

  const fetchUsers = async (currentPage = page, search = searchTerm) => {
    setIsLoading(true);
    try {
      const response = await userService.getPaginated(currentPage, pageSize, search);
      if (response.success) {
        setUsers(response.data.items);
        setTotalCount(response.data.totalCount);
      }
    } catch (error) {
      toast.error('Failed to load users');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    const delayDebounceFn = setTimeout(() => {
      fetchUsers(1, searchTerm);
    }, 500);
    return () => clearTimeout(delayDebounceFn);
  }, [searchTerm]);

  const handlePageChange = (newPage) => {
    setPage(newPage);
    fetchUsers(newPage);
  };

  const handleToggleStatus = async (id, currentStatus) => {
    try {
      await userService.toggleStatus(id);
      toast.success(`User ${currentStatus ? 'deactivated' : 'activated'} successfully`);
      fetchUsers();
    } catch (error) {
      const msg = error.response?.data?.message || 'Failed to update status';
      toast.error(msg);
    }
  };

  const handleDeleteClick = (user) => {
    setUserToDelete(user);
    setDeleteModalOpen(true);
  };

  const confirmDelete = async () => {
    if (!userToDelete) return;
    setIsDeleting(true);
    try {
      await userService.delete(userToDelete.id);
      toast.success('User deleted successfully');
      setDeleteModalOpen(false);
      setUserToDelete(null);
      fetchUsers();
    } catch (error) {
      const msg = error.response?.data?.message || 'Failed to delete user';
      toast.error(msg);
    } finally {
      setIsDeleting(false);
    }
  };

  const handleResetPassword = async (id) => {
    const newPassword = prompt("Enter new password for the user (Min 8 chars, 1 uppercase, 1 lowercase, 1 number, 1 special char):");
    if (!newPassword) return;

    try {
      await userService.resetPassword(id, { userId: id, newPassword, mustChangePassword: true });
      toast.success('Password reset successfully. User will be forced to change it on next login.');
    } catch (error) {
      const msg = error.response?.data?.message || 'Failed to reset password';
      if (error.response?.data?.errors) {
        error.response.data.errors.forEach(err => toast.error(err));
      } else {
        toast.error(msg);
      }
    }
  };

  const openAddModal = () => {
    setSelectedUser(null);
    setIsModalOpen(true);
  };

  const openEditModal = (user) => {
    setSelectedUser(user);
    setIsModalOpen(true);
  };

  const handleModalSuccess = () => {
    setIsModalOpen(false);
    fetchUsers();
  };

  const totalPages = Math.ceil(totalCount / pageSize);

  return (
    <div className="list-container animate-fade-in">
      <div className="list-header">
        <div>
          <h2>User Management</h2>
          <p>Manage system access, accounts, and credentials</p>
        </div>
        <div className="header-actions">
          {hasPermission('User.Create') && (
            <button className="btn-primary" onClick={openAddModal}>
              <FiPlus /> Add User
            </button>
          )}
        </div>
      </div>

      <div className="list-controls card">
        <div className="search-box">
          <FiSearch className="search-icon" />
          <input
            type="text"
            placeholder="Search by username or email..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
        </div>
      </div>

      <div className="table-container card">
        <table className="data-table">
          <thead>
            <tr>
              <th>User</th>
              <th>Role</th>
              <th>Status</th>
              <th>Created At</th>
              <th className="actions-col">Actions</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan="5" className="text-center py-4">Loading data...</td>
              </tr>
            ) : users.length === 0 ? (
              <tr>
                <td colSpan="5" className="text-center py-4">No users found</td>
              </tr>
            ) : (
              users.map((user) => (
                <tr key={user.id}>
                  <td>
                    <div className="font-medium">{user.username}</div>
                    <div className="text-sm text-muted">{user.email}</div>
                  </td>
                  <td>
                    <span className="badge-neutral" style={{ display: 'flex', alignItems: 'center', gap: '0.25rem', width: 'fit-content' }}>
                      <FiShield size={12}/> {user.roleName}
                    </span>
                  </td>
                  <td>
                    <div className="status-toggle">
                      <label className="switch">
                        <input 
                          type="checkbox" 
                          checked={user.isActive} 
                          onChange={() => handleToggleStatus(user.id, user.isActive)}
                          disabled={!hasPermission('User.Edit') || user.username === 'admin'}
                        />
                        <span className="slider round"></span>
                      </label>
                      <span className={`text-sm ${user.isActive ? 'text-success' : 'text-muted'}`}>
                        {user.isActive ? 'Active' : 'Inactive'}
                      </span>
                    </div>
                  </td>
                  <td>{dayjs(user.createdAt).format('MMM D, YYYY')}</td>
                  <td className="actions-cell">
                    {hasPermission('User.Edit') && (
                      <>
                        <button className="action-btn edit" onClick={() => openEditModal(user)} title="Edit Role">
                          <FiEdit2 />
                        </button>
                        <button className="action-btn warning" onClick={() => handleResetPassword(user.id)} title="Reset Password">
                          <FiKey />
                        </button>
                      </>
                    )}
                    {hasPermission('User.Delete') && user.username !== 'admin' && (
                      <button className="action-btn delete" onClick={() => handleDeleteClick(user)} title="Delete">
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
            <button 
              disabled={page === 1} 
              onClick={() => handlePageChange(page - 1)}
              className="page-btn"
            >
              Previous
            </button>
            <span className="page-info">
              Page {page} of {totalPages}
            </span>
            <button 
              disabled={page === totalPages} 
              onClick={() => handlePageChange(page + 1)}
              className="page-btn"
            >
              Next
            </button>
          </div>
        )}
      </div>

      {isModalOpen && (
        <UserForm 
          user={selectedUser} 
          onClose={() => setIsModalOpen(false)} 
          onSuccess={handleModalSuccess} 
        />
      )}

      <ConfirmModal
        isOpen={deleteModalOpen}
        title="Delete User"
        message={`Are you sure you want to delete the user "${userToDelete?.username}"? This action cannot be undone.`}
        onConfirm={confirmDelete}
        onCancel={() => setDeleteModalOpen(false)}
        isLoading={isDeleting}
      />
    </div>
  );
};

export default UserList;
