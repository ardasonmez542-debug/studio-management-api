// Üyeler, üyelik satışı, ödemeler ve giriş kayıtları.
import { get, post, put, remove } from '../api.js';

export const getMembers = (options) => get('/api/members/getMembers', options);
export const getMemberById = (id, options) => get(`/api/members/getMemberById/${id}`, options);
export const createMember = (body) => post('/api/members/createMember', body);
export const updateMember = (id, body) => put(`/api/members/updateMember/${id}`, body);
export const setMemberActive = (id, isActive) => put(`/api/members/setMemberActive/${id}`, { isActive });
export const sellMembership = (id, body) => post(`/api/members/sellMembership/${id}`, body);

export const getPayments = (month, options) => get(`/api/memberships/getPayments?month=${month}`, options);
export const addPayment = (membershipId, body) => post(`/api/memberships/addPayment/${membershipId}`, body);
export const cancelMembership = (membershipId) => post(`/api/memberships/cancelMembership/${membershipId}`);

export const getCheckIns = (options) => get('/api/check-ins/getCheckIns', options);
export const createCheckIn = (memberId) => post('/api/check-ins/createCheckIn', { memberId });
export const deleteCheckIn = (id) => remove(`/api/check-ins/deleteCheckIn/${id}`);
