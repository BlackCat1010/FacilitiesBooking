# Meeting Room Booking System (MVP)

## Prerequisites
- .NET 10 SDK installed
- Docker Desktop (optional, for Docker run)
- (Optional) psql client if you plan to seed DB manually

## How to run locally
From repo root:
```bash
dotnet restore
dotnet run --project src/FacilitiesBooking.Web
```

## How to run in Docker
Ensure Docker Desktop is running, then:
```bash
docker compose up --build
```

Run migrations (if needed):
```bash
dotnet ef database update --project src/FacilitiesBooking.Web --startup-project src/FacilitiesBooking.Web
```

## How to run unit Tests
From repo root:
```bash
dotnet test
```

## Initial App Start (Docker)

* Once Docker is running and Db is ready, we need to manually seed Users and Facilities data into postgres
* You can do it manually in pg or do it in bash below:
* docker compose exec postgres psql -U facilities_user -d facilities_booking                                                    
* INSERT INTO "Facilities" ("Name", "FacilityType","CreatedAt","UpdatedAt") VALUES ('Meeting Room A',0,NOW(),NOW());
* INSERT INTO "Facilities" ("Name", "FacilityType","CreatedAt","UpdatedAt") VALUES ('Facility A',1,NOW(),NOW());       
* INSERT INTO "Users" ("Name", "Email") VALUES ('John','John@JohnJohn.com');                      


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

