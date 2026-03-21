using System;

namespace ChurchMS1.Security
{
    /// <summary>
    /// Simple in-app login lockout policy:
    /// After 3 failed credential attempts, block all login attempts for 30 seconds.
    /// (State is kept in-memory for the lifetime of the application process.)
    /// </summary>
    public static class LoginLockoutPolicy
    {
        private static readonly object _sync = new object();

        public const int MaxFailedAttempts = 3;
        public static readonly TimeSpan LockoutDuration = TimeSpan.FromSeconds(30);

        private static int _failedAttempts;
        private static DateTime? _lockoutUntilUtc;

        public static bool IsLocked(out TimeSpan remaining)
        {
            lock (_sync)
            {
                if (_lockoutUntilUtc == null)
                {
                    remaining = TimeSpan.Zero;
                    return false;
                }

                var now = DateTime.UtcNow;
                if (now >= _lockoutUntilUtc.Value)
                {
                    _lockoutUntilUtc = null;
                    remaining = TimeSpan.Zero;
                    return false;
                }

                remaining = _lockoutUntilUtc.Value - now;
                return true;
            }
        }

        /// <summary>
        /// Registers a failed login attempt.
        /// Returns remaining attempts before lockout (0 if lockout is active/triggered).
        /// </summary>
        public static int RegisterFailure(out bool lockedOut, out TimeSpan remaining)
        {
            lock (_sync)
            {
                // If currently locked, just return remaining time.
                if (_lockoutUntilUtc != null)
                {
                    var now = DateTime.UtcNow;
                    if (now < _lockoutUntilUtc.Value)
                    {
                        lockedOut = true;
                        remaining = _lockoutUntilUtc.Value - now;
                        return 0;
                    }

                    // Lockout expired
                    _lockoutUntilUtc = null;
                }

                _failedAttempts++;

                if (_failedAttempts >= MaxFailedAttempts)
                {
                    _lockoutUntilUtc = DateTime.UtcNow.Add(LockoutDuration);
                    lockedOut = true;
                    remaining = LockoutDuration;

                    // Reset counter so user gets a fresh set of attempts after lockout
                    _failedAttempts = 0;

                    return 0;
                }

                lockedOut = false;
                remaining = TimeSpan.Zero;
                return MaxFailedAttempts - _failedAttempts;
            }
        }

        public static void Reset()
        {
            lock (_sync)
            {
                _failedAttempts = 0;
                _lockoutUntilUtc = null;
            }
        }
    }
}
