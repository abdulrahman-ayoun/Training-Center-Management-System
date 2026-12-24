# Frontend verification

Angular production build passed. Local DOM checks ran on the compiled app with mock HTTP responses using jsdom. These checks verified rendered text, not the live database or all user interactions.

| Scenario | Observed | Status |
|---|---|---|
| Student list and details | Sample name and empty courses state | Passed (mock) |
| Submit empty student form | Email validation appeared | Passed (mock) |
| Course list, details and edit | Title, empty roster and save control | Passed (mock) |
| Instructor list | Sample instructor name | Passed (mock) |
| Enrollment form | Student selector | Passed (mock) |
| Login and registration | Password field and account form | Passed (mock) |
| Unknown URL | Page not found | Passed (mock) |
| Browser with live API and database | Not run | Pending |
