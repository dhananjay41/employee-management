import axiosInstance from './axios';

export const auditLogService = {
  getPaginated: async (pageNumber = 1, pageSize = 20, userId = '', entityName = '') => {
    const params = new URLSearchParams();
    params.append('pageNumber', pageNumber);
    params.append('pageSize', pageSize);
    if (userId) params.append('userId', userId);
    if (entityName) params.append('entityName', entityName);
    
    const response = await axiosInstance.get(`/audit-logs?${params.toString()}`);
    return response.data;
  }
};
