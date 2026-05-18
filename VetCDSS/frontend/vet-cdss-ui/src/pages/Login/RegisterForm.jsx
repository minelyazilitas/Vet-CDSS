import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import '../Login/Login.css';
const RegisterForm = ({ role, setRole, onSwitch }) => {
    const navigate = useNavigate();

    const handleSubmit = (e) => {
        e.preventDefault();
        navigate(role === 'owner' ? '/owner-dashboard' : '/vet-dashboard');
    };

    return (
        <div className="fade-in">
            <h1 className="login-title">Kayıt Ol</h1>
            <p className="login-subtitle">
                Yeni bir hesap oluşturarak aramıza katılın
            </p>

            <div className="role-selector">
                <button
                    type="button"
                    className={`role-btn ${role === 'owner' ? 'active' : ''}`}
                    onClick={() => setRole('owner')}
                >
                    🐾 Pati Dost
                </button>
                <button
                    type="button"
                    className={`role-btn ${role === 'vet' ? 'active' : ''}`}
                    onClick={() => setRole('vet')}
                >
                    🩺 Veteriner
                </button>
            </div>

            <form onSubmit={handleSubmit} className="auth-form">
                <div className="input-group">
                    <label>Ad Soyad</label>
                    <input type="text" placeholder="Ad Soyad" required />
                </div>
                <div className="input-group">
                    <label>Email</label>
                    <input type="email" placeholder="xxxx@email.com" required />
                </div>
                <div className="input-group">
                    <label>Telefon</label>
                    <input type="tel" placeholder="0555 xxx xx xx" required />
                </div>

                {role === 'vet' && (
                    <>
                        <div className="input-group">
                            <label>Klinik Adı</label>
                            <input type="text" placeholder="Klinik Adı" required />
                        </div>
                        <div className="input-group">
                            <label>Veteriner Lisans No</label>
                            <input type="text" placeholder=" " required />
                        </div>
                    </>
                )}

                <div className="input-group">
                    <label>Şifre</label>
                    <input type="password" placeholder="••••••••" required />
                </div>
                <div className="input-group">
                    <label>Şifre Tekrar</label>
                    <input type="password" placeholder="••••••••" required />
                </div>

                <button type="submit" className="submit-btn">Kayıt Ol</button>
            </form>

            <div className="switch-mode">
                <p>
                    Zaten hesabın var mı?{' '}
                    <span onClick={onSwitch}>Giriş yap</span>
                </p>
            </div>
        </div>
    );
};

export default RegisterForm;
