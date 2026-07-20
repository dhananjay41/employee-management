import { useState, useEffect } from 'react';
import { employeeService } from '../../api/employeeService';
import { departmentService } from '../../api/departmentService';
import { useAuthStore } from '../../store/authStore';
import toast from 'react-hot-toast';
import { FiPlus, FiEdit2, FiTrash2, FiSearch, FiFilter, FiUser } from 'react-icons/fi';
import dayjs from 'dayjs';
import EmployeeForm from './EmployeeForm';
import ConfirmModal from '../../components/ConfirmModal';
import './EmployeeList.css';

const EmployeeList = () => {
  const { hasPermission } = useAuthStore();
  const [employees, setEmployees] = useState([]);
  const [departments, setDepartments] = useState([]);
  const [totalCount, setTotalCount] = useState(0);
  const [isLoading, setIsLoading] = useState(true);
  
  // Filters
  const [searchTerm, setSearchTerm] = useState('');
  const [deptFilter, setDeptFilter] = useState('');
  const [statusFilter, setStatusFilter] = useState('');
  
  const [page, setPage] = useState(1);
  const pageSize = 10;
  
  // Modal state
  const [isModalOpen, setIsModalOpen] = useState(false);
  const [selectedEmployee, setSelectedEmployee] = useState(null);

  // Delete confirm state
  const [deleteModalOpen, setDeleteModalOpen] = useState(false);
  const [employeeToDelete, setEmployeeToDelete] = useState(null);
  const [isDeleting, setIsDeleting] = useState(false);

  const fetchEmployees = async (currentPage = page, search = searchTerm, dept = deptFilter, stat = statusFilter) => {
    setIsLoading(true);
    try {
      const response = await employeeService.getPaginated(currentPage, pageSize, search, dept, stat, 'createdAt', true);
      if (response.success) {
        setEmployees(response.data.items);
        setTotalCount(response.data.totalCount);
      }
    } catch (error) {
      toast.error('Failed to load employees');
    } finally {
      setIsLoading(false);
    }
  };

  const fetchDepartments = async () => {
    try {
      const response = await departmentService.getActive();
      if (response.success) {
        setDepartments(response.data);
      }
    } catch (error) {
      console.error('Failed to load departments for filters');
    }
  };

  useEffect(() => {
    fetchDepartments();
  }, []);

  useEffect(() => {
    const delayDebounceFn = setTimeout(() => {
      fetchEmployees(1, searchTerm, deptFilter, statusFilter);
    }, 500);
    return () => clearTimeout(delayDebounceFn);
  }, [searchTerm, deptFilter, statusFilter]);

  const handlePageChange = (newPage) => {
    setPage(newPage);
    fetchEmployees(newPage);
  };

  const handleDeleteClick = (employee) => {
    setEmployeeToDelete(employee);
    setDeleteModalOpen(true);
  };

  const confirmDelete = async () => {
    if (!employeeToDelete) return;
    setIsDeleting(true);
    try {
      await employeeService.delete(employeeToDelete.id);
      toast.success('Employee deleted successfully');
      setDeleteModalOpen(false);
      setEmployeeToDelete(null);
      fetchEmployees();
    } catch (error) {
      const msg = error.response?.data?.message || 'Failed to delete employee';
      toast.error(msg);
    } finally {
      setIsDeleting(false);
    }
  };

  const openAddModal = () => {
    setSelectedEmployee(null);
    setIsModalOpen(true);
  };

  const openEditModal = (employee) => {
    setSelectedEmployee(employee);
    setIsModalOpen(true);
  };

  const handleModalSuccess = () => {
    setIsModalOpen(false);
    fetchEmployees();
  };

  const totalPages = Math.ceil(totalCount / pageSize);

  const getStatusBadgeClass = (status) => {
    switch(status) {
      case 'Active': return 'active';
      case 'OnLeave': return 'warning';
      case 'Terminated': return 'danger';
      default: return 'inactive';
    }
  };

  return (
    <div className="list-container animate-fade-in">
      <div className="list-header">
        <div>
          <h2>Employees</h2>
          <p>Manage your workforce, roles, and statuses</p>
        </div>
        <div className="header-actions">
          {hasPermission('Employee.Export') && (
            <button className="btn-secondary" onClick={() => toast('Export feature coming soon!')}>
              Export List
            </button>
          )}
          {hasPermission('Employee.Create') && (
            <button className="btn-primary" onClick={openAddModal}>
              <FiPlus /> Add Employee
            </button>
          )}
        </div>
      </div>

      <div className="list-controls card">
        <div className="search-box">
          <FiSearch className="search-icon" />
          <input
            type="text"
            placeholder="Search by name, email, or code..."
            value={searchTerm}
            onChange={(e) => setSearchTerm(e.target.value)}
          />
        </div>
        
        <div className="filter-box">
          <FiFilter className="filter-icon" />
          <select value={deptFilter} onChange={(e) => setDeptFilter(e.target.value)}>
            <option value="">All Departments</option>
            {departments.map(dept => (
              <option key={dept.id} value={dept.id}>{dept.name}</option>
            ))}
          </select>
        </div>

        <div className="filter-box">
          <select value={statusFilter} onChange={(e) => setStatusFilter(e.target.value)}>
            <option value="">All Statuses</option>
            <option value="Active">Active</option>
            <option value="OnLeave">On Leave</option>
            <option value="Terminated">Terminated</option>
          </select>
        </div>
      </div>

      <div className="table-container card">
        <table className="data-table">
          <thead>
            <tr>
              <th>Employee</th>
              <th>Contact Info</th>
              <th>Department</th>
              <th>Status</th>
              <th>Joining Date</th>
              <th className="actions-col">Actions</th>
            </tr>
          </thead>
          <tbody>
            {isLoading ? (
              <tr>
                <td colSpan="6" className="text-center py-4">Loading data...</td>
              </tr>
            ) : employees.length === 0 ? (
              <tr>
                <td colSpan="6" className="text-center py-4">No employees found</td>
              </tr>
            ) : (
              employees.map((emp) => (
                <tr key={emp.id}>
                  <td>
                    <div className="employee-cell">
                      <div className="avatar">
                        {emp.photoPath ? (
                          <img 
                            src={emp.photoPath.startsWith('http') ? emp.photoPath : `http://localhost:5000${emp.photoPath}`} 
                            alt={emp.fullName} 
                          />
                        ) : (
                          <FiUser className="avatar-icon" />
                        )}
                      </div>
                      <div>
                        <div className="font-medium">{emp.fullName}</div>
                        <div className="text-sm text-muted">{emp.employeeCode} • {emp.designation}</div>
                      </div>
                    </div>
                  </td>
                  <td>
                    <div>{emp.email}</div>
                    {emp.phone && <div className="text-muted text-sm">{emp.phone}</div>}
                  </td>
                  <td>
                    <span className="badge-neutral">{emp.departmentName}</span>
                  </td>
                  <td>
                    <span className={`status-badge ${getStatusBadgeClass(emp.status)}`}>
                      {emp.status}
                    </span>
                  </td>
                  <td>{dayjs(emp.joiningDate).format('MMM D, YYYY')}</td>
                  <td className="actions-cell">
                    {hasPermission('Employee.Edit') && (
                      <button className="action-btn edit" onClick={() => openEditModal(emp)} title="Edit">
                        <FiEdit2 />
                      </button>
                    )}
                    {hasPermission('Employee.Delete') && (
                      <button className="action-btn delete" onClick={() => handleDeleteClick(emp)} title="Delete">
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
        <EmployeeForm 
          employee={selectedEmployee} 
          departments={departments}
          onClose={() => setIsModalOpen(false)} 
          onSuccess={handleModalSuccess} 
        />
      )}

      <ConfirmModal
        isOpen={deleteModalOpen}
        title="Delete Employee"
        message={`Are you sure you want to delete the employee "${employeeToDelete?.fullName}"? This action cannot be undone.`}
        onConfirm={confirmDelete}
        onCancel={() => setDeleteModalOpen(false)}
        isLoading={isDeleting}
      />
    </div>
  );
};

export default EmployeeList;
