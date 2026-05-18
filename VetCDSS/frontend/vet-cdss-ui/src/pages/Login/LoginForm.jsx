import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import '../Login/Login.css';
const LoginForm = ({ role, setRole, onSwitch }) => {
    const navigate = useNavigate();

    const handleSubmit = (e) => {
        e.preventDefault();
        navigate(role === 'owner' ? '/owner-dashboard' : '/vet-dashboard');
    };

    return (
        <div className="fade-in">
            <h1 className="login-title">VetCDSS</h1>
            <p className="login-subtitle">
                Pati dostunuzun sağlık takibi ve veteriner destek platformu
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
                    <label>Email veya Kullanıcı Adı</label>
                    <input type="text" placeholder="xxxxx@email.com" required />
                </div>
                <div className="input-group">
                    <label>Şifre</label>
                    <input type="password" placeholder="••••••••" required />
                </div>
                <button type="submit" className="submit-btn">Giriş Yap</button>
            </form>

            <div className="switch-mode">
                <p>
                    Hesabın yok mu?{' '}
                    <span onClick={onSwitch}>Kayıt ol</span>
                </p>
            </div>
        </div>
    );
};

export default LoginForm;
