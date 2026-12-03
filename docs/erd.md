# Entity relationship diagram

```mermaid
erDiagram
  ASP_NET_USERS ||--o{ EVENTS : organises
  ASP_NET_USERS ||--o{ BOOKINGS : reserves
  EVENTS ||--o{ BOOKINGS : has
  EVENTS {
    int Id PK
    string Title
    string Description
    string Category
    string Venue
    datetime StartDateTime
    datetime EndDateTime
    int Capacity
    string Status
    string OrganiserId FK
    binary RowVersion
  }
  BOOKINGS {
    int Id PK
    int EventId FK
    string UserId FK
    string Status
    int WaitlistPosition
    datetime CreatedAt
    datetime CancelledAt
  }
  ASP_NET_USERS {
    string Id PK
    string Email
    string DisplayName
    bool IsActive
  }
```
