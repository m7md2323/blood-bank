# Progress as of 29 December 2026 (Commit `d87880a`)

## Summary
The backend has progressed through **11 Web API controllers**, a **`GET /health`** endpoint for AWS ALB health checks, PostGIS-backed geospatial queries, and automated Docker Hub CI/CD pipelines running on pushes to `main`. On the frontend, **13 Flutter screens** are built across Donor, Wallet, Map, Notification, and Staff/Admin workflows, and the API configuration has been updated for CloudFront (`8da247d`).

> **Current phase:** Iteration 2 → Integration, QA & Cloud Deployment

---

## SDLC — Iteration 2

| Phase | Status |
|---|---|
| Requirements | ✅ Done |
| Design | ✅ Done |
| Implementation | 🔄 Near Complete |
| Testing | 🔄 In Progress |
| Deployment | 🔄 CI/CD Live / AWS Deployment Pending |

---

## Summary of Work Built Up to Commit `d87880a`

### Backend Architecture (.NET 10 Clean Architecture)
* **Domain Layer (`src/Domain`):** 11 entities (`User`, `BloodBank`, `Hospital`, `BloodUnit`, `BloodTestResult`, `BloodRequest`, `Donation`, `DonationAppointment`, `DonationCampaign`, `Notification`, `WalletTransaction`), 14 enums, PostGIS `Location` value object (SRID 4326), and specification classes across 7+ folders.
* **Infrastructure Layer (`src/Infrastructure`):** PostgreSQL 17 + PostGIS 3.5 via EF Core 10 and NetTopologySuite under the `smart_blood_bank` schema, **4 committed migrations** (`InitialCreate`, `AddDonorDeferral`, `SyncDonorDeferralModel`, `AddDonationStatus`), generic `Repository<T>`, `UnitOfWork`, `SpecificationEvaluator`, idempotent `DatabaseSeeder`, JWT token generation, and password hashing.
* **Application & Web API Layers (`src/Application`, `src/Web`):** 9 feature modules, standardized `Result<T>` / `ErrorType` handling across newer services, `JsonStringEnumConverter`, localhost CORS policy, native .NET 10 OpenAPI + Scalar API reference (`/scalar/v1`), and `GET /health` (`658327b`).

### Implemented API Modules (11 Controllers + Health Check)
1. **Authentication** (`/api/auth`) — Register, login, JWT Bearer authentication with role claims.
2. **Blood Inventory & Lab Screening** (`/api/BloodInventory`) — Add quarantined units, record screening test results, auto-release approved units to `Available` with `+1` donor credit, and inventory summary.
3. **Donations & Appointments** (`/api/donations`) — Visit history and appointment booking.
4. **Donor Profile & Wallet Overview** (`/api/donors`) — `GET/PUT /api/donors/profile` and `GET /api/donors/wallet` (commits `9a18adb`, `2a563ab`).
5. **Blood Wallet** (`/api/wallet`) — Credit balance, P2P credit transfer, and emergency credit redemption (`POST /api/wallet/redeem`, commit `2a563ab`).
6. **Donation Campaigns** (`/api/DonationCampaign`) — Create, list active, complete, and cancel blood bank campaigns (commit `97ec497`).
7. **Donation Centers Live Map API** (`/api/centers`) — List all centers, PostGIS nearby radius query, and center details (Issue #60, commit `7266ea1`).
8. **Admin Donor Verification & Search** (`/api/bloodbank/donors`) — Pending onboarding queue, verify/defer workflow, paginated search, and donor details restricted to `BloodBankAdmin` and `CentralAdmin` (commit `ea04c4e`).
9. **Emergency Shortage Alerts & Notifications** (`/api/alerts/shortage`, `/api/notifications`) — PostGIS proximity broadcast and donor notification inbox (commit `6cebea0`).
10. **Hospital Blood Requests** (`/api/BloodRequests`) — Initial submission and active request listing (commit `945d3e1`).
11. **Health Check** (`GET /health`) — Anonymous liveness probe for AWS ALB (commit `658327b`).

### Frontend (Flutter Web & Mobile)
* **13 screens implemented** under `ZaidFlutterCode/gradProjectFlutter/lib/screens/`: `LoginScreen`, `SignupScreen`, `StaffLoginScreen`, `HomePage`, `BloodWalletScreen`, `AllTransactionsScreen`, `transferScreen`, `MapScreen`, `NotificationScreen`, `RequestAlertScreen`, `AdminScreen`, `doctorRequestScreen`, and `busDriverScreen`.
* Configured with GoRouter, responsive Web/Mobile layouts, `flutter_map` + `geolocator`, `fl_chart`, `firebase_messaging`, client-side PDF export, and CloudFront API configuration (`8da247d`).

### DevOps & Testing
* **Docker Compose (`docker-compose.yml`):** Orchestrates backend, Flutter Web (Nginx), and PostgreSQL 17 + PostGIS 3.5 with healthchecks and `.env`-driven configuration.
* **GitHub Actions (`.github/workflows/ci-cd.yml`):** Runs on pushes to `main` (`83ce951`), executing .NET 10 Release unit tests, building Docker images for backend and Flutter Web, and pushing them to Docker Hub (`39ea56e`).
* **Unit Tests (`src/Tests/UnitTests`):** xUnit test suite covering `UserTests` and `AdminDonorServiceTests`.

---

## Completed

- [x] Initial project idea, proposal, tech stack selection, and GP1 final report
- [x] Centralized MkDocs documentation site with Scalar OpenAPI integration
- [x] ASP.NET Core 10 Clean Architecture backend solution (`Domain`, `Application`, `Infrastructure`, `Web`)
- [x] Domain entities, enums, PostGIS `Location` model, and specification queries
- [x] EF Core 10 + PostgreSQL 17/PostGIS setup with 4 committed migrations and `DatabaseSeeder`
- [x] Auth, Blood Inventory & Screening, Donations, Donor Profile/Wallet, Blood Wallet (incl. Redemption), Donation Campaigns, Donation Centers Live Map API, Admin Donor Verification/Search, Shortage Alerts & Notifications, and `GET /health`
- [x] Flutter Web & Mobile UI (13 screens) and CloudFront API base URL configuration
- [x] Docker Compose stack and GitHub Actions CI/CD pushing images to Docker Hub on `main`

## In Progress / Known Integration Items

- [x] Register `IDonationCenterService` and `IShortageAlertService` in `src/Application/DependancyInjection.cs` (currently missing from `HEAD`, required at runtime for `/api/centers`, `/api/alerts/shortage`, and `/api/notifications`)
- [ ] Complete Hospital Blood Request persistence and Blood Bank fulfillment flow (`BloodRequestService`)
- [ ] Fix notification read ownership check (`RecipientUserId == userId`) and apply the 90-day donation cooldown filter in `EligibleDonorsByProximitySpec`
- [ ] Connect remaining Flutter screens to live backend endpoints (replacing dummy JSON datasets and placeholder URLs)

## To Do

- [ ] Implement Ticket-based Hospital ↔ Blood Bank communication system
- [ ] Expand unit and integration test coverage (`BloodUnitTests`, inventory, wallet, blood requests, centers)
- [ ] Deploy the 3-tier architecture (S3 + CloudFront, ALB + EC2/ASG, RDS PostgreSQL/PostGIS) to AWS
- [ ] Complete GP2 final report and live defense presentation
