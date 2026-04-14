Assumptions 
----------------------
Books API always returns a valid age;  

Owner details are deserialized but not used; domain model remains extensible.

Book type is treated as a free‑form string; "Hardcover" filter is case‑insensitive.

Age categories: Adults = age >= 18, Children = age <= 17.

Books are grouped by age category and sorted alphabetically (case‑insensitive).

Empty API responses are valid and return empty groups.


🧩 TODOs
-------------------------
Swagger/OpenAPI: Define DTOs, document /books, add examples.

Error Middleware: Global handler returning standardized ErrorResponse.

Rate Limiting: Configurable limits, return 429, apply before API calls.

Unit Tests 

Logging: Structured logs with correlation IDs.

Dependency Injection: For API client, config, and time provider.

Security Hardening: HTTPS enforcement, safe error messages, no PII leakage.
