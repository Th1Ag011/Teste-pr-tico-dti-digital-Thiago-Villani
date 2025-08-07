import { useState } from 'react';
import { Form, Button, Card, Row, Col, Spinner } from 'react-bootstrap';
import { createPedido } from '../api/api';
import Alerta from '../components/Alerta';
import { useNavigate } from 'react-router-dom';

const CriarPedido = () => {
    const [formData, setFormData] = useState({
        pesoKg: '',
        prioridade: 1, 
        localizacaoColuna: '',
        localizacaoLinha: ''
    });
    const [enviando, setEnviando] = useState(false);
    const [alerta, setAlerta] = useState({ show: false, message: '', variant: '' });
    const navigate = useNavigate();

    const handleChange = (e) => {
        const { name, value } = e.target;
        setFormData(prev => ({ ...prev, [name]: value }));
    };

    const handleSubmit = async (e) => {
        e.preventDefault();
        setEnviando(true);
        setAlerta({ show: false });

        const pedidoRequest = {
            ...formData,
            pesoKg: parseFloat(formData.pesoKg),
            prioridade: parseInt(formData.prioridade),
            localizacaoColuna: parseInt(formData.localizacaoColuna),
            localizacaoLinha: parseInt(formData.localizacaoLinha),
        };

        try {
            await createPedido(pedidoRequest);
            setAlerta({ show: true, message: 'Pedido criado com sucesso! Redirecionando...', variant: 'success' });
            setTimeout(() => navigate('/pedidos'), 2000);
        } catch (error) {
            const errorMessage = error.response?.data || "Erro de conexão ao criar pedido.";
            setAlerta({ show: true, message: `Falha ao criar pedido: ${errorMessage}`, variant: 'danger' });
            setEnviando(false);
        }
    };

    return (
        <Row className="justify-content-center fade-in">
            <Col lg={8} md={10}>
                <Card>
                    <Card.Header as="h4">Criar Novo Pedido</Card.Header>
                    <Card.Body>
                        <Alerta show={alerta.show} message={alerta.message} variant={alerta.variant} onClose={() => setAlerta({ show: false })} />
                        <Form onSubmit={handleSubmit}>
                            <Form.Group className="mb-3" controlId="pesoKg">
                                <Form.Label>Peso (Kg)</Form.Label>
                                <Form.Control type="number" name="pesoKg" value={formData.pesoKg} onChange={handleChange} required min="0.1" step="0.1" placeholder="Ex: 1.5" />
                            </Form.Group>

                            <Form.Group className="mb-3" controlId="prioridade">
                                <Form.Label>Prioridade</Form.Label>
                                <Form.Select name="prioridade" value={formData.prioridade} onChange={handleChange} required>
                                    <option value="0">Baixa</option>
                                    <option value="1">Média</option>
                                    <option value="2">Alta</option>
                                </Form.Select>
                            </Form.Group>

                            <Row>
                                <Col md={6}>
                                    <Form.Group className="mb-3" controlId="localizacaoColuna">
                                        <Form.Label>Localização (Coluna)</Form.Label>
                                        <Form.Control type="number" name="localizacaoColuna" value={formData.localizacaoColuna} onChange={handleChange} required placeholder="Ex: 10" />
                                    </Form.Group>
                                </Col>
                                <Col md={6}>
                                    <Form.Group className="mb-3" controlId="localizacaoLinha">
                                        <Form.Label>Localização (Linha)</Form.Label>
                                        <Form.Control type="number" name="localizacaoLinha" value={formData.localizacaoLinha} onChange={handleChange} required placeholder="Ex: 25" />
                                    </Form.Group>
                                </Col>
                            </Row>

                            <div className="d-grid">
                                <Button variant="primary" type="submit" disabled={enviando}>
                                    {enviando ? <><Spinner as="span" animation="border" size="sm" /> Enviando...</> : 'Criar Pedido'}
                                </Button>
                            </div>
                        </Form>
                    </Card.Body>
                </Card>
            </Col>
        </Row>
    );
};

export default CriarPedido;
