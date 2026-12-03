export type Role = 'SuperAdmin' | 'EventOrganiser' | 'Participant';
export type EventStatus = 'Draft' | 'Published' | 'Completed' | 'Cancelled';
export type EventCategory = 'Conference' | 'Training' | 'Workshop' | 'Webinar' | 'Hackathon' | 'Cultural';
export type BookingStatus = 'Confirmed' | 'Waitlisted' | 'Cancelled';
export interface User { id: string; email: string; displayName: string; roles: Role[] }
export interface EventItem { id: number; title: string; description: string; category: EventCategory; venue: string; startDateTime: string; endDateTime: string; capacity: number; confirmedBookings: number; waitlistedBookings: number; status: EventStatus; organiserId: string }
export interface Booking { id: number; eventId: number; eventTitle: string; status: BookingStatus; createdAt: string; cancelledAt?: string }
export interface PagedResult<T> { items: T[]; page: number; pageSize: number; totalCount: number }
