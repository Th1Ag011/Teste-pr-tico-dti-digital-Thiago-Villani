import { Alert } from 'react-bootstrap';

const Alerta = ({ show, message, variant, onClose }) => {
    if (!show) {
        return null;
    }

    return (
        <Alert variant={variant} onClose={onClose} dismissible className="fade-in">
            {message}
        </Alert>
    );
};

export default Alerta;
