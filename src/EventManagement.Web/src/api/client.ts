import axios from 'axios';
const apiBase = import.meta.env.VITE_API_URL ?? 'http://localhost:5000/api';
export const api = axios.create({ baseURL: apiBase.endsWith('/v1') ? apiBase : `${apiBase.replace(/\/$/, '')}/v1` });
api.interceptors.request.use((config) => { const token = localStorage.getItem('accessToken'); if (token) config.headers.Authorization = `Bearer ${token}`; return config; });
api.interceptors.response.use((r) => r, (error) => { if (error.response?.status === 401) { localStorage.removeItem('accessToken'); localStorage.removeItem('user'); window.dispatchEvent(new Event('auth-expired')); } return Promise.reject(error); });
