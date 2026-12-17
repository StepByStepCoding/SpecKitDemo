# Contract: Renew a loan

`POST /loans/{id}/renew` (`id` is an integer loan id; no request body)

## 200 OK

The updated loan:

```json
{
  "id": 1,
  "bookId": 1,
  "memberId": "m1",
  "borrowedAt": "2026-12-06T09:00:00+00:00",
  "dueAt": "2027-01-03T09:00:00+00:00",
  "returnedAt": null,
  "isRenewed": true,
  "isActive": true
}
```

## 400 Bad Request

```json
{ "error": "Loan is overdue." }
```

| Condition | `error` |
|---|---|
| No loan with that id | `Loan not found.` |
| Loan was returned | `Loan is already returned.` |
| Current time is strictly after `dueAt` | `Loan is overdue.` |
| Loan was already renewed | `Loan has already been renewed.` |

## Effect on existing endpoints

Responses that serialize a `Loan` (`POST /loans`, `POST /loans/{id}/return`, `GET /members/{memberId}/loans`) gain the additive field `isRenewed`. No other change.
