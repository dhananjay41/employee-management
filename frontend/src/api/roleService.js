import axiosInstance from './axios';

export const roleService = {
  getPaginated: async (pageNumber = 1, pageSize = 10) => {
    const response = await axiosInstance.get(`/roles?pageNumber=${pageNumber}&pageSize=${pageSize}`);
    return response.data;
  },
  
  getActive: async () => {
    const response = await axiosInstance.get('/roles/active');
    return response.data;
  },

  getAllPermissions: async () => {
    const response = await axiosInstance.get('/roles/permissions');
    return response.data;
  },

  create: async (data) => {
    const response = await axiosInstance.post('/roles', data);
    return response.data;
  },

  update: async (id, data) => {
    const response = await axiosInstance.put(`/roles/${id}`, data);
    return response.data;
  },

  delete: async (id) => {
    const response = await axiosInstance.delete(`/roles/${id}`);
    return response.data;
  }
};
