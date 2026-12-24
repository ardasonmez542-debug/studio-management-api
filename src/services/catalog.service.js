// Paketler, salonlar, eğitmenler ve ders türleri.
import { request } from '../api.js';
const catalog = (path, one, many) => ({
  list: (options) => request(`/api/${path}/get${many}`, options),
  create: (body) => request(`/api/${path}/create${one}`, { method: 'POST', body }),
  update: (id, body) => request(`/api/${path}/update${one}/${id}`, { method: 'PUT', body }),
  remove: (id) => request(`/api/${path}/delete${one}/${id}`, { method: 'DELETE' }),
});
export const plans = catalog('plans', 'Plan', 'Plans');
export const setPlanActive = (id, isActive) => request(`/api/plans/setPlanActive/${id}`, { method: 'PUT', body: { isActive } });
export const rooms = catalog('rooms', 'Room', 'Rooms');
export const trainers = catalog('trainers', 'Trainer', 'Trainers');
export const classTypes = catalog('class-types', 'ClassType', 'ClassTypes');
