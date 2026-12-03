import { createContext, useContext, useEffect, useMemo, useState, type ReactNode } from 'react';
import { api } from '../api/client';
import type { User } from '../types';
interface AuthValue { user: User | null; loading: boolean; login: (email: string, password: string) => Promise<void>; register: (email: string, password: string, displayName: string) => Promise<void>; logout: () => void }
const AuthContext = createContext<AuthValue | null>(null);
export function AuthProvider({ children }: { children: ReactNode }) {
  const [user, setUser] = useState<User | null>(() => { const raw = localStorage.getItem('user'); return raw ? JSON.parse(raw) as User : null; });
  const [loading, setLoading] = useState(() => !!localStorage.getItem('accessToken'));
  useEffect(() => { const expire = () => { setUser(null); setLoading(false); }; window.addEventListener('auth-expired', expire); if (localStorage.getItem('accessToken')) void api.get('/auth/me').then(({data}) => { const current = JSON.parse(localStorage.getItem('user') ?? '{}') as User; const next = { ...current, id:data.id, email:data.email, displayName:data.displayName }; localStorage.setItem('user',JSON.stringify(next)); setUser(next); }).catch(() => { localStorage.removeItem('accessToken'); localStorage.removeItem('user'); setUser(null); }).finally(() => setLoading(false)); return () => window.removeEventListener('auth-expired', expire); }, []);
  const persist = (next: User, token: string) => { localStorage.setItem('accessToken', token); localStorage.setItem('user', JSON.stringify(next)); setUser(next); };
  const value = useMemo<AuthValue>(() => ({ user, loading,
    login: async (email, password) => { const { data } = await api.post('/auth/login', { email, password }); persist(data.user, data.accessToken); },
    register: async (email, password, displayName) => { await api.post('/auth/register', { email, password, displayName }); const { data } = await api.post('/auth/login', { email, password }); persist(data.user, data.accessToken); },
    logout: () => { void api.post('/auth/logout').catch(() => undefined); localStorage.removeItem('accessToken'); localStorage.removeItem('user'); setUser(null); }
  }), [user, loading]);
  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}
export function useAuth() { const value = useContext(AuthContext); if (!value) throw new Error('useAuth must be used within AuthProvider'); return value; }
