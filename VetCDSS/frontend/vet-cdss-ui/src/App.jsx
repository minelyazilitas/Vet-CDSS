import React from 'react';
import { BrowserRouter as Router, Routes, Route, Navigate } from 'react-router-dom';
import Login from './pages/Login';
import OwnerDashboard from './pages/OwnerDashboard/OwnerDashboard';
import VetDashboard from './pages/VetDashboard/VetDashboard';

function App() {
    return (
        <Router>
            <Routes>
                {/* Varsayılan olarak login sayfasına yönlendir */}
                <Route path="/"               element={<Navigate to="/login" replace />} />
                <Route path="/login"          element={<Login />} />
                <Route path="/owner-dashboard" element={<OwnerDashboard />} />
                <Route path="/vet-dashboard"   element={<VetDashboard />} />
            </Routes>
        </Router>
    );
}

export default App;
