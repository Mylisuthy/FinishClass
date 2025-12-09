import React, { useEffect, useState } from 'react';
import api from '../services/api';

const Dashboard = () => {
    const [profile, setProfile] = useState(null);

    useEffect(() => {
        api.get('/students/me')
            .then(res => setProfile(res.data))
            .catch(err => console.error(err));
    }, []);

    const downloadPdf = async () => {
        try {
            const response = await api.get('/students/me/pdf', { responseType: 'blob' });
            const url = window.URL.createObjectURL(new Blob([response.data]));
            const link = document.createElement('a');
            link.href = url;
            link.setAttribute('download', 'AcademicReport.pdf');
            document.body.appendChild(link);
            link.click();
            link.remove();
        } catch (err) {
            alert('Error downloading PDF');
        }
    };

    if (!profile) return <div>Loading...</div>;

    return (
        <div>
            <h2 style={{ color: 'var(--primary-color)' }}>Welcome, {profile.firstName}!</h2>

            <div className="card">
                <h3>My Profile</h3>
                <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '20px' }}>
                    <div>
                        <p><strong>Full Name:</strong> {profile.fullName}</p>
                        <p><strong>Email:</strong> {profile.email}</p>
                        <p><strong>Document:</strong> {profile.documentNumber}</p>
                    </div>
                    <div>
                        <p><strong>Program:</strong> {profile.academicProgram?.name}</p>
                        <p><strong>Status:</strong> {profile.status === 1 ? 'Active' : 'Inactive'}</p>
                        <p><strong>Semester:</strong> {profile.currentSemester}</p>
                    </div>
                </div>

                <div style={{ marginTop: '20px', borderTop: '1px solid #ccc', paddingTop: '10px' }}>
                    <h4>Observations</h4>
                    <p>{profile.observations || "No observations recorded."}</p>
                </div>

                <div style={{ marginTop: '20px' }}>
                    <button onClick={downloadPdf} className="btn btn-primary">
                        Download Academic Report (PDF)
                    </button>
                </div>
            </div>
        </div>
    );
};

export default Dashboard;
