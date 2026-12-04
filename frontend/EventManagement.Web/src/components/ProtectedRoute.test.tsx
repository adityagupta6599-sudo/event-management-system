import { render, screen } from '@testing-library/react';
import { describe, expect, it } from 'vitest';
import { MemoryRouter, Route, Routes } from 'react-router-dom';
import { AuthProvider } from '../context/AuthContext';
import { ProtectedRoute } from './ProtectedRoute';
describe('ProtectedRoute', () => {
  it('sends anonymous users to sign in', () => { localStorage.clear(); render(<AuthProvider><MemoryRouter initialEntries={['/bookings']}><Routes><Route path="/login" element={<p>Sign in page</p>}/><Route element={<ProtectedRoute roles={['Participant']}/>}><Route path="/bookings" element={<p>Private bookings</p>}/></Route></Routes></MemoryRouter></AuthProvider>); expect(screen.getByText('Sign in page')).toBeInTheDocument(); });
});
