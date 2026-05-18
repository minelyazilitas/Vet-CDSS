import React from 'react';
import PawBackground from '../../components/PawBackground/PawBackground';
import DashboardLayout from '../../components/DashboardLayout/DashboardLayout';
import EmptyState from '../../components/EmptyState/EmptyState';
import './OwnerDashboard.css';

// Gerçek veri API bağlantısı yapıldığında bu diziler doldurulacak
// real data will be fetched from the API
const pets = [];
const vaccinations = [];
const medications = [];
const appointments = [];
const notes = [];
const notifications = [];

const APPT_STATUS = { 0: 'Bekliyor', 1: 'Onaylandı', 2: 'Tamamlandı', 3: 'İptal' };
const APPT_BADGE = { 0: 'badge-gray', 1: 'badge-green', 2: 'badge-blue', 3: 'badge-red' };
const NOTIF_STYLE = {
    0: { icon: 'ℹ️', cls: 'notif-info' },
    1: { icon: '⚠️', cls: 'notif-warning' },
    2: { icon: '✅', cls: 'notif-success' },
};
const SEX_LABEL = { 0: 'Dişi', 1: 'Erkek' };

const OwnerDashboard = () => {
    const urgentCount = vaccinations.filter(v => v.days_left <= 7).length;

    return (
        <>
            <PawBackground />
            <div style={{ position: 'relative', zIndex: 1 }}>
                <DashboardLayout role="owner" userName="">
                    <div className="welcome-bar">
                        <div>
                            <h1 className="welcome-title">Hoş geldiniz</h1>
                        </div>
                        <div className="welcome-stats">
                            <div className="stat-chip">🐾 {pets.length} Evcil Hayvan</div>
                            {urgentCount > 0 && (
                                <div className="stat-chip urgent">💉 {urgentCount} Acil Aşı</div>
                            )}
                        </div>
                    </div>

                    <section className="dash-section">
                        <h2 className="section-title">Evcil Hayvanlarım</h2>
                        <div className="dash-card">
                            {pets.length === 0 ? (
                                <EmptyState
                                    icon="🐾"
                                    title="Henüz evcil hayvan kaydı bulunmuyor."
                                />
                            ) : (
                                <div className="dash-grid dash-grid-3" style={{ padding: 0 }}>
                                    {pets.map(pet => (
                                        <div key={pet.id} className="pet-card">
                                            <div className="pet-icon">{pet.icon}</div>
                                            <div className="pet-info">
                                                <div className="pet-name">{pet.name}</div>
                                                <div className="pet-meta">{pet.species?.name} · {pet.animal_subtype?.name}</div>
                                                <div className="pet-meta">
                                                    {Math.floor(pet.age_in_months / 12)} yaş · {pet.weight_kg} kg · {SEX_LABEL[pet.sex]}
                                                    {pet.is_neutered && ' · Kısırlaştırılmış'}
                                                </div>
                                                <div className="pet-visit">Son kontrol: {pet.last_visit}</div>
                                            </div>
                                        </div>
                                    ))}
                                </div>
                            )}
                        </div>
                    </section>

                    <div className="dash-grid dash-grid-2">
                        <section className="dash-section">
                            <h2 className="section-title">Yaklaşan Aşılar</h2>
                            <div className="dash-card">
                                <div className="card-title">TAKVİM</div>
                                {vaccinations.length === 0 ? (
                                    <EmptyState
                                        icon="💉"
                                        title="Yaklaşan aşı kaydı bulunmuyor."
                                    />
                                ) : vaccinations.map(vac => (
                                    <div key={vac.id} className={`list-row ${vac.days_left <= 7 ? 'urgent-row' : ''}`}>
                                        <div>
                                            <div className="row-title">{vac.vaccine_name}</div>
                                            <div className="row-sub">{vac.animal_name} · Son: {vac.last_date}</div>
                                        </div>
                                        <span className={`badge ${vac.days_left <= 7 ? 'badge-red' : 'badge-green'}`}>
                                            {vac.days_left} gün
                                        </span>
                                    </div>
                                ))}
                            </div>
                        </section>

                        <section className="dash-section">
                            <h2 className="section-title">Aktif İlaçlar</h2>
                            <div className="dash-card">
                                <div className="card-title">DEVAM EDEN TEDAVİ</div>
                                {medications.length === 0 ? (
                                    <EmptyState
                                        icon="💊"
                                        title="Aktif ilaç kaydı bulunmuyor."
                                    />
                                ) : medications.map(med => (
                                    <div key={med.id} className="list-row">
                                        <div>
                                            <div className="row-title">{med.drug?.name}</div>
                                            <div className="row-sub">{med.animal_name} · {med.dosage} · {med.dosage_frequency}</div>
                                            <div className="row-sub">{med.strat_date} → {med.end_date}</div>
                                        </div>
                                        <span className="badge badge-blue">{med.days_remaining} gün</span>
                                    </div>
                                ))}
                            </div>
                        </section>
                    </div>

                    <div className="dash-grid dash-grid-2">
                        <section className="dash-section">
                            <h2 className="section-title">Yaklaşan Randevular</h2>
                            <div className="dash-card">
                                <div className="card-title">TAKVİM</div>
                                {appointments.length === 0 ? (
                                    <EmptyState
                                        icon="📅"
                                        title="Yaklaşan randevu bulunmuyor."
                                    />
                                ) : appointments.map(appt => {
                                    const dt = new Date(appt.appointment_date);
                                    return (
                                        <div key={appt.id} className="appt-row">
                                            <div className="appt-date-box">
                                                <div className="appt-day">{dt.getDate()}</div>
                                                <div className="appt-month">{dt.toLocaleString('tr-TR', { month: 'short' })}</div>
                                            </div>
                                            <div className="appt-info">
                                                <div className="row-title">{appt.clinic?.name}</div>
                                                <div className="row-sub">{appt.vet_name} · {dt.getHours()}:{String(dt.getMinutes()).padStart(2, '0')}</div>
                                            </div>
                                            <span className={`badge ${APPT_BADGE[appt.status]}`}>{APPT_STATUS[appt.status]}</span>
                                        </div>
                                    );
                                })}
                            </div>
                        </section>

                        <section className="dash-section">
                            <h2 className="section-title">Veteriner Notları</h2>
                            <div className="dash-card">
                                <div className="card-title">SON NOTLAR</div>
                                {notes.length === 0 ? (
                                    <EmptyState
                                        icon="📋"
                                        title="Henüz klinik not eklenmedi."
                                    />
                                ) : notes.map(note => (
                                    <div key={note.id} className="note-row">
                                        <div className="note-pet">{note.animal_name}</div>
                                        <div className="row-title" style={{ fontSize: '0.85rem', marginBottom: '4px' }}>{note.title}</div>
                                        <p className="note-text">{note.notes}</p>
                                        <div className="note-date">{note.created_at}</div>
                                    </div>
                                ))}
                            </div>
                        </section>
                    </div>
                </DashboardLayout>
            </div>
        </>
    );
};

export default OwnerDashboard;
