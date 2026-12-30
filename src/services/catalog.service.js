// Yönetim bölümündeki dört liste. Hepsinde aynı işlemler vardır: list, create, update, remove.
import { get, post, put, remove } from '../api.js';

export const plans = {
  list: (options) => get('/api/plans/getPlans', options),
  create: (body) => post('/api/plans/createPlan', body),
  update: (id, body) => put(`/api/plans/updatePlan/${id}`, body),
};
// Paket silinmez, satışa kapatılır.
export const setPlanActive = (id, isActive) => put(`/api/plans/setPlanActive/${id}`, { isActive });

export const trainers = {
  list: (options) => get('/api/trainers/getTrainers', options),
  create: (body) => post('/api/trainers/createTrainer', body),
  update: (id, body) => put(`/api/trainers/updateTrainer/${id}`, body),
  remove: (id) => remove(`/api/trainers/deleteTrainer/${id}`),
};

export const rooms = {
  list: (options) => get('/api/rooms/getRooms', options),
  create: (body) => post('/api/rooms/createRoom', body),
  update: (id, body) => put(`/api/rooms/updateRoom/${id}`, body),
  remove: (id) => remove(`/api/rooms/deleteRoom/${id}`),
};

export const classTypes = {
  list: (options) => get('/api/class-types/getClassTypes', options),
  create: (body) => post('/api/class-types/createClassType', body),
  update: (id, body) => put(`/api/class-types/updateClassType/${id}`, body),
  remove: (id) => remove(`/api/class-types/deleteClassType/${id}`),
};
