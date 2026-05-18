const BASE = '/api/medications';

export const medicationService = {
  getByAnimal: (animalId) => fetch(`${BASE}/animal/${animalId}`).then(r => r.json()),
  getById: (id) => fetch(`${BASE}/${id}`).then(r => r.json()),
  create: (data) =>
    fetch(BASE, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(data) }).then(r => r.json()),
};
