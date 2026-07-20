import { useState, useEffect } from 'react';
import { departmentService } from '../../api/departmentService';
import { useAuthStore } from '../../store/authStore';
import toast from 'react-hot-toast';
import { FiPlus, FiEdit2, FiTrash2, FiSearch, FiPower, FiUsers } from 'react-icons/fi';
import dayjs from 'dayjs';
import DepartmentForm from './DepartmentForm';
import ConfirmModal from '../../components/ConfirmModal';
import './DepartmentList.css';

const DepartmentList = () => {
  const { hasPermission } = useAuthStore();
  const [departments, setDepartments] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(true);
  const [searchTerm, setSearchTerm] = useState('');
  const [page, setPage] = useState(1);
  const pageSize = 10;
  
  // Modal state
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedDept, setSelectedDept] = useState(null);
  
  // Delete confirm state
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [deptToDelete, setDeptToDelete] = useState(null);
  const [isDeleting, setIsDeleting] = useState(false);

  const fetchDepartments = async (currentPage = page, search = searchTerm) => {
    setIsLoading(true);
    try {
      const response = await departmentService.getPaginated(currentPage, pageSize, search, 'createdAt', true);
      if (response.success) {
        setDepartments(response.data.items);
        setTotalCount(response.data.totalCount);
      }
    } catch (error) {
      toast.error('Failed to load departments');
    } finally {
      setIsLoading(false);
    }
  };

  useEffect(() => {
    const delayDebounceFn = setTimeout(() => {
      fetchDepartments(1, searchTerm);
    }, 500);
    return () => clearTimeout(delayDebounceFn);
  }, [searchTerm]);

  const handlePageChange = (newPage) => {
    setPage(newPage);
    fetchDepartments(newPage, searchTerm);
  };

  const handleDeleteClick = (dept) => {
    setDeptToDelete(dept);
    setDeleteModalOpen(true);
  };

  const confirmDelete = async () => {
    if (!deptToDelete) return;
    setIsDeleting(true);
    try {
      await departmentService.delete(deptToDelete.id);
      toast.success('Department deleted successfully');
      setDeleteModalOpen(false);
      setDeptToDelete(null);
      fetchDepartments();
    } catch (error) {
      const msg = error.response?.data?.message || 'Failed to delete department';
      toast.error(msg);
    } finally {
      setIsDeleting(false);
    }
  };

  const handleToggleStatus = async (id) => {
    try {
      await departmentService.toggleStatus(id);
      toast.success('Department status updated');
      fetchDepartments();
    } catch (error) {
      const msg = error.response?.data?.message || 'Failed to update status';
      toast.error(msg);
    }
  };

  const openAddModal = () => {
    setSelectedDept(null);
    setIsModalOpen(true);
  };

  const openEditModal = (dept) => {
    setSelectedDept(dept);
    setIsModalOpen(true);
  };

  const handleModalSuccess = () => {
    setIsModalOpen(false);
    fetchDepartments();
  };

  const totalPages = Math.ceil(totalCount / pageSize);

  return (
    <div className="list-container animate-fade-in">
      <div className="list-header">
        <div>
          <h2>Departments</h2>
          <p>Manage your organization's departments</p>
        </div>
        {hasPermission('Department.Create') && (
          <button className="btn-primary" onClick={openAddModal}>
            <FiPlus /> Add Department
          </button>
        )}
      </div>

      <div className="list-controls card">
        <div className="search-box">
          <FiSearch className="search-icon" />
          <input
            type="text"
            placeholder="Search departments by name or code..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
        </div>
      </div>

      <div className="table-container card">
        <table className="data-table">
          <thead>
            <tr>
              <th>Code</th>
              <th>Name</th>
              <th>Employees</th>
              <th>Status</th>
              <th>Created At</th>
              <th className="actions-col">Actions</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan="6" className="text-center py-4">Loading data...</td>
              </tr>
            ) : departments.length === 0 ? (
              <tr>
                <td colSpan="6" className="text-center py-4">No departments found</td>
              </tr>
            ) : (
              departments.map((dept) => (
                <tr key={dept.id} className={!dept.isActive ? 'inactive-row' : ''}>
                  <td className="font-medium">{dept.code}</td>
                  <td>
                    <div>{dept.name}</div>
                    {dept.description && <div className="text-muted text-sm">{dept.description}</div>}
                  </td>
                  <td>
                    <div className="badge badge-neutral">
                      <FiUsers size={12} style={{ marginRight: '4px' }} />
                      {dept.employeeCount}
                    </div>
                  </td>
                  <td>
                    <span className={`status-badge ${dept.isActive ? 'active' : 'inactive'}`}>
                      {dept.isActive ? 'Active' : 'Inactive'}
                    </span>
                  </td>
                  <td>{dayjs(dept.createdAt).format('MMM D, YYYY')}</td>
                  <td className="actions-cell">
                    {hasPermission('Department.Edit') && (
                      <button className="action-btn edit" onClick={() => openEditModal(dept)} title="Edit">
                        <FiEdit2 />
                      </button>
                    )}
                    {hasPermission('Department.Edit') && (
                      <button 
                        className={`action-btn ${dept.isActive ? 'warning' : 'success'}`} 
                        onClick={() => handleToggleStatus(dept.id)}
                        title={dept.isActive ? 'Deactivate' : 'Activate'}
                      >
                        <FiPower />
                      </button>
                    )}
                    {hasPermission('Department.Delete') && (
                      <button className="action-btn delete" onClick={() => handleDeleteClick(dept)} title="Delete">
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
        <DepartmentForm 
          department={selectedDept} 
          onClose={() => setIsModalOpen(false)} 
          onSuccess={handleModalSuccess} 
        />
      )}

      <ConfirmModal
        isOpen={deleteModalOpen}
        title="Delete Department"
        message={`Are you sure you want to delete the department "${deptToDelete?.name}"? This action cannot be undone.`}
        onConfirm={confirmDelete}
        onCancel={() => setDeleteModalOpen(false)}
        isLoading={isDeleting}
      />
    </div>
  );
};

export default DepartmentList;
