# API test plan

No live runs yet. Run Start.cmd to create Results.md.

| Scenario | Expected | Actual | Status |
|---|---|---|---|
| Register | HTTP 201 | — | Pending |
| Duplicate email | HTTP 409 | — | Pending |
| Wrong password | HTTP 401 | — | Pending |
| Login | HTTP 200 | — | Pending |
| No token | HTTP 401 | — | Pending |
| Invalid JWT | HTTP 401 | — | Pending |
| Invalid age | HTTP 400 | — | Pending |
| Create student with JWT | HTTP 201 | — | Pending |
| Search by name | HTTP 200 | — | Pending |
| Filter by major | HTTP 200 | — | Pending |
| Edit student | HTTP 204 | — | Pending |
| Read edited student | HTTP 200 | — | Pending |
| Temporary student | HTTP 201 | — | Pending |
| Delete student | HTTP 204 | — | Pending |
| Missing student | HTTP 404 | — | Pending |
| Second student | HTTP 201 | — | Pending |
| Create instructor | HTTP 201 | — | Pending |
| Edit instructor | HTTP 204 | — | Pending |
| Invalid dates | HTTP 400 | — | Pending |
| Unassigned course | HTTP 201 | — | Pending |
| Edit course | HTTP 204 | — | Pending |
| Assign instructor | HTTP 204 | — | Pending |
| Linked instructor | HTTP 409 | — | Pending |
| Enroll | HTTP 201 | — | Pending |
| Duplicate enrollment | HTTP 409 | — | Pending |
| Full course | HTTP 409 | — | Pending |
| Student courses | HTTP 200 | — | Pending |
| Course roster | HTTP 200 | — | Pending |
| Seat count | HTTP 200 | — | Pending |
| Unsafe course delete | HTTP 409 | — | Pending |
| Cancel enrollment | HTTP 204 | — | Pending |
| Empty roster | HTTP 200 | — | Pending |
| Re-use seat | HTTP 201 | — | Pending |
| Release seat | HTTP 204 | — | Pending |
