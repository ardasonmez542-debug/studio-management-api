import { request } from '../api.js';
export const getDashboard = (options) => request('/api/dashboard/getDashboard', options);
