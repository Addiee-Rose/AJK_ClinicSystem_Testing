AJK Clinic System — Automated Test Suite

Automated functional, boundary, negative, and data-verification tests for the Clinic Appointment and Patient Management System (AJK_ClinicSystem), built with NUnit and Microsoft Playwright for .NET.

Project Structure

• Pages/ — Page Object Model classes (LoginPage, PatientsPage, AppointmentsPage, AppointmentFormPage, ReschedulePage, ConsultationFormPage)
• Tests/ — 25 automated NUnit test cases (TC-01 to TC-25) organized by feature:
	• Rescheduling/RescheduleTests.cs (TC-01 – TC-05)
	• Patients/PatientTests.cs (TC-06 – TC-10)
	• Appointments/AppointmentRequestTests.cs (TC-11 – TC-15)
	• Appointments/ApprovalCancellationTests.cs (TC-16 – TC-20)
	• Consultations/ConsultationTests.cs (TC-21 – TC-25)
• Utils/ — Configuration loader (TestConfig.cs), date helpers (DateHelper.cs), and test data builders (TestData.cs)
• test.runsettings — NUnit single-worker and Playwright browser execution settings

Prerequisites

1. .NET SDK (.NET 8.0 or compatible)
2. MySQL Server with the clinic_db database imported from AJK_ClinicSystem_MySQL_SCRIPT.sql
3. PowerShell (for installing Playwright Chromium binaries on first setup)

Setup & Execution Instructions


1. Configure and Start the Web Application (AJK_ClinicSystem)

1. Open AJK_ClinicSystem/appsettings.json and update the MySQL connection string with your local database credentials:json
"DefaultConnection": "server=localhost;database=clinic_db;user=root;password=YOUR_PASSWORD_HERE;"
Use code with caution.
2. Ensure the test doctor (Maria Santos) is configured in the database with availability on Monday from 09:00 to 12:00 (matching AJK_ClinicSystem_MySQL_SCRIPT.sql).
3. Start the web application from the AJK_ClinicSystem folder:bash
cd AJK_ClinicSystem
dotnet run
Use code with caution.
Verify that the application is listening on http://localhost:5067 and keep it running.

2. Install Playwright Browsers (First Time Only)

In a separate terminal, build the test project and install Chromium:
bash
cd AJK.ClinicTests
dotnet build
pwsh bin/Debug/net*/playwright.ps1 install chromium
Use code with caution.

3. Configure Test Account Environment Variables

In compliance with repository security guidelines, no account credentials are stored in this repository. Before running the tests, set the following environment variables in your terminal (or inside <RunConfiguration><EnvironmentVariables> in test.runsettings):
PowerShell example:
powershell
$env:CLINIC_BASE_URL="http://localhost:5067"
$env:CLINIC_STAFF_EMAIL="staff@clinic.test"
$env:CLINIC_STAFF_PASSWORD="YourStaffPassword"
$env:CLINIC_PATIENT_EMAIL="patient@clinic.test"
$env:CLINIC_PATIENT_PASSWORD="YourPatientPassword"
$env:CLINIC_DOCTOR_EMAIL="doctor@clinic.test"
$env:CLINIC_DOCTOR_PASSWORD="YourDoctorPassword"
$env:CLINIC_DOCTOR_NAME="Maria Santos"
Use code with caution.

Variable	Description
CLINIC_BASE_URL
	Base URL of the running clinic system (default: http://localhost:5067)
CLINIC_STAFF_EMAIL / CLINIC_STAFF_PASSWORD
	Login credentials for a Clinic Staff account
CLINIC_PATIENT_EMAIL / CLINIC_PATIENT_PASSWORD
	Login credentials for a Patient account
CLINIC_DOCTOR_EMAIL / CLINIC_DOCTOR_PASSWORD
	Login credentials for the Doctor account (Maria Santos)
CLINIC_DOCTOR_NAME
	Full name of the test doctor available Mondays 09:00–12:00 (Maria Santos)


4. Run the Automated Test Suite

Execute all 25 test cases using test.runsettings (which configures single-worker execution to prevent database conflicts):
bash
dotnet test --settings test.runsettings
Use code with caution.
(Alternatively, in Visual Studio: select Test -> Configure Run Settings -> Select Solution Wide runsettings File -> test.runsettings, then click Run All Tests in Test Explorer.)

Authors (Group AJK)

• Joannie Marie Alcujeres — Appointment Rescheduling (TC-01–TC-05) & Patient Information Management (TC-06–TC-10)
• Gweneth Kelly C. Cabanig — Appointment Request (TC-11–TC-15) & Appointment Approval and Cancellation (TC-16–TC-20)
• Adrian Louis C. Rosal — Consultation Recording (TC-21–TC-25), Test Automation Framework & Repository Setup
