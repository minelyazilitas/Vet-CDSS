import React, { useState } from 'react';
import './DashboardLayout.css';

const OWNER_NAV = [
    { icon: '🏠', label: 'Ana menü', id: 'dashboard' },
    { icon: '🐾', label: 'Evcil Hayvanlarım', id: 'pets' },
    { icon: '💉', label: 'Aşı Takvimi', id: 'vaccinations' },
    { icon: '💊', label: 'İlaç Takibi', id: 'medications' },
    { icon: '📅', label: 'Randevular', id: 'appointments' },
    { icon: '🔔', label: 'Bildirimler', id: 'notifications' },
    { icon: '⚙️', label: 'Ayarlar', id: 'settings' },
];

const VET_NAV = [
    { icon: '🏠', label: 'Ana menü', id: 'dashboard' },
    { icon: '📅', label: 'Randevular', id: 'appointments' },
    { icon: '🐾', label: 'Hasta Listesi', id: 'patients' },
    { icon: '⚠️', label: 'Risk Analizi', id: 'risk' },
    { icon: '📋', label: 'Klinik Notlar', id: 'notes' },
    { icon: '🔔', label: 'Bildirimler', id: 'notifications' },
    { icon: '⚙️', label: 'Ayarlar', id: 'settings' },
];

const DashboardLayout = ({ role, userName, children }) => {
    const [activeNav, setActiveNav] = useState('dashboard');
    const navItems = role === 'vet' ? VET_NAV : OWNER_NAV;

    return (
        <div className="dash-shell">
            <aside className="dash-sidebar">
                <div className="sidebar-brand">
                    <span className="brand-logo">🐾</span>
                    <span className="brand-name">VetCDSS</span>
                </div>

                <nav className="sidebar-nav">
                    {navItems.map(item => (
                        <button
                            key={item.id}
                            className={`nav-item ${activeNav === item.id ? 'active' : ''}`}
                            onClick={() => setActiveNav(item.id)}
                        >
                            <span className="nav-icon">{item.icon}</span>
                            <span className="nav-label">{item.label}</span>
                        </button>
                    ))}
                </nav>
            </aside>

            <div className="dash-main">
                <header className="dash-topbar">
                    <div className="topbar-search">
                        <span className="search-icon">🔍</span>
                        <input type="text" placeholder="Ara..." className="topbar-input" />
                    </div>
                    <div className="topbar-actions">
                        <button className="topbar-icon-btn" title="Bildirimler">
                            🔔
                            <span className="notif-dot" />
                        </button>
                        <div className="topbar-avatar">
                            {userName?.charAt(0).toUpperCase() || 'U'}
                        </div>
                    </div>
                </header>

                <main className="dash-content">
                    {children}
                </main>
            </div>
        </div>
    );
};

export default DashboardLayout;
