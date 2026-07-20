import axiosInstance from './axios';

export const departmentService = {
  getPaginated: async (pageNumber = 1, pageSize = 10, searchTerm = '', sortBy = '', sortDescending = false) => {
    const params = new URLSearchParams({
      pageNumber,
      pageSize,
      searchTerm,
      sortBy,
      sortDescending
    });
    const response = await axiosInstance.get(`/departments?${params.toString()}`);
    return response.data;
  },

  getActive: async () => {
    const response = await axiosInstance.get('/departments/active');
    return response.data;
  },

  getById: async (id) => {
    const response = await axiosInstance.get(`/departments/${id}`);
    return response.data;
  },

  create: async (data) => {
    const response = await axiosInstance.post('/departments', data);
    return response.data;
  },

  update: async (id, data) => {
    const response = await axiosInstance.put(`/departments/${id}`, data);
    return response.data;
  },

  delete: async (id) => {
    const response = await axiosInstance.delete(`/departments/${id}`);
    return response.data;
  },

  toggleStatus: async (id) => {
    const response = await axiosInstance.patch(`/departments/${id}/toggle-status`);
    return response.data;
  }
};
