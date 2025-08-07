import { BrowserRouter, Routes, Route } from 'react-router-dom';
import Layout from './components/Layout';
import Dashboard from './pages/Dashboard';
import Drones from './pages/Drones';
import Pedidos from './pages/Pedidos';
import CriarPedido from './pages/CriarPedido';
import CriarDrone from './pages/CriarDrone';


function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Layout />}>
          <Route index element={<Dashboard />} />
          <Route path="drones" element={<Drones />} />
          <Route path="pedidos" element={<Pedidos />} />
          <Route path="criar-pedido" element={<CriarPedido />} />
          <Route path="criar-drone" element={<CriarDrone />} /> 
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

export default App;
