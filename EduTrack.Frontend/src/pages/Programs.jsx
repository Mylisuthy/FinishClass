import React, { useEffect, useState } from 'react';
import api from '../services/api';

const Programs = () => {
    const [programs, setPrograms] = useState([]);

    useEffect(() => {
        api.get('/students/programs')
            .then(res => setPrograms(res.data))
            .catch(err => console.error(err));
    }, []);

    return (
        <div>
            <h2 style={{ color: 'var(--primary-color)', marginTop: '20px' }}>Academic Programs</h2>
            <p>Explore our academic offerings designed for excellence.</p>

            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(auto-fill, minmax(300px, 1fr))', gap: '20px' }}>
                {programs.map(prog => (
                    <div key={prog.id} className="card">
                        <h3>{prog.name}</h3>
                        <p>{prog.description}</p>
                        <p><strong>Modality:</strong> {prog.modality}</p>
                        <p><strong>Duration:</strong> {prog.durationSemesters} Semesters</p>
                    </div>
                ))}
            </div>
        </div>
    );
};

export default Programs;
