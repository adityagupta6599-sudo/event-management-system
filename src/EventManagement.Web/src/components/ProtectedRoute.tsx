import { Navigate, Outlet } from 'react-router-dom';
import { useAuth } from '../context/AuthContext';
import type { Role } from '../types';
export function ProtectedRoute({ roles }: { roles?: Role[] }) { const { user, loading } = useAuth(); if (loading) return <div className="loading">Loading…</div>; if (!user) return <Navigate to="/login" replace />; if (roles && !user.roles.some((role) => roles.includes(role))) return <Navigate to="/" replace />; return <Outlet />; }
