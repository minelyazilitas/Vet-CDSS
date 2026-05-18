const BASE = '/api/appointments';

export const appointmentService = {
  getByAnimal: (animalId) => fetch(`${BASE}/animal/${animalId}`).then(r => r.json()),
  getByVet: (vetId) => fetch(`${BASE}/veterinarian/${vetId}`).then(r => r.json()),
  getById: (id) => fetch(`${BASE}/${id}`).then(r => r.json()),
  schedule: (data) =>
    fetch(BASE, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(data) }).then(r => r.json()),
  cancel: (id) => fetch(`${BASE}/${id}/cancel`, { method: 'PATCH' }),
};
