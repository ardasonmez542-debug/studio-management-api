// Üyeler, üyelik satışı, ödemeler ve giriş kayıtları.
import { request } from '../api.js';
const send = (method, path, body) => request(path, { method, body });

export const getMembers = (options) => request('/api/members/getMembers', options);
export const getMemberById = (id, options) => request(`/api/members/getMemberById/${id}`, options);
export const createMember = (body) => send('POST', '/api/members/createMember', body);
export const updateMember = (id, body) => send('PUT', `/api/members/updateMember/${id}`, body);
export const setMemberActive = (id, isActive) => send('PUT', `/api/members/setMemberActive/${id}`, { isActive });
export const sellMembership = (id, body) => send('POST', `/api/members/sellMembership/${id}`, body);

export const getPayments = (month, options) => request(`/api/memberships/getPayments?month=${month}`, options);
export const addPayment = (membershipId, body) => send('POST', `/api/memberships/addPayment/${membershipId}`, body);
export const cancelMembership = (membershipId) => send('POST', `/api/memberships/cancelMembership/${membershipId}`);

export const getCheckIns = (options) => request('/api/check-ins/getCheckIns', options);
export const createCheckIn = (memberId) => send('POST', '/api/check-ins/createCheckIn', { memberId });
export const deleteCheckIn = (id) => send('DELETE', `/api/check-ins/deleteCheckIn/${id}`);
