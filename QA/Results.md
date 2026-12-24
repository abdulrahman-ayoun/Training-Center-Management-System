# Training Center | API results
2026-12-24T14:34:41.243Z

Automated local HTTP run. Postman screenshots are separate.

| Scenario | Expected | Actual | Status |
|---|---|---|---|
| Register | HTTP 201 | HTTP 201 | Passed |
| Duplicate email | HTTP 409 | HTTP 409 | Passed |
| Wrong password | HTTP 401 | HTTP 401 | Passed |
| Login | HTTP 200 | HTTP 200 | Passed |
| No token | HTTP 401 | HTTP 401 | Passed |
| Invalid JWT | HTTP 401 | HTTP 401 | Passed |
| Invalid age | HTTP 400 | HTTP 400 | Passed |
| Create student with JWT | HTTP 201 | HTTP 201 | Passed |
| Search by name | HTTP 200 | HTTP 200 | Passed |
| Filter by major | HTTP 200 | HTTP 200 | Passed |
| Edit student | HTTP 204 | HTTP 204 | Passed |
| Read edited student | HTTP 200 | HTTP 200 | Passed |
| Temporary student | HTTP 201 | HTTP 201 | Passed |
| Delete student | HTTP 204 | HTTP 204 | Passed |
| Missing student | HTTP 404 | HTTP 404 | Passed |
| Second student | HTTP 201 | HTTP 201 | Passed |
| Create instructor | HTTP 201 | HTTP 201 | Passed |
| Edit instructor | HTTP 204 | HTTP 204 | Passed |
| Invalid dates | HTTP 400 | HTTP 400 | Passed |
| Unassigned course | HTTP 201 | HTTP 201 | Passed |
| Edit course | HTTP 204 | HTTP 204 | Passed |
| Assign instructor | HTTP 204 | HTTP 204 | Passed |
| Linked instructor | HTTP 409 | HTTP 409 | Passed |
| Enroll | HTTP 201 | HTTP 201 | Passed |
| Duplicate enrollment | HTTP 409 | HTTP 409 | Passed |
| Full course | HTTP 409 | HTTP 409 | Passed |
| Student courses | HTTP 200 | HTTP 200 | Passed |
| Course roster | HTTP 200 | HTTP 200 | Passed |
| Seat count | HTTP 200 | HTTP 200 | Passed |
| Unsafe course delete | HTTP 409 | HTTP 409 | Passed |
| Cancel enrollment | HTTP 204 | HTTP 204 | Passed |
| Empty roster | HTTP 200 | HTTP 200 | Passed |
| Re-use seat | HTTP 201 | HTTP 201 | Passed |
| Release seat | HTTP 204 | HTTP 204 | Passed |
