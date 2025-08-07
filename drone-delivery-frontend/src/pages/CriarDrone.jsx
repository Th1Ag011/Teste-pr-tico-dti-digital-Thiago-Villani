import { useState, useEffect } from 'react';
import { Form, Button, Card, Row, Col, Spinner } from 'react-bootstrap';
import { getModelosDrone, createDrone } from '../api/api';
import Alerta from '../components/Alerta';
import { useNavigate } from 'react-router-dom';

const CriarDrone = () => {
    const [modelos, setModelos] = useState([]);
    const [formData, setFormData] = useState({
        modeloId: '',
        nivelBateria: 100
    });
    const [loading, setLoading] = useState(true);
    const [enviando, setEnviando] = useState(false);
    const [alerta, setAlerta] = useState({ show: false, message: '', variant: '' });
    const navigate = useNavigate();

    useEffect(() => {
        const fetchModelos = async () => {
            try {
                const response = await getModelosDrone();
                setModelos(response.data);
                if (response.data.length > 0) {
                    setFormData(prev => ({ ...prev, modeloId: response.data[0].id }));
                }
            } catch (error) {
                setAlerta({ show: true, message: 'Não foi possível carregar os modelos de drone.', variant: 'danger' });
            } finally {
                setLoading(false);
            }
        };
        fetchModelos();
    }, []);

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({ ...prev, [name]: value }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setEnviando(true);
        setAlerta({ show: false });

        try {
            await createDrone({
                ...formData,
                nivelBateria: parseInt(formData.nivelBateria)
            });
            setAlerta({ show: true, message: 'Drone adicionado com sucesso! Redirecionando...', variant: 'success' });
            setTimeout(() => navigate('/drones'), 2000);
        } catch (error) {
            const errorMessage = error.response?.data?.errors?.NivelBateria?.[0] || error.response?.data || "Erro de conexão.";
            setAlerta({ show: true, message: `Falha ao criar drone: ${errorMessage}`, variant: 'danger' });
        } finally {
            setEnviando(false);
        }
    };

    if (loading) {
        return <div className="text-center"><Spinner animation="border" /></div>;
    }

    return (
        <Row className="justify-content-center fade-in">
            <Col lg={8} md={10}>
                <Card>
                    <Card.Header as="h4">Adicionar Novo Drone à Frota</Card.Header>
                    <Card.Body>
                        <Alerta show={alerta.show} message={alerta.message} variant={alerta.variant} onClose={() => setAlerta({ show: false })} />
                        <Form onSubmit={handleSubmit}>
                            <Form.Group className="mb-3" controlId="modeloId">
                                <Form.Label>Modelo do Drone</Form.Label>
                                <Form.Select name="modeloId" value={formData.modeloId} onChange={handleChange} required>
                                    {modelos.map(modelo => (
                                        <option key={modelo.id} value={modelo.id}>
                                            {modelo.nome} (Capacidade: {modelo.capacidadeMaxKg} Kg)
                                        </option>
                                    ))}
                                </Form.Select>
                            </Form.Group>

                            <Form.Group className="mb-3" controlId="nivelBateria">
                                <Form.Label>Nível de Bateria Inicial (%)</Form.Label>
                                <Form.Control type="number" name="nivelBateria" value={formData.nivelBateria} onChange={handleChange} required min="0" max="100" />
                            </Form.Group>

                            <div className="d-grid">
                                <Button variant="primary" type="submit" disabled={enviando}>
                                    {enviando ? <><Spinner as="span" animation="border" size="sm" /> Adicionando...</> : 'Adicionar Drone'}
                                </Button>
                            </div>
                        </Form>
                    </Card.Body>
                </Card>
            </Col>
        </Row>
    );
};

export default CriarDrone;
