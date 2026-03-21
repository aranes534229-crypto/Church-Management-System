using System;
using System.IO;

namespace ChurchMS1.Security
{
    /// <summary>
    /// Minimal file logger (no external packages).
    /// Logs are stored under: %LOCALAPPDATA%\ChurchMS1\logs\app.log
    /// </summary>
    public static class AppLogger
    {
        private static readonly object _lock = new object();

        private static readonly string _logPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "ChurchMS1",
            "logs",
            "app.log");

        public static void Info(string message) => Write("INFO", message);
        public static void Warn(string message) => Write("WARN", message);

        public static void Error(Exception ex, string message)
        {
            Write("ERROR", message + " | " + ex.GetType().Name + ": " + ex.Message + Environment.NewLine + ex);
        }

        private static void Write(string level, string message)
        {
            try
            {
                var dir = Path.GetDirectoryName(_logPath);
                if (!string.IsNullOrWhiteSpace(dir))
                    Directory.CreateDirectory(dir);

                var line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}";

                lock (_lock)
                {
                    File.AppendAllText(_logPath, line + Environment.NewLine);
                }
            }
            catch
            {
                // Never crash the app because logging failed.
            }
        }
    }
}
