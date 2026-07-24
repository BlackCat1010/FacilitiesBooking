# Meeting Room Booking System (MVP)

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
