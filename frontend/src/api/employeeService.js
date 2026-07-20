import axiosInstance from './axios';

export const employeeService = {
  getPaginated: async (pageNumber = 1, pageSize = 10, searchTerm = '', departmentId = '', status = '', sortBy = '', sortDescending = false) => {
    const params = new URLSearchParams();
    params.append('pageNumber', pageNumber);
    params.append('pageSize', pageSize);
    if (searchTerm) params.append('searchTerm', searchTerm);
    if (departmentId) params.append('departmentId', departmentId);
    if (status) params.append('status', status);
    if (sortBy) params.append('sortBy', sortBy);
    if (sortDescending) params.append('sortDescending', sortDescending);

    const response = await axiosInstance.get(`/employees?${params.toString()}`);
    return response.data;
  },

  getById: async (id) => {
    const response = await axiosInstance.get(`/employees/${id}`);
    return response.data;
  },

  create: async (data) => {
    const response = await axiosInstance.post('/employees', data);
    return response.data;
  },

  update: async (id, data) => {
    const response = await axiosInstance.put(`/employees/${id}`, data);
    return response.data;
  },

  delete: async (id) => {
    const response = await axiosInstance.delete(`/employees/${id}`);
    return response.data;
  },

  uploadPhoto: async (id, file) => {
    const formData = new FormData();
    formData.append('file', file);
    
    const response = await axiosInstance.post(`/employees/${id}/photo`, formData, {
      headers: {
        'Content-Type': 'multipart/form-data'
      }
    });
    return response.data;
  }
};
