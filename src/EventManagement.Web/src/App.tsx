import { BrowserRouter, Navigate, Route, Routes } from 'react-router-dom';
import { Layout } from './components/Layout';
import { ProtectedRoute } from './components/ProtectedRoute';
import { AuthProvider } from './context/AuthContext';
import { AuthPage } from './pages/AuthPage';
import { BookingsPage } from './pages/BookingsPage';
import { DashboardPage } from './pages/DashboardPage';
import { EventsPage } from './pages/EventsPage';
import { HomePage } from './pages/HomePage';
import { EventDetailsPage } from './pages/EventDetailsPage';
import { ProfilePage } from './pages/ProfilePage';
import { ForgotPasswordPage, ResetPasswordPage } from './pages/PasswordPages';
import { MyEventsPage, EventFormPage, ParticipantsPage } from './pages/OrganiserPages';
import { UsersPage } from './pages/UsersPage';
import { ToastProvider } from './context/ToastContext';
export function App() { return <ToastProvider><AuthProvider><BrowserRouter><Routes><Route element={<Layout/>}><Route index element={<HomePage/>}/><Route path="login" element={<AuthPage mode="login"/>}/><Route path="register" element={<AuthPage mode="register"/>}/><Route path="forgot-password" element={<ForgotPasswordPage/>}/><Route path="reset-password" element={<ResetPasswordPage/>}/><Route element={<ProtectedRoute roles={['Participant','EventOrganiser','SuperAdmin']}/>}><Route path="profile" element={<ProfilePage/>}/><Route path="events" element={<EventsPage/>}/><Route path="events/:id" element={<EventDetailsPage/>}/></Route><Route element={<ProtectedRoute roles={['Participant']}/>}><Route path="bookings" element={<BookingsPage/>}/></Route><Route element={<ProtectedRoute roles={['EventOrganiser','SuperAdmin']}/>}><Route path="dashboard" element={<DashboardPage/>}/><Route path="my-events" element={<MyEventsPage/>}/><Route path="events/new" element={<EventFormPage/>}/><Route path="events/:id/edit" element={<EventFormPage/>}/><Route path="events/:id/participants" element={<ParticipantsPage/>}/></Route><Route element={<ProtectedRoute roles={['SuperAdmin']}/>}><Route path="users" element={<UsersPage/>}/></Route><Route path="*" element={<Navigate to="/" replace/>}/></Route></Routes></BrowserRouter></AuthProvider></ToastProvider>; }
