# API endpoints

Protected routes require `Authorization: Bearer <token>`. All routes except account recovery/creation/login and `/health` require an explicit authorization policy. API routes are versioned under `/api/v1`.

| Method | Route | Access | Purpose |
|---|---|---|---|
| POST | `/auth/register` | Anonymous | Create Participant account |
| POST | `/auth/login` | Anonymous | Issue JWT |
| POST | `/auth/forgot-password` | Anonymous | Request reset token by email |
| POST | `/auth/reset-password?emailAddress=` | Anonymous | Reset using token |
| POST | `/auth/logout` | Authenticated | Client token logout acknowledgement |
| GET/PUT | `/auth/me` | Authenticated | Read/update profile |
| GET | `/events` | Authenticated | Search, category/date filter, paginate; role-scoped |
| GET | `/events/{id}` | Participant | Published event details |
| GET | `/events/my-events` | EventOrganiser | List own events |
| POST | `/events` | Organiser/Admin | Create draft |
| PUT/DELETE | `/events/{id}` | Organiser/Admin | Update or soft-delete own event |
| POST | `/events/{id}/publish` | Organiser/Admin | Publish draft |
| POST | `/events/{id}/cancel` | Organiser/Admin | Cancel event |
| POST | `/events/{id}/complete` | Organiser/Admin | Complete event |
| GET | `/events/{id}/bookings` | Organiser/Admin | Participant booking list |
| POST | `/bookings/{eventId}` | Participant | Confirm or waitlist |
| DELETE | `/bookings/{id}` | Participant | Cancel own booking and promote next |
| GET | `/bookings/mine` | Participant | Booking history |
| GET | `/bookings/events/{eventId}/waitlist-position` | Participant | Current waitlist position |
| GET | `/users`, `/users/{id}` | SuperAdmin | List/get users |
| PUT | `/users/{id}/role`, `/users/{id}/active` | SuperAdmin | Change role or activation |
| GET | `/reports/dashboard` | Organiser/Admin | Scoped summary, event bookings, categories, utilisation |
| GET | `/reports/events/{id}/participants.csv` | Organiser/Admin | Scoped CSV export |
| GET | `/health` | Anonymous | API/database readiness |

Swagger UI is available at `/swagger` in Development. Enum values use their names (for example `Workshop`, `Published`, `Confirmed`).
