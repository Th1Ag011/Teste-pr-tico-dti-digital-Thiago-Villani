import { Outlet, NavLink } from 'react-router-dom';
import { Navbar, Container, Nav } from 'react-bootstrap';

const Layout = () => {
    return (
        <>
            <Navbar bg="light" expand="lg" className="shadow-sm">
                <Container>
                    <Navbar.Brand as={NavLink} to="/" className="fw-bold">
                        <i className="bi bi-box2-heart-fill me-2" style={{color: '#0d6efd'}}></i>
                        Drone Delivery
                    </Navbar.Brand>
                    <Navbar.Toggle aria-controls="basic-navbar-nav" />
                    <Navbar.Collapse id="basic-navbar-nav">
                    <Nav className="ms-auto">
                        <Nav.Link as={NavLink} to="/" end>Dashboard</Nav.Link>
                        <Nav.Link as={NavLink} to="/drones">Frota</Nav.Link>
                        <Nav.Link as={NavLink} to="/pedidos">Pedidos</Nav.Link>
                        <Nav.Link as={NavLink} to="/criar-pedido">Novo Pedido</Nav.Link>
                        <Nav.Link as={NavLink} to="/criar-drone">Novo Drone</Nav.Link> 
                    </Nav>
                    </Navbar.Collapse>
                </Container>
            </Navbar>

            <main>
                <Container className="mt-4">
                    <Outlet /> 
                </Container>
            </main>
        </>
    );
};

export default Layout;
