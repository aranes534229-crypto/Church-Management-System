using System;
using System.Windows.Forms;
using ChurchMS1.Security;
using ChurchMS1.Views;

namespace ChurchMS1
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Global exception handling (prevents raw stack traces / crashes)
            Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
            Application.ThreadException += (s, e) =>
            {
                AppLogger.Error(e.Exception, "Unhandled UI exception");
                MessageBox.Show(
                    "Something went wrong. Please try again or contact the admin.",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            };

            AppDomain.CurrentDomain.UnhandledException += (s, e) =>
            {
                if (e.ExceptionObject is Exception ex)
                    AppLogger.Error(ex, "Unhandled non-UI exception");
            };

            ApplicationConfiguration.Initialize();
            // ✅ Ensure schema for security recovery (forgot password)
            Repositories.DbSchema.EnsureSecurityRecoverySchema();


            // ✅ First-run bootstrap: create a temporary admin if DB has no users.
            try
            {
                EnsureFirstAdminAccount();
            }
            catch (Exception ex)
            {
                AppLogger.Error(ex, "Startup failed");
                MessageBox.Show(
                    "Startup failed. Check your database connection and try again.\n\n" + ex.Message,
                    "Startup Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            Application.Run(new LoginForm());
        }

        private static void EnsureFirstAdminAccount()
        {
            // NOTE: No hardcoded passwords. A strong temporary password is generated.
            if (Repositories.AppData.UsersRepo.GetAll().Count > 0) return;

            var tempPassword = PasswordHasher.GenerateStrongPassword();
            Repositories.AppData.UsersRepo.Add(new Models.User
            {
                FullName = "System Admin",
                Username = "admin",
                Password = tempPassword,
                Role = "Admin",
                Status = "Active"
            });

            AppLogger.Warn("First-run admin account created (username: admin). Temporary password shown to operator.");

            MessageBox.Show(
                "First-time setup\n\n" +
                "An admin account was created because the Users table was empty.\n\n" +
                "Username: admin\n" +
                $"Temporary Password: {tempPassword}\n\n" +
                "Please login and change this password immediately.",
                "Setup",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
