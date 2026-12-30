// Genel Bakış sayfasının verisi.
import { get } from '../api.js';

export const getDashboard = (options) => get('/api/dashboard/getDashboard', options);
