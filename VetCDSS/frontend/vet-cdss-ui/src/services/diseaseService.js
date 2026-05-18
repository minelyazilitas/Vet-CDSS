const BASE = '/api/diseases';

export const diseaseService = {
  getAll: () => fetch(BASE).then(r => r.json()),
  getById: (id) => fetch(`${BASE}/${id}`).then(r => r.json()),
  create: (data) => fetch(BASE, { method: 'POST', headers: { 'Content-Type': 'application/json' }, body: JSON.stringify(data) }).then(r => r.json()),
};
