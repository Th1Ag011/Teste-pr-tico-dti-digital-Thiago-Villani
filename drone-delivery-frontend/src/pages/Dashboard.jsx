import { useState, useEffect, useCallback } from 'react';
import { Row, Col, Card, Button, Spinner } from 'react-bootstrap';
import { getDrones, getPedidos, alocarVoos } from '../api/api';
import Alerta from '../components/Alerta';
import { Link } from 'react-router-dom';

const Dashboard = () => {
    const [stats, setStats] = useState({ dronesDisponiveis: 0, dronesEmVoo: 0, pedidosPendentes: 0 });
    const [alocando, setAlocando] = useState(false);
    const [alerta, setAlerta] = useState({ show: false, message: '', variant: '' });

    const fetchStats = useCallback(async () => {
        try {
            const [dronesRes, pedidosRes] = await Promise.all([getDrones(), getPedidos()]);
            const drones = dronesRes.data;
            const pedidos = pedidosRes.data;

            setStats({
                dronesDisponiveis: drones.filter(d => d.status === 'Parado').length,
                dronesEmVoo: drones.filter(d => d.status === 'EmVoo').length,
                pedidosPendentes: pedidos.length
            });
        } catch (error) {
            setAlerta({ show: true, message: 'Não foi possível carregar os dados do dashboard.', variant: 'danger' });
        }
    }, []);

    useEffect(() => {
        fetchStats();
    }, [fetchStats]);

    const handleAlocar = async () => {
        setAlocando(true);
        setAlerta({ show: false });
        try {
            const response = await alocarVoos();
            setAlerta({ show: true, message: `${response.data.length} voo(s) alocado(s) com sucesso!`, variant: 'success' });
        } catch (error) {
            const errorMessage = error.response?.data || "Erro de conexão ao tentar alocar voos.";
            setAlerta({ show: true, message: `Falha na alocação: ${errorMessage}`, variant: 'danger' });
        } finally {
            setAlocando(false);
            fetchStats(); 
        }
    };

    return (
        <div className="fade-in">
            <Alerta show={alerta.show} message={alerta.message} variant={alerta.variant} onClose={() => setAlerta({ show: false })} />
            
            <Row className="g-4">
                {/* Cards de Status */}
                <Col md={4}><Card className="text-center"><Card.Body><Card.Title>{stats.dronesDisponiveis}</Card.Title><Card.Text>Drones Disponíveis</Card.Text></Card.Body></Card></Col>
                <Col md={4}><Card className="text-center"><Card.Body><Card.Title>{stats.dronesEmVoo}</Card.Title><Card.Text>Drones em Voo</Card.Text></Card.Body></Card></Col>
                <Col md={4}><Card className="text-center"><Card.Body><Card.Title>{stats.pedidosPendentes}</Card.Title><Card.Text>Pedidos Pendentes</Card.Text></Card.Body></Card></Col>
            </Row>

            <Row className="mt-5">
                <Col>
                    <Card>
                        <Card.Header as="h5">Ações Rápidas</Card.Header>
                        <Card.Body className="text-center">
                            <Card.Title>Otimizar Entregas</Card.Title>
                            <Card.Text>
                                Clique no botão abaixo para iniciar o processo de alocação automática dos pedidos pendentes nos drones disponíveis.
                            </Card.Text>
                            <Button variant="success" size="lg" onClick={handleAlocar} disabled={alocando || stats.pedidosPendentes === 0}>
                                {alocando ? <><Spinner as="span" animation="border" size="sm" role="status" aria-hidden="true" /> Alocando...</> : 'Alocar Pedidos em Voos'}
                            </Button>
                        </Card.Body>
                    </Card>
                </Col>
            </Row>
             <Row className="mt-4 g-4">
                <Col md={6}>
                    <Card className="h-100">
                        <Card.Body className="d-flex flex-column justify-content-center text-center">
                           <i className="bi bi-robot" style={{fontSize: '3rem', color: '#0d6efd'}}></i>
                           <Card.Title className="mt-3">Gerenciar Frota</Card.Title>
                           <Card.Text>Visualize o status e detalhes de cada drone.</Card.Text>
                           <Button as={Link} to="/drones" variant="outline-primary">Ver Drones</Button>
                        </Card.Body>
                    </Card>
                </Col>
                 <Col md={6}>
                    <Card className="h-100">
                        <Card.Body className="d-flex flex-column justify-content-center text-center">
                           <i className="bi bi-list-check" style={{fontSize: '3rem', color: '#198754'}}></i>
                           <Card.Title className="mt-3">Gerenciar Pedidos</Card.Title>
                           <Card.Text>Acompanhe os pedidos pendentes e crie novas entregas.</Card.Text>
                           <Button as={Link} to="/pedidos" variant="outline-success">Ver Pedidos</Button>
                        </Card.Body>
                    </Card>
                </Col>
            </Row>
        </div>
    );
}

export default Dashboard;
