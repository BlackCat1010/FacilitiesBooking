# Meeting Room Booking System (MVP)

## Prerequisites
- .NET 10 SDK installed
- Docker Desktop (optional, for Docker run)
- (Optional) psql client if you plan to seed DB manually

## How to run
From repo root:
```
Ctrl+Shift+B
```

See `tasks.json` for more info

## First App Init Run (Docker)

* Once App is running and Db is ready, we need to manually seed Facilities data into db (postgres).
* Run the commands in bash below:
  1. ``docker compose exec postgres psql -U facilities_user -d facilities_booking``
  2. ``INSERT INTO "Facilities" ("Name", "FacilityType","CreatedAt","UpdatedAt") VALUES ('Meeting Room A',0,NOW(),NOW());``
  3. ``INSERT INTO "Facilities" ("Name", "FacilityType","CreatedAt","UpdatedAt") VALUES ('Facility A',1,NOW(),NOW());``


## Planning

### Initial Design

#### Entities

* **Facility**

  * FacilityId
  * FacilityType
  * Name
  * UpdatedAt
  * UpdatedBy

* **Booking**

  * BookingId
  * FacilityId
  * UserId
  * StartDateTime
  * EndDateTime
  * CreatedAt
  * CreatedBy
  * UpdatedAt
  * UpdatedBy

* **User**

  * UserId
  * Name
  * Email

### Planned Endpoints

* `POST /booking`

  * Submit a booking

* `GET /booking/{id}`

  * List a user's bookings

* `PUT /booking/{id}`

  * Update an existing booking

* `GET /booking/available`

  * Get all available booking slots for each meeting room/facility

## Assumptions

* A successful booking reserves one Facility for a specified time slot.

* Time slots are restricted to hourly intervals for simplicity.

* A booking can only book one Facility.

* A User can have many Bookings.

* A Facility can have many Bookings across different time slots.

* Entity relationship:

  ```text
  User : Booking : Facility
   1   :    *    :    1
  ```

* Editing a booking is assumed to modify only the booking's time slot.

* Authentication is outside the scope of this MVP. The selected user simulates the currently authenticated user. In production, the user identity would be derived from authenticated claims rather than accepted from form input.

