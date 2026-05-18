const BASE = '/api/riskassessments';

export const riskService = {
  check: (payload) => fetch(`${BASE}/check`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(payload),
  }).then(r => r.json()),
};
