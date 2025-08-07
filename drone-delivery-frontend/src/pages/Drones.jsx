import { useState, useEffect } from 'react';
import { Row, Col, Spinner } from 'react-bootstrap';
import { getDrones } from '../api/api';
import DroneCard from '../components/DroneCard';
import Alerta from '../components/Alerta';

const Drones = () => {
    const [drones, setDrones] = useState([]);
    const [loading, setLoading] = useState(true);
    const [alerta, setAlerta] = useState({ show: false, message: '', variant: '' });

    useEffect(() => {
        const fetchDrones = async () => {
            try {
                const response = await getDrones();
                setDrones(response.data);
            } catch (error) {
                setAlerta({ show: true, message: 'Não foi possível carregar a frota de drones.', variant: 'danger' });
            } finally {
                setLoading(false);
            }
        };
        fetchDrones();
    }, []);

    return (
        <div className="fade-in">
            <h1 className="mb-4">Frota de Drones</h1>
            <Alerta show={alerta.show} message={alerta.message} variant={alerta.variant} onClose={() => setAlerta({ show: false })} />
            
            {loading ? (
                <div className="text-center">
                    <Spinner animation="border" variant="primary" />
                    <p className="mt-2">Carregando drones...</p>
                </div>
            ) : (
                <Row className="g-4">
                    {drones.length > 0 ? (
                        drones.map(drone => (
                            <Col key={drone.id} md={6} lg={4}>
                                <DroneCard drone={drone} />
                            </Col>
                        ))
                    ) : (
                        <Col><p className="text-muted">Nenhum drone encontrado.</p></Col>
                    )}
                </Row>
            )}
        </div>
    );
};

export default Drones;
