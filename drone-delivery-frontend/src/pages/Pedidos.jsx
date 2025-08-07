import { useState, useEffect } from 'react';
import { Card, Spinner } from 'react-bootstrap';
import { getPedidos } from '../api/api';
import PedidoTabela from '../components/PedidoTabela';
import Alerta from '../components/Alerta';

const Pedidos = () => {
    const [pedidos, setPedidos] = useState([]);
    const [loading, setLoading] = useState(true);
    const [alerta, setAlerta] = useState({ show: false, message: '', variant: '' });

    useEffect(() => {
        const fetchPedidos = async () => {
            try {
                const response = await getPedidos();
                setPedidos(response.data);
            } catch (error) {
                setAlerta({ show: true, message: 'Não foi possível carregar os pedidos.', variant: 'danger' });
            } finally {
                setLoading(false);
            }
        };
        fetchPedidos();
    }, []);

    return (
        <div className="fade-in">
            <h1 className="mb-4">Pedidos Pendentes</h1>
            <Alerta show={alerta.show} message={alerta.message} variant={alerta.variant} onClose={() => setAlerta({ show: false })} />
            
            <Card>
                <Card.Body>
                    {loading ? (
                        <div className="text-center p-5">
                            <Spinner animation="border" variant="primary" />
                            <p className="mt-2">Carregando pedidos...</p>
                        </div>
                    ) : (
                        pedidos.length > 0 ? (
                            <PedidoTabela pedidos={pedidos} />
                        ) : (
                            <p className="text-center text-muted m-0">Nenhum pedido pendente no momento.</p>
                        )
                    )}
                </Card.Body>
            </Card>
        </div>
    );
};

export default Pedidos;
