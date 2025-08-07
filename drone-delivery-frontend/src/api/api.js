import axios from 'axios';

const API_BASE_URL = 'https://localhost:7273/api';

const apiClient = axios.create({
    baseURL: API_BASE_URL,
    headers: { 'Content-Type': 'application/json' },
});

export const getDrones = () => apiClient.get('/Drones');
export const createDrone = (droneData) => apiClient.post('/Drones', droneData); 
export const getModelosDrone = () => apiClient.get('/modelos-drone'); 
export const getPedidos = () => apiClient.get('/Pedidos');
export const createPedido = (pedidoData) => apiClient.post('/Pedidos', pedidoData);
export const alocarVoos = () => apiClient.post('/Voos/alocar');
