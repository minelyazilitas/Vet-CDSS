import React from 'react';
import './EmptyState.css';

/**
 * Reusable empty state bileşeni — her boş liste bölümü için kullanılır.
 * Props:
 *   icon    → emoji veya küçük ikon
 *   title   → ana mesaj
 *   sub     → açıklama (isteğe bağlı)
 */
const EmptyState = ({ icon = '📭', title, sub }) => (
    <div className="empty-state">
        <div className="empty-icon">{icon}</div>
        <div className="empty-title">{title}</div>
        {sub && <div className="empty-sub">{sub}</div>}
    </div>
);

export default EmptyState;
