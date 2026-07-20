import axiosInstance from './axios';

export const userService = {
  getPaginated: async (pageNumber = 1, pageSize = 10, searchTerm = '') => {
    const params = new URLSearchParams();
    params.append('pageNumber', pageNumber);
    params.append('pageSize', pageSize);
    if (searchTerm) params.append('searchTerm', searchTerm);
    
    const response = await axiosInstance.get(`/users?${params.toString()}`);
    return response.data;
  },

  create: async (data) => {
    const response = await axiosInstance.post('/users', data);
    return response.data;
  },

  update: async (id, data) => {
    const response = await axiosInstance.put(`/users/${id}`, data);
    return response.data;
  },

  toggleStatus: async (id) => {
    const response = await axiosInstance.patch(`/users/${id}/status`);
    return response.data;
  },

  resetPassword: async (id, data) => {
    const response = await axiosInstance.post(`/users/${id}/reset-password`, data);
    return response.data;
  },

  delete: async (id) => {
    const response = await axiosInstance.delete(`/users/${id}`);
    return response.data;
  }
};
