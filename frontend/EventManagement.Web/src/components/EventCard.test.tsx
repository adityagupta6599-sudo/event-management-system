import { render, screen } from '@testing-library/react';
import { describe, expect, it, vi } from 'vitest';
import { EventCard } from './EventCard';
import type { EventItem } from '../types';
const event: EventItem = { id: 7, title: 'Ideas in Bloom', description: 'A bright afternoon of shared ideas.', category: 'Workshop', venue: 'The Garden Room', startDateTime: '2027-05-14T14:00:00Z', endDateTime: '2027-05-14T17:00:00Z', capacity: 40, confirmedBookings: 31, waitlistedBookings: 0, status: 'Published', organiserId: 'org-1' };
describe('EventCard', () => {
  it('shows event details and remaining capacity', () => { render(<EventCard event={event} canBook onBook={vi.fn()}/>); expect(screen.getByRole('heading', { name: 'Ideas in Bloom' })).toBeInTheDocument(); expect(screen.getByText('9 seats remaining')).toBeInTheDocument(); expect(screen.getByText('The Garden Room')).toBeInTheDocument(); });
  it('disables booking for guests', () => { render(<EventCard event={event} canBook={false} onBook={vi.fn()}/>); expect(screen.getByRole('button', { name: /sign in to book/i })).toBeDisabled(); });
});
