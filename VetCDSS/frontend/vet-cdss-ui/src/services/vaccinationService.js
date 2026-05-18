const BASE = '/api/vaccinations';

export const vaccinationService = {
  getByAnimal: (animalId) => fetch(`${BASE}/animal/${animalId}`).then(r => r.json()),
  getById: (id) => fetch(`${BASE}/${id}`).then(r => r.json()),
  getUpcoming: (animalId, days = 30) =>
    fetch(`${BASE}/animal/${animalId}/upcoming?days=${days}`).then(r => r.json()),
  create: (data) =>
    fetch(BASE, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(data) }).then(r => r.json()),
  delete: (id) => fetch(`${BASE}/${id}`, { method: 'DELETE' }),
};
