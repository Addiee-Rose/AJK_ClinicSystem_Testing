DROP DATABASE IF EXISTS clinic_db;
CREATE DATABASE clinic_db CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
USE clinic_db;

-- ==========================================================
-- 1. LOOKUP TABLES (Must be created before main tables)
-- ==========================================================

CREATE TABLE Roles (
    RoleId INT NOT NULL AUTO_INCREMENT,
    RoleName VARCHAR(50) NOT NULL,
    Description VARCHAR(200) NULL,
    PRIMARY KEY (RoleId),
    UNIQUE KEY UQ_Roles_RoleName (RoleName)
) ENGINE=InnoDB;

CREATE TABLE StaffPositions (
    PositionId INT NOT NULL AUTO_INCREMENT,
    PositionName VARCHAR(100) NOT NULL,
    Description VARCHAR(200) NULL,
    PRIMARY KEY (PositionId),
    UNIQUE KEY UQ_StaffPositions_PositionName (PositionName)
) ENGINE=InnoDB;

CREATE TABLE Specializations (
    SpecializationId INT NOT NULL AUTO_INCREMENT,
    SpecializationName VARCHAR(100) NOT NULL,
    Description VARCHAR(200) NULL,
    PRIMARY KEY (SpecializationId),
    UNIQUE KEY UQ_Specializations_SpecializationName (SpecializationName)
) ENGINE=InnoDB;

CREATE TABLE Genders (
    GenderId INT NOT NULL AUTO_INCREMENT,
    GenderName VARCHAR(50) NOT NULL,
    PRIMARY KEY (GenderId),
    UNIQUE KEY UQ_Genders_GenderName (GenderName)
) ENGINE=InnoDB;

CREATE TABLE AppointmentStatuses (
    StatusId INT NOT NULL AUTO_INCREMENT,
    StatusName VARCHAR(50) NOT NULL,
    Description VARCHAR(200) NULL,
    PRIMARY KEY (StatusId),
    UNIQUE KEY UQ_AppointmentStatuses_StatusName (StatusName)
) ENGINE=InnoDB;

-- ==========================================================
-- 2. MAIN ENTITY TABLES
-- ==========================================================

CREATE TABLE Users (
    UserId INT NOT NULL AUTO_INCREMENT,
    Email VARCHAR(100) NOT NULL,
    PasswordHash VARCHAR(255) NOT NULL,
    RoleId INT NOT NULL,
    PRIMARY KEY (UserId),
    UNIQUE KEY UQ_Users_Email (Email),
    CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES Roles (RoleId)
) ENGINE=InnoDB;

CREATE TABLE ClinicStaff (
    StaffId INT NOT NULL AUTO_INCREMENT,
    UserId INT NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    PositionId INT NOT NULL,
    PRIMARY KEY (StaffId),
    UNIQUE KEY UQ_ClinicStaff_UserId (UserId),
    CONSTRAINT FK_ClinicStaff_Users FOREIGN KEY (UserId) REFERENCES Users (UserId),
    CONSTRAINT FK_ClinicStaff_Positions FOREIGN KEY (PositionId) REFERENCES StaffPositions (PositionId)
) ENGINE=InnoDB;

CREATE TABLE Doctors (
    DoctorId INT NOT NULL AUTO_INCREMENT,
    UserId INT NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    SpecializationId INT NOT NULL,
    AvailableDays VARCHAR(100) NOT NULL,
    StartTime TIME NOT NULL,
    EndTime TIME NOT NULL,
    PRIMARY KEY (DoctorId),
    UNIQUE KEY UQ_Doctors_UserId (UserId),
    CONSTRAINT FK_Doctors_Users FOREIGN KEY (UserId) REFERENCES Users (UserId),
    CONSTRAINT FK_Doctors_Specializations FOREIGN KEY (SpecializationId) REFERENCES Specializations (SpecializationId)
) ENGINE=InnoDB;

CREATE TABLE Patients (
    PatientId INT NOT NULL AUTO_INCREMENT,
    UserId INT NOT NULL,
    FullName VARCHAR(100) NOT NULL,
    BirthDate DATE NOT NULL,
    GenderId INT NOT NULL,
    ContactNumber VARCHAR(20) NOT NULL,
    Address VARCHAR(200) NOT NULL,
    PRIMARY KEY (PatientId),
    UNIQUE KEY UQ_Patients_UserId (UserId),
    CONSTRAINT FK_Patients_Users FOREIGN KEY (UserId) REFERENCES Users (UserId),
    CONSTRAINT FK_Patients_Genders FOREIGN KEY (GenderId) REFERENCES Genders (GenderId)
) ENGINE=InnoDB;

CREATE TABLE Appointments (
    AppointmentId INT NOT NULL AUTO_INCREMENT,
    PatientId INT NOT NULL,
    DoctorId INT NOT NULL,
    AppointmentDate DATE NOT NULL,
    AppointmentTime TIME NOT NULL,
    Reason VARCHAR(300) NOT NULL,
    StatusId INT NOT NULL DEFAULT 1, -- Defaults to 1 ('Pending')
    PRIMARY KEY (AppointmentId),
    CONSTRAINT FK_Appointments_Patients FOREIGN KEY (PatientId) REFERENCES Patients (PatientId),
    CONSTRAINT FK_Appointments_Doctors FOREIGN KEY (DoctorId) REFERENCES Doctors (DoctorId),
    CONSTRAINT FK_Appointments_Statuses FOREIGN KEY (StatusId) REFERENCES AppointmentStatuses (StatusId)
) ENGINE=InnoDB;

CREATE TABLE ConsultationRecords (
    RecordId INT NOT NULL AUTO_INCREMENT,
    AppointmentId INT NOT NULL,
    ConsultationDate DATE NOT NULL,
    Diagnosis VARCHAR(500) NOT NULL,
    TreatmentNotes VARCHAR(1000) NOT NULL,
    PRIMARY KEY (RecordId),
    UNIQUE KEY UQ_ConsultationRecords_Appointment (AppointmentId),
    CONSTRAINT FK_ConsultationRecords_Appointments FOREIGN KEY (AppointmentId) REFERENCES Appointments (AppointmentId)
) ENGINE=InnoDB;

-- ==========================================================
-- 3. SEED DATA: LOOKUP TABLES
-- ==========================================================

INSERT INTO Roles (RoleId, RoleName, Description) VALUES
(1, 'Admin', 'Full system administration access'),
(2, 'Staff', 'Clinic front-desk and administrative personnel'),
(3, 'Doctor', 'Medical practitioner handling consultations'),
(4, 'Patient', 'Registered clinic patient');

INSERT INTO StaffPositions (PositionId, PositionName, Description) VALUES
(1, 'Receptionist', 'Manages patient check-ins, scheduling, and inquiries'),
(2, 'Clinic Administrator', 'Oversees clinic operations, billing, and staff'),
(3, 'Clinic Nurse', 'Records patient vital signs, administers medications, and assists doctors'),
(4, 'Triage Assistant', 'Screens incoming patients, assesses urgency, and manages queues'),
(5, 'Nursing Aide', 'Prepares exam rooms, sterilizes instruments, and assists with patient care'),
(6, 'Medical Technologist', 'Performs laboratory tests such as CBC, urinalysis, and blood chemistry'),
(7, 'Radiologic Technologist', 'Operates X-ray and diagnostic imaging equipment'),
(8, 'Pharmacy Dispenser', 'Prepares and dispenses prescribed medicines and tracks inventory'),
(9, 'Billing Cashier', 'Processes consultation fees, official receipts, and HMO/PhilHealth claims'),
(10, 'Medical Records Clerk', 'Organizes patient charts, medical certificates, and referral documents'),
(11, 'Clinic Aide / Utility', 'Maintains clinic cleanliness, sanitation, and supply restocking');

INSERT INTO Specializations (SpecializationId, SpecializationName, Description) VALUES
(1, 'General Medicine', 'Primary care, routine check-ups, and general illnesses'),
(2, 'Pediatrics', 'Medical care for infants, children, and adolescents'),
(3, 'Dermatology', 'Diagnosis and treatment of skin, hair, and nail conditions'),
(4, 'Internal Medicine', 'Prevention, diagnosis, and treatment of adult diseases'),
(5, 'Family Medicine', 'Comprehensive healthcare for individuals and families of all ages'),
(6, 'Obstetrics and Gynecology (OB-GYN)', 'Women’s reproductive health, pregnancy, and childbirth care'),
(7, 'Cardiology', 'Diagnosis and treatment of heart and blood vessel conditions'),
(8, 'ENT (Otolaryngology)', 'Care for ear, nose, throat, head, and neck disorders'),
(9, 'Ophthalmology', 'Comprehensive eye care, vision testing, and eye disease treatment'),
(10, 'Orthopedics', 'Treatment of bone, joint, ligament, tendon, and muscle conditions'),
(11, 'Dentistry', 'Oral health, dental check-ups, cleanings, and tooth procedures'),
(12, 'Pulmonology', 'Diagnosis and treatment of respiratory and lung conditions'),
(13, 'Gastroenterology', 'Care for digestive system and gastrointestinal disorders'),
(14, 'Endocrinology', 'Treatment of diabetes, thyroid, and hormonal disorders'),
(15, 'Psychiatry', 'Diagnosis and medical management of mental health conditions');

INSERT INTO Genders (GenderId, GenderName) VALUES
(1, 'Male'),
(2, 'Female');

INSERT INTO AppointmentStatuses (StatusId, StatusName, Description) VALUES
(1, 'Pending', 'Appointment requested and awaiting clinic approval'),
(2, 'Approved', 'Appointment confirmed and scheduled'),
(3, 'Completed', 'Consultation has been finished'),
(4, 'Cancelled', 'Appointment was cancelled by patient or clinic');

-- ==========================================================
-- 4. SEED DATA: MAIN TABLES (All accounts use password: Clinic@123)
-- ==========================================================

-- RoleId: 1 = Admin, 2 = Staff, 3 = Doctor, 4 = Patient
INSERT INTO Users (UserId, Email, PasswordHash, RoleId) VALUES
(1, 'staff1@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 2),
(2, 'staff2@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 2),
(3, 'doctor1@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 3),
(4, 'doctor2@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 3),
(5, 'doctor3@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 3),
(6, 'patient1@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 4),
(7, 'patient2@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 4),
(8, 'patient3@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 4),
(9, 'patient4@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 4),
(10, 'patient5@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 4),
(11, 'patient6@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 4),
(12, 'admin@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 1),
(13, 'doctor4@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 3),
(14, 'doctor5@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 3),
(15, 'doctor6@clinic.test', 'AQAAAAIAAYagAAAAEBAdnKIXY+NWQbovcWNcml8ptV5AkS5yETccU6AXdXuo48cenULvUEkNRTzeBYf3dA==', 3);
-- PositionId: 1 = Receptionist, 2 = Clinic Administrator (3 to 11 available in StaffPositions)
INSERT INTO ClinicStaff (StaffId, UserId, FullName, PositionId) VALUES
(1, 1, 'Rosa Dizon', 1),
(2, 2, 'Mark Lim', 2);
-- SpecializationId: 1 = General Medicine, 2 = Pediatrics, 3 = Dermatology, 6 = OB-GYN, 7 = Cardiology, 11 = Dentistry
INSERT INTO Doctors (DoctorId, UserId, FullName, SpecializationId, AvailableDays, StartTime, EndTime) VALUES
(1, 3, 'Maria Santos', 1, 'Mon, Wed, Fri', '09:00:00', '17:00:00'),
(2, 4, 'Jose Reyes', 2, 'Tue, Thu', '08:00:00', '16:00:00'),
(3, 5, 'Ana Cruz', 3, 'Mon, Tue, Wed, Thu, Fri', '10:00:00', '18:00:00'),
(4, 13, 'Clarissa Villanueva', 6, 'Mon, Wed, Fri', '09:00:00', '16:00:00'),
(5, 14, 'Rafael Morales', 7, 'Tue, Thu, Sat', '08:00:00', '15:00:00'),
(6, 15, 'Beatrice Tan', 11, 'Mon, Tue, Thu, Fri', '09:00:00', '17:00:00');
-- GenderId: 1 = Male, 2 = Female
INSERT INTO Patients (PatientId, UserId, FullName, BirthDate, GenderId, ContactNumber, Address) VALUES
(1, 6, 'Juan Dela Cruz', '2001-03-14', 1, '09171234501', 'Lahug, Cebu City'),
(2, 7, 'Elena Garcia', '1995-07-22', 2, '09171234502', 'Mandaue City, Cebu'),
(3, 8, 'Pedro Ramos', '1988-11-05', 1, '09171234503', 'Talisay City, Cebu'),
(4, 9, 'Lia Mendoza', '2015-01-30', 2, '09171234504', 'Banilad, Cebu City'),
(5, 10, 'Carlo Bautista', '1979-09-18', 1, '09171234505', 'Consolacion, Cebu'),
(6, 11, 'Sofia Navarro', '2003-05-09', 2, '09171234506', 'Mabolo, Cebu City');
-- StatusId: 1 = Pending, 2 = Approved, 3 = Completed, 4 = Cancelled
INSERT INTO Appointments (AppointmentId, PatientId, DoctorId, AppointmentDate, AppointmentTime, Reason, StatusId) VALUES
(1, 1, 1, '2026-11-02', '09:30:00', 'Fever and cough for three days', 3),
(2, 2, 3, '2026-11-04', '10:30:00', 'Skin rash on the arms', 3),
(3, 4, 2, '2026-11-05', '08:30:00', 'Child wellness check-up', 3),
(4, 3, 1, '2026-11-06', '14:00:00', 'High blood pressure follow-up', 3),
(5, 5, 3, '2026-11-09', '11:00:00', 'Acne consultation', 4),
(6, 6, 1, '2026-11-11', '10:00:00', 'Headache and dizziness', 4),
(7, 1, 3, '2026-11-25', '15:00:00', 'Skin allergy follow-up', 2),
(8, 2, 1, '2026-11-27', '09:00:00', 'Annual physical examination', 2),
(9, 4, 2, '2026-12-01', '09:00:00', 'Vaccination schedule', 2),
(10, 5, 1, '2026-12-02', '13:30:00', 'Back pain', 1),
(11, 6, 3, '2026-12-03', '10:00:00', 'Hair loss consultation', 1),
(12, 3, 2, '2026-12-03', '14:30:00', 'Cough in my child', 1);
INSERT INTO ConsultationRecords (RecordId, AppointmentId, ConsultationDate, Diagnosis, TreatmentNotes) VALUES
(1, 1, '2026-11-02', 'Acute upper respiratory infection', 'Rest, increase fluids, paracetamol every 6 hours as needed. Return if fever persists.'),
(2, 2, '2026-11-04', 'Contact dermatitis', 'Avoid the suspected soap. Apply prescribed topical cream twice daily for one week.'),
(3, 3, '2026-11-05', 'Healthy child, growth on track', 'Continue balanced diet. Next check-up in six months.'),
(4, 4, '2026-11-06', 'Hypertension, controlled', 'Continue current medication. Reduce salt intake. Monitor blood pressure at home.');
