using LTTQ_QLTV.DAL;
using System;

namespace LTTQ_QLTV.BLL
{
    public class DashboardService
    {
        public static int GetBooksOnLoanCount()
        {
            try
            {
                var result = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM LoanDetail WHERE ActualReturnDate IS NULL");
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch
            {
                return 0;
            }
        }

        public static int GetOverdueBooksCount()
        {
            try
            {
                var result = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM LoanDetail WHERE ActualReturnDate IS NULL AND ExpiredDate < GETDATE()");
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch
            {
                return 0;
            }
        }

        public static int GetAvailableBooksCount()
        {
            try
            {
                var result = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM BookCopy WHERE BookStatusId = (SELECT StatusId FROM BookStatus WHERE StatusName = N'Sẵn sàng')");
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch
            {
                return 0;
            }
        }

        public static int GetTotalActiveReadersCount()
        {
            try
            {
                var result = DatabaseHelper.ExecuteScalar(
                    "SELECT COUNT(*) FROM Reader WHERE IsActive = 1");
                return result != null ? Convert.ToInt32(result) : 0;
            }
            catch
            {
                return 0;
            }
        }
    }
}
