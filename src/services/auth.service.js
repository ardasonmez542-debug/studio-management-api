// Yönetici girişi.
import { get, post } from '../api.js';

export const getCurrentAdmin = (options) => get('/api/auth/getCurrentAdmin', options);
export const login = (body) => post('/api/auth/login', body);
export const logout = () => post('/api/auth/logout');
