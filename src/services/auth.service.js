import { request } from '../api.js';
export const getCurrentAdmin = (options) => request('/api/auth/getCurrentAdmin', options);
export const login = (body) => request('/api/auth/login', { method: 'POST', body });
export const logout = () => request('/api/auth/logout', { method: 'POST' });
