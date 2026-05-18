import React, { useState } from 'react';
import PawBackground from '../../components/PawBackground/PawBackground';
import DashboardLayout from '../../components/DashboardLayout/DashboardLayout';
import EmptyState from '../../components/EmptyState/EmptyState';
import './VetDashboard.css';

// Gerçek veri API'den gelecek 
// real data will come from API
const appointments = [];
const patients = [];
const notes = [];
const notifications = [];

const STATUS_LABEL = { 0: 'Bekliyor', 1: 'Devam Ediyor', 2: 'Tamamlandı', 3: 'İptal' };
const STATUS_CLASS = { 0: 'badge-gray', 1: 'badge-blue', 2: 'badge-green', 3: 'badge-red' };
const DOT_CLASS = { 0: 'upcoming', 1: 'current', 2: 'done', 3: 'cancelled' };


const NOTIF_STYLE = {
    0: { icon: 'ℹ️', cls: 'notif-info' },
    1: { icon: '⚠️', cls: 'notif-warning' },
    2: { icon: '✅', cls: 'notif-success' },
};

const VetDashboard = () => {
    // Risk kontrol formu — Species, Disease, Drug tabloları API'den gelecek
    // Risk control form - Species, Disease, Drug tables will come from API
    const [riskForm, setRiskForm] = useState({
        species: '', subtype: '', age_in_months: '', disease: '', drug: '',
    });

    // RiskAssessment result - risk_level, sumary, recommendation
    const [riskResult, setRiskResult] = useState(null);

    // Risk kontrol simülasyonu — POST /api/risk-assessments ile değiştirilecek
    // Risk control simulation - will be replaced with POST /api/risk-assessments
    const handleRiskCheck = (e) => {
        e.preventDefault();
        const age = parseInt(riskForm.age_in_months, 10);
        const isHighRisk = age > 96 || riskForm.disease.includes('Böbrek') || riskForm.disease.includes('Karaciğer');
        const isMedRisk = age > 60;

        if (isHighRisk) {
            setRiskResult({ risk_level: 2, sumary: 'Yüksek Risk', recommendation: 'İlacın dozu düşürülmeli ya da alternatif reçete değerlendirilmelidir. Böbrek ve karaciğer fonksiyonları takip edilmeli.' });
        } else if (isMedRisk) {
            setRiskResult({ risk_level: 1, sumary: 'Orta Risk', recommendation: 'Standart dozun %75\'i ile başlanması önerilir. Tedavi sürecinde rutin takip yeterli.' });
        } else {
            setRiskResult({ risk_level: 0, sumary: 'Düşük Risk', recommendation: 'Kontraendikasyon bulunmadı. Standart doz uygulanabilir.' });
        }
    };

    const riskLevelLabel = { 0: '🟢 Düşük Risk', 1: '🟡 Orta Risk', 2: '🔴 Yüksek Risk' };
    const riskLevelClass = { 0: 'risk-low', 1: 'risk-medium', 2: 'risk-high' };

    // Hasta arama
    // animal search
    const [search, setSearch] = useState('');
    const filteredPatients = patients.filter(p =>
        p.name?.toLowerCase().includes(search.toLowerCase()) ||
        p.owner_name?.toLowerCase().includes(search.toLowerCase())
    );

    return (
        <>
            <PawBackground />
            <div style={{ position: 'relative', zIndex: 1 }}>
                <DashboardLayout role="vet" userName="">
                    <div className="welcome-bar">
                        <div>
                            <h1 className="welcome-title"> Veteriner Hekim Minel Yazılıtaş</h1>
                            <p className="welcome-sub">
                                {appointments.length > 0
                                    ? `Bugün ${appointments.length} randevunuz var.`
                                    : 'Bugün için planlanmış randevu bulunmuyor.'}
                            </p>
                        </div>
                        <div className="welcome-stats">
                            <div className="stat-chip">📅 {appointments.length} Randevu</div>
                            <div className="stat-chip">🐾 {patients.length} Hasta</div>
                        </div>
                    </div>

                    <div className="dash-grid dash-grid-2">
                        <section className="dash-section">
                            <h2 className="section-title">Bugünkü Randevular</h2>
                            <div className="dash-card">
                                <div className="card-title">GÜNLÜK TAKVİM</div>
                                {appointments.length === 0 ? (
                                    <EmptyState
                                        icon="📅"
                                        title="Bugün için randevu bulunmuyor."
                                        sub="Yeni randevu oluşturulduğunda burada görünecek."
                                    />
                                ) : (
                                    appointments.map(appt => {
                                        const dt = new Date(appt.appointment_date);
                                        const time = `${dt.getHours()}:${String(dt.getMinutes()).padStart(2, '0')}`;
                                        return (
                                            <div key={appt.id} className={`appt-timeline-row ${appt.status === 1 ? 'current-appt' : ''}`}>
                                                <div className="appt-time">{time}</div>
                                                <div className="appt-dot-line">
                                                    <div className={`appt-dot ${DOT_CLASS[appt.status]}`} />
                                                    <div className="appt-line" />
                                                </div>
                                                <div className="appt-info-vet">
                                                    <div className="row-title">
                                                        {appt.animal_name}
                                                        <span className="species-tag">{appt.animal_species}</span>
                                                    </div>
                                                    <div className="row-sub">{appt.owner_name} · {appt.type}</div>
                                                </div>
                                                <span className={`badge ${STATUS_CLASS[appt.status]}`}>
                                                    {STATUS_LABEL[appt.status]}
                                                </span>
                                            </div>
                                        );
                                    })
                                )}
                            </div>
                        </section>

                        <section className="dash-section">
                            <h2 className="section-title">Hasta Listesi</h2>
                            <div className="dash-card">
                                <div className="patient-search">
                                    <span>🔍</span>
                                    <input
                                        type="text"
                                        placeholder="Hasta adı veya sahip ara..."
                                        value={search}
                                        onChange={e => setSearch(e.target.value)}
                                        className="patient-search-input"
                                    />
                                </div>
                                {patients.length === 0 ? (
                                    <EmptyState
                                        icon="🐾"
                                        title="Henüz hasta kaydı bulunmuyor."
                                        sub="İlk hasta kaydınızı oluşturarak başlayın."
                                    />
                                ) : filteredPatients.length === 0 ? (
                                    <EmptyState
                                        icon="🔍"
                                        title="Arama sonucu bulunamadı."
                                        sub="Farklı bir isim veya tür deneyin."
                                    />
                                ) : (
                                    <div className="patient-list">
                                        {filteredPatients.map(p => (
                                            <div key={p.id} className="patient-row">
                                                <div className="patient-avatar">{p.icon}</div>
                                                <div>
                                                    <div className="row-title">
                                                        {p.name}
                                                        <span className="species-tag">{p.species?.name}</span>
                                                    </div>
                                                    <div className="row-sub">
                                                        {p.owner_name} · {Math.floor(p.age_in_months / 12)} yaş · {p.weight_kg} kg
                                                    </div>
                                                </div>
                                                <div className="patient-last-visit">Son: {p.last_visit}</div>
                                            </div>
                                        ))}
                                    </div>
                                )}
                            </div>
                        </section>
                    </div>

                    <section className="dash-section">
                        <h2 className="section-title">İlaç Risk Kontrolü</h2>
                        <div className="dash-card risk-card">
                            <div className="card-title">KLİNİK KARAR DESTEK</div>
                            <form onSubmit={handleRiskCheck} className="risk-form">
                                <div className="risk-fields">
                                    <div className="risk-field">
                                        <label>Tür</label>
                                        <select
                                            value={riskForm.species}
                                            onChange={e => setRiskForm({ ...riskForm, species: e.target.value })}
                                            required
                                        >
                                            <option value="">Tür seçin</option>
                                        </select>
                                    </div>
                                    <div className="risk-field">
                                        <label>Alt Tür</label>
                                        <select
                                            value={riskForm.subtype}
                                            onChange={e => setRiskForm({ ...riskForm, subtype: e.target.value })}
                                        >
                                            <option value="">Alt tür seçin</option>
                                        </select>
                                    </div>
                                    <div className="risk-field">
                                        <label>Yaş (ay)</label>
                                        <input
                                            type="number"
                                            placeholder="örn. 84"
                                            min="1"
                                            max="300"
                                            value={riskForm.age_in_months}
                                            onChange={e => setRiskForm({ ...riskForm, age_in_months: e.target.value })}
                                            required
                                        />
                                    </div>
                                    <div className="risk-field">
                                        <label>Hastalık</label>
                                        <select
                                            value={riskForm.disease}
                                            onChange={e => setRiskForm({ ...riskForm, disease: e.target.value })}
                                            required
                                        >
                                            <option value="">Hastalık seçin</option>
                                        </select>
                                    </div>
                                    <div className="risk-field">
                                        <label>İlaç</label>
                                        <select
                                            value={riskForm.drug}
                                            onChange={e => setRiskForm({ ...riskForm, drug: e.target.value })}
                                            required
                                        >
                                            <option value="">İlaç seçin</option>
                                        </select>
                                    </div>
                                </div>
                                <button type="submit" className="risk-btn">Risk Kontrol Et</button>
                            </form>

                            {riskResult && (
                                <div className={`risk-result ${riskLevelClass[riskResult.risk_level]}`}>
                                    <div className="risk-level-label">
                                        {riskLevelLabel[riskResult.risk_level]}
                                    </div>
                                    <p style={{ fontWeight: 600, marginBottom: '4px' }}>{riskResult.sumary}</p>
                                    <p>{riskResult.recommendation}</p>
                                </div>
                            )}
                        </div>
                    </section>

                    <div className="dash-grid dash-grid-2">
                        <section className="dash-section">
                            <h2 className="section-title">Klinik Notlar</h2>
                            <div className="dash-card">
                                <div className="card-title">SON NOTLAR</div>
                                {notes.length === 0 ? (
                                    <EmptyState
                                        icon="📋"
                                        title="Henüz klinik not eklenmedi."
                                        sub="Hasta notlarınız burada görünecek."
                                    />
                                ) : (
                                    notes.map(note => (
                                        <div key={note.id} className="note-row">
                                            <div className="note-pet">{note.animal_name}</div>
                                            <div className="row-title" style={{ fontSize: '0.85rem', marginBottom: '4px' }}>
                                                {note.title}
                                            </div>
                                            <p className="note-text">{note.notes}</p>
                                            <div className="note-date">{note.created_at}</div>
                                        </div>
                                    ))
                                )}
                            </div>
                        </section>

                        <section className="dash-section">
                            <h2 className="section-title">Bildirimler</h2>
                            <div className="dash-card">
                                {notifications.length === 0 ? (
                                    <EmptyState
                                        icon="🔔"
                                        title="Yeni bildirim bulunmuyor."
                                        sub="Randevu ve hasta bildirimleri burada görünecek."
                                    />
                                ) : (
                                    notifications.map(n => {
                                        const style = NOTIF_STYLE[n.type];
                                        return (
                                            <div key={n.id}
                                                className={`notif-card ${style.cls} ${n.is_read ? 'is-read' : ''}`}
                                                style={{ marginBottom: '8px' }}>
                                                <span>{style.icon}</span>
                                                <div>
                                                    <div style={{ fontWeight: 700, fontSize: '0.85rem' }}>{n.title}</div>
                                                    <div style={{ fontSize: '0.82rem' }}>{n.message}</div>
                                                </div>
                                            </div>
                                        );
                                    })
                                )}
                            </div>
                        </section>
                    </div>
                </DashboardLayout>
            </div>
        </>
    );
};

export default VetDashboard;
