// Ders programı ve rezervasyonlar.
import { get, post, put, remove } from '../api.js';

export const getSessions = (from, to, options) => get(`/api/sessions/getSessions?from=${from}&to=${to}`, options);
export const createSession = (body) => post('/api/sessions/createSession', body);
export const updateSession = (id, body) => put(`/api/sessions/updateSession/${id}`, body);
export const deleteSession = (id) => remove(`/api/sessions/deleteSession/${id}`);

export const getAttendees = (id, options) => get(`/api/sessions/getAttendees/${id}`, options);
export const bookMember = (id, memberId) => post(`/api/sessions/bookMember/${id}`, { memberId });
export const cancelBooking = (id, memberId) => remove(`/api/sessions/cancelBooking/${id}/${memberId}`);
