const BASE = '/api/notifications';

export const notificationService = {
  getUnread: (userId) => fetch(`${BASE}/user/${userId}/unread`).then(r => r.json()),
  markRead: (id) => fetch(`${BASE}/${id}/read`, { method: 'PATCH' }),
};
