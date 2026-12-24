// Ders programı ve rezervasyonlar.
import { request } from '../api.js';
export const getSessions = (from, to, options) => request(`/api/sessions/getSessions?from=${from}&to=${to}`, options);
export const createSession = (body) => request('/api/sessions/createSession', { method: 'POST', body });
export const updateSession = (id, body) => request(`/api/sessions/updateSession/${id}`, { method: 'PUT', body });
export const deleteSession = (id) => request(`/api/sessions/deleteSession/${id}`, { method: 'DELETE' });
export const getAttendees = (id, options) => request(`/api/sessions/getAttendees/${id}`, options);
export const bookMember = (id, memberId) => request(`/api/sessions/bookMember/${id}`, { method: 'POST', body: { memberId } });
export const cancelBooking = (id, memberId) => request(`/api/sessions/cancelBooking/${id}/${memberId}`, { method: 'DELETE' });
