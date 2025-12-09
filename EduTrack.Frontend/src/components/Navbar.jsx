import React from 'react';
import { Link, useNavigate } from 'react-router-dom';

const Navbar = () => {
    const navigate = useNavigate();
    const token = localStorage.getItem('token');

    const handleLogout = () => {
        localStorage.removeItem('token');
        navigate('/login');
    };

    return (
        <nav className="navbar">
            <div className="brand">
                <Link to="/" style={{ fontSize: '1.5rem', fontWeight: 'bold' }}>EduTrack Student Portal</Link>
            </div>
            <div className="links">
                <Link to="/programs">Programs</Link>
                {token ? (
                    <>
                        <Link to="/dashboard">My Dashboard</Link>
                        <button onClick={handleLogout} className="btn btn-secondary" style={{ marginLeft: '20px' }}>Logout</button>
                    </>
                ) : (
                    <>
                        <Link to="/login">Login</Link>
                        <Link to="/register">Register</Link>
                    </>
                )}
            </div>
        </nav>
    );
};

export default Navbar;
