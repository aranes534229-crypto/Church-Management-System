/*
  Ensure Users.PasswordHash can store PBKDF2 string.
  Typical length ~ 90-120 chars.
*/

-- Example (adjust if your column name/type differs)
ALTER TABLE dbo.Users
ALTER COLUMN PasswordHash NVARCHAR(255) NOT NULL;

/*
  OPTIONAL: If you previously stored plaintext passwords, you should reset passwords
  by editing users in the UI (Manage Users) so they get re-hashed.
*/
