using LTTQ_QLTV.Models;

namespace LTTQ_QLTV.Utilities
{
    public static class SessionManager
    {
        public static Account? CurrentAccount { get; set; }
        public static Employee? CurrentEmployee { get; set; }
        public static Reader? CurrentReader { get; set; }

        public static bool IsLoggedIn => CurrentAccount != null;

        public static bool IsEmployee => CurrentEmployee != null;
        public static bool IsReader => CurrentReader != null;

        public static bool IsAdmin => CurrentEmployee?.RoleId == 3; // Admin role ID
        public static bool IsLibrarian => CurrentEmployee?.RoleId == 1; // Librarian role ID
        public static bool IsWarehouseManager => CurrentEmployee?.RoleId == 2; // Warehouse Manager role ID

        public static string GetCurrentUserName()
        {
            if (CurrentEmployee != null)
                return CurrentEmployee.FullName;
            if (CurrentReader != null)
                return CurrentReader.FullName;
            return "Unknown";
        }

        public static string GetCurrentUserRole()
        {
            if (CurrentEmployee != null)
                return CurrentEmployee.RoleName ?? "Employee";
            if (CurrentReader != null)
                return "Reader";
            return "Unknown";
        }

        public static void Logout()
        {
            CurrentAccount = null;
            CurrentEmployee = null;
            CurrentReader = null;
        }
    }
}
