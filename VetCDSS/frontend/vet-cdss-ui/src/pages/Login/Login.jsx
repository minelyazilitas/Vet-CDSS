import React, { useState } from 'react';
import './Login.css';
import LoginForm from './LoginForm';
import RegisterForm from './RegisterForm';

const PAWS = [
    { top: '5%', left: '8%', size: 42, rotate: -20 },
    { top: '12%', left: '73%', size: 30, rotate: 35 },
    { top: '18%', left: '45%', size: 55, rotate: 10 },
    { top: '25%', left: '22%', size: 36, rotate: -45 },
    { top: '30%', left: '88%', size: 48, rotate: 60 },
    { top: '38%', left: '60%', size: 28, rotate: -15 },
    { top: '42%', left: '5%', size: 52, rotate: 80 },
    { top: '50%', left: '35%', size: 34, rotate: -30 },
    { top: '55%', left: '78%', size: 44, rotate: 20 },
    { top: '60%', left: '15%', size: 38, rotate: 55 },
    { top: '65%', left: '55%', size: 60, rotate: -10 },
    { top: '70%', left: '90%', size: 32, rotate: 40 },
    { top: '75%', left: '30%', size: 46, rotate: -60 },
    { top: '82%', left: '68%', size: 36, rotate: 25 },
    { top: '88%', left: '10%', size: 50, rotate: -35 },
    { top: '92%', left: '82%', size: 28, rotate: 70 },
    { top: '8%', left: '52%', size: 38, rotate: -50 },
    { top: '47%', left: '92%', size: 42, rotate: 15 },
    { top: '33%', left: '40%', size: 30, rotate: -25 },
    { top: '78%', left: '48%', size: 44, rotate: 45 },
    { top: '3%', left: '35%', size: 34, rotate: 12 },
    { top: '7%', left: '88%', size: 50, rotate: -40 },
    { top: '14%', left: '18%', size: 28, rotate: 65 },
    { top: '20%', left: '62%', size: 40, rotate: -18 },
    { top: '22%', left: '95%', size: 32, rotate: 30 },
    { top: '28%', left: '5%', size: 46, rotate: -70 },
    { top: '35%', left: '50%', size: 38, rotate: 50 },
    { top: '40%', left: '76%', size: 26, rotate: -5 },
    { top: '44%', left: '28%', size: 54, rotate: 90 },
    { top: '52%', left: '14%', size: 30, rotate: -55 },
    { top: '58%', left: '65%', size: 42, rotate: 22 },
    { top: '63%', left: '38%', size: 36, rotate: -80 },
    { top: '68%', left: '85%', size: 48, rotate: 15 },
    { top: '72%', left: '3%', size: 32, rotate: 42 },
    { top: '80%', left: '55%', size: 56, rotate: -28 },
    { top: '85%', left: '25%', size: 28, rotate: 68 },
    { top: '90%', left: '42%', size: 44, rotate: -12 },
    { top: '95%', left: '70%', size: 38, rotate: 55 },
    { top: '97%', left: '15%', size: 30, rotate: -45 },
    { top: '16%', left: '82%', size: 46, rotate: 35 },
    { top: '56%', left: '95%', size: 34, rotate: -62 },
];


const Login = () => {
    const [mode, setMode] = useState('login');
    const [role, setRole] = useState('owner');

    return (
        <>
            <div className="login-bg">
                {PAWS.map((p, i) => (
                    <img
                        key={i}
                        src="/paw-tile.png"
                        alt=""
                        className="paw-icon"
                        style={{
                            top: p.top,
                            left: p.left,
                            width: `${p.size}px`,
                            height: `${p.size}px`,
                            transform: `rotate(${p.rotate}deg)`,
                        }}
                    />
                ))}
            </div>

            <div className="login-page">
                <div className="login-card">
                    {mode === 'login' ? (
                        <LoginForm
                            role={role}
                            setRole={setRole}
                            onSwitch={() => setMode('register')}
                        />
                    ) : (
                        <RegisterForm
                            role={role}
                            setRole={setRole}
                            onSwitch={() => setMode('login')}
                        />
                    )}
                </div>
            </div>
        </>
    );
};

export default Login;
