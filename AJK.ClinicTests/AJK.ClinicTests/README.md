# AJK.ClinicTests

Automated functional tests for the **Clinic Appointment and Patient Management System**
(ASP.NET Core MVC + MySQL), written with **Microsoft Playwright for .NET** and **NUnit**.

25 test cases cover 5 functional features. Every automated test matches a test case in the
Test Plan document (TC-01 to TC-25).

## Test coverage

| Feature | Folder / file | Test cases |
|---|---|---|
| F-01 Appointment Rescheduling | Tests/Rescheduling/RescheduleTests.cs | TC-01 to TC-05 |
| F-02 Patient Information Management | Tests/Patients/PatientTests.cs | TC-06 to TC-10 |
| F-03 Appointment Request | Tests/Appointments/AppointmentRequestTests.cs | TC-11 to TC-15 |
| F-04 Appointment Approval and Cancellation | Tests/Appointments/ApprovalCancellationTests.cs | TC-16 to TC-20 |
| F-05 Consultation Recording | Tests/Consultations/ConsultationTests.cs | TC-21 to TC-25 |

Test categories: `regression` (all 25 tests) and `smoke` (the main successful case of each
feature: TC-01, TC-06, TC-11, TC-16, TC-21).

## Project structure

```
AJK.ClinicTests/
├── Pages/                      # Page objects: how to click and type on each page
│   ├── BasePage.cs             # Shared by all pages (timeout, screenshot, navigation)
│   ├── LoginPage.cs
│   ├── AppointmentsPage.cs
│   ├── RequestAppointmentPage.cs
│   ├── ReschedulePage.cs
│   ├── PatientsPage.cs
│   └── ConsultationPage.cs
├── Tests/                      # Test cases, one folder per feature
│   ├── BaseTest.cs             # Setup, login helpers, screenshot after each test
│   ├── Rescheduling/
│   ├── Patients/
│   ├── Appointments/
│   └── Consultations/
├── Utils/                      # Settings and test data helpers
│   ├── TestConfig.cs           # Reads settings from environment variables
│   ├── DateHelper.cs
│   ├── TestData.cs
│   ├── PatientData.cs
│   └── ContactNumberTestData.cs  # Data rows for TC-07 / TC-08
├── AssemblySettings.cs         # Runs tests one at a time
├── test.runsettings            # Browser and speed settings
└── AJK.ClinicTests.csproj
```

Tests do not click or type directly. They call methods of the page objects, and the page
objects hold the locators. Assertions use Playwright's `Expect`, which waits for the page to
update before it checks.

## Why the tests run one at a time

All tests share one clinic database and the same doctor schedule. Running them in parallel
could make two tests use the same appointment slot at the same time, so
`AssemblySettings.cs` and `test.runsettings` set a single worker.

## Setup

1. Install the .NET 10 SDK.
2. Build once: `dotnet build`
3. Install the Playwright browsers: `pwsh bin/Debug/net10.0/playwright.ps1 install`

## Settings

Set these as Windows user environment variables. Never write real passwords in files or commit them.

| Name | Meaning |
|---|---|
| CLINIC_STAFF_EMAIL / CLINIC_STAFF_PASSWORD | Clinic staff test account |
| CLINIC_PATIENT_EMAIL / CLINIC_PATIENT_PASSWORD | Patient test account |
| CLINIC_DOCTOR_EMAIL / CLINIC_DOCTOR_PASSWORD | Doctor test account (the same doctor as below) |
| CLINIC_DOCTOR_NAME | Name of the test doctor |
| CLINIC_BASE_URL | Optional, default `http://localhost:5067` |
| CLINIC_DOCTOR_START / CLINIC_DOCTOR_END | Optional, default `09:00` / `12:00` |

The test doctor must be available on Mondays and **not** on Tuesdays.

## Run

Start the clinic app first, then:

```
dotnet test                                   # all tests
dotnet test --filter "Category=smoke"         # main cases only
dotnet test --filter "FullyQualifiedName~PatientTests"   # one feature
```

The speed is set in `test.runsettings` (`<SlowMo>600</SlowMo>`, in milliseconds).
After every test a screenshot is saved to `bin/Debug/net10.0/screenshots`, and its file name
starts with PASSED or FAILED.
