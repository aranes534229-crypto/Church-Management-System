using ChurchMS1.Models;

namespace ChurchMS1.Repositories
{
    public static class AppData
    {
        // ONE instance for whole app
        public static ClientRepository ClientsRepo { get; } = new ClientRepository();
        public static UserRepository UsersRepo { get; } = new UserRepository();
        public static PasswordResetRequestRepository PasswordResetRequestsRepo { get; } = new PasswordResetRequestRepository();
        public static ServiceEventRepository ServiceEventsRepo { get; } = new ServiceEventRepository();
        public static BookingRepository BookingsRepo { get; } = new BookingRepository();
        public static PaymentRepository PaymentsRepo { get; } = new PaymentRepository();
        public static ClientFeedbackRepository ClientFeedbackRepo { get; } = new ClientFeedbackRepository();
        public static AuditLogRepository AuditLogsRepo { get; } = new AuditLogRepository();

        // NOTE:
        // - Default users are NOT hardcoded here.
        // - First-run admin bootstrap is handled in Program.cs (temporary password generated at runtime).
    }
}
