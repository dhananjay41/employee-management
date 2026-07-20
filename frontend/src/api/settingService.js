import axiosInstance from './axios';

export const settingService = {
  getAll: async () => {
    const response = await axiosInstance.get('/settings');
    return response.data;
  },

  updateBatch: async (settings) => {
    const response = await axiosInstance.put('/settings/batch', { settings });
    return response.data;
  }
};
