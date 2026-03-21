# ChurchMS1 Security Policies & Documentation

This document is provided to satisfy the **Security Policies & Documentation** rubric requirement.

## 1) Password Policy
- Minimum length: **8+** characters.
- Must include: **uppercase, lowercase, number, special character**.
- Passwords are **never stored in plaintext**.
- Storage method: **PBKDF2 (SHA-256, 100,000 iterations)** with a per-user random salt.
- Users should change the **temporary first-run password** immediately.

## 2) Authentication Policy
- Users authenticate using **Username + Password**.
- Login attempts are **logged** (username only; passwords are never logged).
- Accounts can be marked **Inactive** to block login.

## 3) Access Control Policy (RBAC)
Roles:
- **Admin**
  - Full access to manage users/staff
  - Can verify/unverify payments
  - Can enable/disable service/events
- **Staff**
  - Can view/manage only their own transactions and schedules
  - Admin-only sidebar features are hidden/disabled

Enforcement:
- Forms call `RoleGuard.RequireLogin()` and admin-only features call `RoleGuard.RequireAdmin()`.
- Staff views are filtered by `CreatedByUserId` / `AssignedToUserId`.

## 4) Data Protection & Encryption
- DB connection is configured for TLS: `Encrypt=True`.
- Certificate validation is required in production: `TrustServerCertificate=False`.
- Passwords are stored as secure hashes (PBKDF2).

## 5) Input Validation
- Controllers validate required fields.
- Passwords are validated for strength (8+, mixed character types).
- All SQL uses **parameterized queries** to prevent SQL Injection.

## 6) Error Handling & Logging
- Global exception handlers prevent raw crashes and capture errors.
- Logs are written to: `%LOCALAPPDATA%\ChurchMS1\logs\app.log`
- Events logged:
  - Login attempts (success/failure)
  - Unhandled errors

## 7) Backup Strategy
- Database backups should be configured via SQL Server (Full + Differential + Log backups).
- Suggested schedule:
  - Full backup: daily
  - Differential: every 6 hours
  - Log backup: every 15 minutes (if using full recovery)
- Backups must be stored in a separate location (external drive or secured network storage).

## 8) Incident Response Plan (basic)
1. Identify the incident (e.g., repeated failed logins, corrupted data, suspicious changes).
2. Contain: disable affected accounts, isolate workstation if needed.
3. Eradicate: remove malicious changes, patch vulnerabilities.
4. Recover: restore from backups if needed.
5. Post-incident review: document root cause and preventive actions.
