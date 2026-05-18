const BASE = '/api/prescriptions';

export const prescriptionService = {
  getById: (id) => fetch(`${BASE}/${id}`).then(r => r.json()),
  getByAnimal: (animalId) => fetch(`${BASE}/animal/${animalId}`).then(r => r.json()),
};
