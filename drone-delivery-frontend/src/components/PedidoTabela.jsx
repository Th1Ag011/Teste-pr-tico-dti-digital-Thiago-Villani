import { Table } from 'react-bootstrap';

const PedidoTabela = ({ pedidos }) => {
    return (
        <div className="table-responsive">
            <Table hover className="align-middle">
                <thead>
                    <tr>
                        <th>Nº Pedido</th>
                        <th>Peso (Kg)</th>
                        <th>Prioridade</th>
                        <th>Status</th>
                        <th>Localização (X, Y)</th>
                    </tr>
                </thead>
                <tbody>
                    {pedidos.map(pedido => (
                        <tr key={pedido.id} className="fade-in">
                            <td><strong>#{pedido.numeroPedido}</strong></td>
                            <td>{pedido.pesoKg.toFixed(1)}</td>
                            <td><span className={`prioridade-${pedido.prioridade}`}>{pedido.prioridade}</span></td>
                            <td>{pedido.status}</td>
                            <td>({pedido.localizacaoX}, {pedido.localizacaoY})</td>
                        </tr>
                    ))}
                </tbody>
            </Table>
        </div>
    );
};

export default PedidoTabela;
