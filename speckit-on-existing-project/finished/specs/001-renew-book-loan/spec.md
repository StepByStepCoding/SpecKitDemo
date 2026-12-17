# Feature Specification: Renew a Borrowed Book

**Feature Branch**: `001-renew-book-loan`

**Created**: 2026-12-16

**Status**: Draft

**Input**: User description: "Members should be able to renew a borrowed book."

## Clarifications

### Session 2026-12-16

- Q: How many times can a member renew the same loan? → A: Once per loan.
- Q: If today is Dec 15 and the book is due Dec 20, what is the new due date after renewing today? → A: Jan 3 (14 days from the existing due date).
- Q: Can a member renew a book that's already overdue? → A: No. The renewal is refused with "Loan is overdue."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Extend an active loan (Priority: P1)

A member who has not finished a book renews the loan and gets a later due date, without returning the book and borrowing it again.

**Why this priority**: This is the core of the feature and delivers value on its own.

**Independent Test**: Borrow a book, renew the loan before it is due, and confirm the same loan now has a later due date.

**Acceptance Scenarios**:

1. **Given** an active loan that is eligible for renewal, **When** the member renews it, **Then** the renewal succeeds and the loan's due date is 14 days after its previous due date (due Dec 20, renewed Dec 15 → due Jan 3).
2. **Given** a renewed loan, **When** the member views their active loans, **Then** the same loan appears once, with the new due date.
3. **Given** a member with 3 active loans, one of them eligible for renewal, **When** they renew it, **Then** the renewal succeeds and they still have 3 active loans.

---

### User Story 2 - Refuse a renewal that is not allowed (Priority: P2)

A member who tries to renew a loan that cannot be renewed is told why, and nothing about the loan changes.

**Why this priority**: Without these limits, renewal could alter finished loans or let a book be kept in ways the library does not permit.

**Independent Test**: Attempt to renew a loan that does not exist, and one that has been returned, and confirm each is refused with its own reason.

**Acceptance Scenarios**:

1. **Given** no loan with the requested identifier, **When** a renewal is requested, **Then** it is refused with "Loan not found."
2. **Given** a loan that has been returned, **When** a renewal is requested, **Then** it is refused with "Loan is already returned." and the loan is unchanged.
3. **Given** an active loan that is past its due date, **When** a renewal is requested, **Then** it is refused with "Loan is overdue." and the loan is unchanged.
4. **Given** an active loan that has already been renewed, **When** another renewal is requested, **Then** it is refused with "Loan has already been renewed." and the loan is unchanged.

### Edge Cases

- A renewal requested at exactly the due date and time is treated as not overdue, matching the existing overdue rule (overdue means strictly after the due date).
- There is no minimum waiting period between borrowing a book and renewing the loan.
- A refused renewal changes neither the due date nor the number of renewals used.
- A renewed loan becomes overdue only once the current time is strictly after its new due date.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Members MUST be able to renew an eligible active loan, identified by the loan's identifier.
- **FR-002**: A successful renewal MUST move the loan's due date later. The new due date MUST be 14 days after the existing due date, regardless of when the renewal is made (e.g., a loan due Dec 20 and renewed on Dec 15 becomes due Jan 3).
- **FR-003**: A successful renewal MUST keep the same loan: same identifier, book, member and borrowed date. It MUST NOT count as an additional loan against the 3-loan limit.
- **FR-004**: The system MUST refuse to renew a loan that does not exist, with the message "Loan not found."
- **FR-005**: The system MUST refuse to renew a loan that has been returned, with the message "Loan is already returned."
- **FR-006**: The system MUST refuse to renew an active loan that is overdue (current time strictly after its due date), with the message "Loan is overdue."
- **FR-007**: A loan MUST be renewable at most once. The system MUST refuse to renew a loan that has already been renewed, with the message "Loan has already been renewed."
- **FR-008**: A refused renewal MUST leave the loan completely unchanged.
- **FR-009**: A successful renewal MUST return the updated loan, including its new due date.
- **FR-010**: Overdue status for a renewed loan MUST be determined from its new due date.

### Key Entities

- **Loan**: One member's borrowing of one book. Has a borrowed date, a due date and, once finished, a returned date. Renewal changes the due date of an active loan. A loan records whether it has been renewed, since only one renewal is allowed.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: A member can extend an eligible loan in a single action, without returning the book.
- **SC-002**: 100% of successful renewals show the new due date the next time the member views their loans.
- **SC-003**: 100% of refused renewals give a specific reason and leave the loan unchanged.
- **SC-004**: Existing borrowing, returning and overdue behavior is unchanged for loans that are never renewed.

## Assumptions

- The loan period stays 14 days; renewal does not introduce a different period length.
- Renewal uses the same level of access control as returning a book does today (no member identity check). Adding authentication is out of scope.
- There are no reservations or holds in BookNest, so another member waiting for the book does not affect renewal.
- There are no fines or fees associated with renewal.
- Loan data remains in memory only; no persistence is added.
- Notifications, due-date reminders and staff overrides are out of scope.
