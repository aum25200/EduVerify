# EduVerify – Student Credential & Placement Verification Portal

<p align="center">
  <strong>A Full-Stack Student Academic Credential Management and Verification Platform</strong>
</p>

<p align="center">
  Built with Angular, ASP.NET Core Web API and PostgreSQL
</p>

---

## Overview

**EduVerify** is a full-stack web application designed to simplify student academic credential management and verification.

The platform provides a centralized environment for students, college administrators and recruiters to manage academic records, digital credentials and consent-based verification requests.

It aims to reduce manual verification efforts and make academic credential management more organized, secure and accessible.

## Problem Statement

Traditional academic credential verification can involve manual document checking, communication delays and difficulty maintaining accurate student records.

EduVerify addresses these challenges by providing:

- Centralized academic record management.
- Digital credential storage and verification.
- QR-code-based credential verification.
- Consent-based recruiter verification.
- Bulk student data import.
- Academic data anomaly detection.
- Audit logging for system activities.

## Technology Stack

| Component | Technology |
|---|---|
| Frontend | Angular |
| Programming Language | TypeScript |
| Backend | ASP.NET Core Web API |
| Framework | .NET 11 |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Authentication | ASP.NET Core Identity |
| Authorization | JWT and Role-Based Authorization |
| Credential Hashing | SHA-256 |
| QR Code | QRCoder |
| CSV Processing | CsvHelper |
| Frontend Hosting | Vercel |
| Backend Hosting | Render |
| Database Hosting | Neon |

## System Architecture

```text
                 USERS
                   |
                   v
          ANGULAR FRONTEND
                   |
             HTTP / REST API
                   |
                   v
          ASP.NET CORE WEB API
                   |
        +----------+----------+
        |          |          |
        v          v          v
   Controllers  Services  Authentication
        |          |          |
        +----------+----------+
                   |
                   v
          ENTITY FRAMEWORK CORE
                   |
                   v
             POSTGRESQL
              (NEON)
```

## Application Modules

### 1. Student Module

- Student registration and login.
- View student profile.
- Access academic records.
- View uploaded credentials.
- Receive recruiter consent requests.
- Respond to consent requests.

### 2. Administrator Module

- Administrator authentication.
- Student data management.
- Bulk student import using CSV files.
- Student data validation.
- Academic anomaly detection.
- View and resolve anomalies.
- Credential management.

### 3. Recruiter Module

- Recruiter authentication.
- Submit student verification requests.
- Request student consent.
- Access authorized credential verification workflows.

### 4. Digital Credential Management

- Upload academic credentials.
- Generate SHA-256 file hashes.
- Generate QR codes.
- Verify credential status.
- Revoke credentials.
- Identify revoked credentials during verification.

### 5. Consent Management

- Recruiters submit verification requests.
- Students review incoming requests.
- Students respond to consent requests.
- Request status is maintained in the database.

### 6. Audit Logging

- Record important system activities.
- Maintain an activity history for traceability.

## Security Features

- JWT-based authentication.
- ASP.NET Core Identity.
- Role-based authorization.
- Password validation.
- SHA-256 credential hashing.
- Consent-based verification workflow.
- Audit logging.
- Environment-based configuration for sensitive settings.

## Database Design

EduVerify uses PostgreSQL with Entity Framework Core.

The database contains entities for:

- Application Users
- Institutions
- Students
- Academic Records
- Credentials
- Consent Requests
- Audit Logs
- Validation Anomalies

## Live Application

**Frontend:**  
https://edu-verify-two.vercel.app/login

**Backend API:**  
https://eduverify-al31.onrender.com

**Source Code:**  
https://github.com/aum25200/EduVerify

**Database:** Neon PostgreSQL

## Running the Project Locally

### Prerequisites

Install the following:

- .NET SDK 11
- Node.js and npm
- Angular CLI
- PostgreSQL
- Visual Studio Code or Visual Studio
- Git

### 1. Clone the Repository

```bash
git clone https://github.com/aum25200/EduVerify.git
cd EduVerify
```

### 2. Run the Backend

```powershell
cd Backend
dotnet restore
dotnet build EduVerify.slnx
dotnet run --project EduVerify.API
```

Configure the PostgreSQL connection string and JWT settings through environment variables or .NET User Secrets before running the backend.

### 3. Run the Frontend

Open another terminal:

```powershell
cd eduverify-frontend
npm install
npm.cmd start
```

Configure the API base URL in:

```text
src/app/services/api.config.ts
```

## Project Structure

```text
EduVerify/
│
├── Backend/
│   ├── EduVerify.API/
│   ├── EduVerify.Application/
│   ├── EduVerify.Domain/
│   ├── EduVerify.Infrastructure/
│   └── EduVerify.slnx
│
├── eduverify-frontend/
│   └── src/
│
├── README.md
└── .gitignore
```

## Deployment Architecture

| Service | Platform |
|---|---|
| Angular Frontend | Vercel |
| ASP.NET Core Backend | Render |
| PostgreSQL Database | Neon |

The frontend communicates with the backend through REST API endpoints. The backend connects to the PostgreSQL database using Entity Framework Core.

## Future Enhancements

- Institution-specific administrator accounts.
- Advanced analytics and reporting.
- Email notifications.
- Enhanced credential-sharing workflows.
- Automated testing and CI/CD pipelines.
- Integration with authorized academic credential systems, subject to API availability and institutional approval.

## Learning Outcomes

Through EduVerify, the project demonstrates practical implementation of:

- Full-stack application development.
- C# and ASP.NET Core Web API.
- Angular frontend development.
- REST API integration.
- Entity Framework Core.
- PostgreSQL database management.
- JWT authentication and authorization.
- File handling and cryptographic hashing.
- Application deployment and debugging.

## Author

**Om Nagpure**

GitHub: [aum25200](https://github.com/aum25200)

Project: [EduVerify Repository](https://github.com/aum25200/EduVerify)

---

*EduVerify – Making Academic Credential Verification More Organized and Accessible.*