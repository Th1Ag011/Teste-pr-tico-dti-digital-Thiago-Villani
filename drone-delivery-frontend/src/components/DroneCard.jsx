import { Card, ProgressBar } from 'react-bootstrap';

const DroneCard = ({ drone }) => {
    const bateriaVariant = drone.nivelBateria > 50 ? 'success' : drone.nivelBateria > 20 ? 'warning' : 'danger';
    const cargaPercentual = (drone.cargaAtualKg / drone.capacidadeMaxKg) * 100;

    return (
        <Card className="h-100 fade-in">
            <Card.Body>
                <div className="d-flex justify-content-between align-items-start">
                    <Card.Title className="mb-1">{drone.modeloNome}</Card.Title>
                    <span className={`badge rounded-pill status-badge status-${drone.status}`}>{drone.status}</span>
                </div>
                <Card.Subtitle className="mb-3 text-muted small">ID: {drone.id.substring(0, 8)}</Card.Subtitle>
                
                <div className="mt-3">
                    <div className="d-flex justify-content-between">
                        <span><i className="bi bi-battery-half me-1"></i> Bateria</span>
                        <strong>{drone.nivelBateria}%</strong>
                    </div>
                    <ProgressBar now={drone.nivelBateria} variant={bateriaVariant} style={{height: '8px'}} />
                </div>

                <div className="mt-2">
                    <div className="d-flex justify-content-between">
                        <span><i className="bi bi-hdd-stack me-1"></i> Carga</span>
                        <strong>{drone.cargaAtualKg.toFixed(1)} / {drone.capacidadeMaxKg.toFixed(1)} Kg</strong>
                    </div>
                    <ProgressBar now={cargaPercentual} variant="info" style={{height: '8px'}} />
                </div>
            </Card.Body>
        </Card>
    );
};

export default DroneCard;
