import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';
import api from '../services/api';

const Register = () => {
    const [formData, setFormData] = useState({
        firstName: '',
        lastName: '',
        email: '',
        documentNumber: '',
        documentType: 1, // Default CC
        programId: ''
    });
    const [programs, setPrograms] = useState([]);
    const navigate = useNavigate();

    useEffect(() => {
        api.get('/students/programs').then(res => setPrograms(res.data));
    }, []);

    const handleSubmit = async (e) => {
        e.preventDefault();
        try {
            await api.post('/auth/register', {
                ...formData,
                programId: parseInt(formData.programId),
                documentType: parseInt(formData.documentType)
            });
            alert('Registration successful! Check your email.');
            navigate('/login');
        } catch (err) {
            alert('Registration failed: ' + (err.response?.data || err.message));
        }
    };

    return (
        <div style={{ maxWidth: '600px', margin: '30px auto' }} className="card">
            <h2>Register</h2>
            <form onSubmit={handleSubmit}>
                <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '15px' }}>
                    <div>
                        <label>First Name</label>
                        <input type="text" style={{ width: '100%', padding: '8px' }} required
                            onChange={e => setFormData({ ...formData, firstName: e.target.value })} />
                    </div>
                    <div>
                        <label>Last Name</label>
                        <input type="text" style={{ width: '100%', padding: '8px' }} required
                            onChange={e => setFormData({ ...formData, lastName: e.target.value })} />
                    </div>
                </div>

                <div style={{ marginTop: '15px' }}>
                    <label>Email</label>
                    <input type="email" style={{ width: '100%', padding: '8px' }} required
                        onChange={e => setFormData({ ...formData, email: e.target.value })} />
                </div>

                <div style={{ display: 'grid', gridTemplateColumns: '1fr 2fr', gap: '15px', marginTop: '15px' }}>
                    <div>
                        <label>Doc Type</label>
                        <select style={{ width: '100%', padding: '8px' }}
                            onChange={e => setFormData({ ...formData, documentType: e.target.value })}>
                            <option value="1">CC</option>
                            <option value="2">TI</option>
                            <option value="3">CE</option>
                        </select>
                    </div>
                    <div>
                        <label>Document Number</label>
                        <input type="text" style={{ width: '100%', padding: '8px' }} required
                            onChange={e => setFormData({ ...formData, documentNumber: e.target.value })} />
                    </div>
                </div>

                <div style={{ marginTop: '15px' }}>
                    <label>Academic Program</label>
                    <select style={{ width: '100%', padding: '8px' }} required
                        onChange={e => setFormData({ ...formData, programId: e.target.value })}>
                        <option value="">Select a Program</option>
                        {programs.map(p => <option key={p.id} value={p.id}>{p.name}</option>)}
                    </select>
                </div>

                <button type="submit" className="btn btn-primary" style={{ marginTop: '20px', width: '100%' }}>Register</button>
            </form>
        </div>
    );
};

export default Register;
