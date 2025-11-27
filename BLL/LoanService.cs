using System.Data;
using System.Data.SqlClient;
using LTTQ_QLTV.DAL;
using LTTQ_QLTV.Models;

namespace LTTQ_QLTV.BLL
{
    public class LoanService
    {
        // NEW: Get current borrowing count for a reader (for limit checking)
        public static int GetCurrentBorrowingCount(int readerId)
        {
            try
            {
                string query = @"
                    SELECT COUNT(*) 
                    FROM LoanDetail LD
                    INNER JOIN Loan L ON LD.LoanId = L.LoanId
                    WHERE L.ReaderId = @ReaderId 
                      AND LD.ActualReturnDate IS NULL";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReaderId", readerId)
                };

                var result = DatabaseHelper.ExecuteScalar(query, parameters);
                return Convert.ToInt32(result);
            }
            catch
            {
                return 0;
            }
        }

        // Borrow books using stored procedure with TVP
        public static (bool success, string message, int loanId) BorrowBooks(
            int readerId, 
            int employeeId, 
            List<(int CopyId, DateTime ExpiredDate, int LoanConditionId)> loanItems,
            string? note = null)
        {
            try
            {
                using (var conn = DatabaseHelper.GetConnection())
                {
                    conn.Open();

                    using (var cmd = new SqlCommand("sp_BorrowBooksTransaction", conn))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;

                        // Create DataTable for TVP
                        DataTable dtLoanItems = new DataTable();
                        dtLoanItems.Columns.Add("CopyId", typeof(int));
                        dtLoanItems.Columns.Add("ExpiredDate", typeof(DateTime));
                        dtLoanItems.Columns.Add("LoanConditionId", typeof(int));

                        foreach (var item in loanItems)
                        {
                            dtLoanItems.Rows.Add(item.CopyId, item.ExpiredDate, item.LoanConditionId);
                        }

                        // Add parameters
                        cmd.Parameters.AddWithValue("@ReaderId", readerId);
                        cmd.Parameters.AddWithValue("@EmployeeId", employeeId);
                        cmd.Parameters.AddWithValue("@Note", (object?)note ?? DBNull.Value);

                        var paramItems = new SqlParameter("@LoanItemsList", SqlDbType.Structured)
                        {
                            TypeName = "dbo.udt_LoanItems",
                            Value = dtLoanItems
                        };
                        cmd.Parameters.Add(paramItems);

                        // Execute and get result
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                int newLoanId = Convert.ToInt32(reader["NewLoanId"]);
                                string message = reader["Message"].ToString() ?? "";
                                return (true, message, newLoanId);
                            }
                        }
                    }
                }

                return (false, "Không nhận được phản hồi từ hệ thống", 0);
            }
            catch (SqlException ex)
            {
                // Handle trigger errors
                if (ex.Number == 50000)
                {
                    return (false, ex.Message, 0);
                }
                return (false, $"Lỗi SQL: {ex.Message}", 0);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}", 0);
            }
        }

        // Return a book
        public static bool ReturnBook(int loanDetailId, int returnConditionId, decimal fineAmount, string? note = null)
        {
            try
            {
                string query = @"
                    UPDATE LoanDetail 
                    SET ActualReturnDate = GETDATE(),
                        ReturnConditionId = @ReturnConditionId,
                        FineAmount = @FineAmount,
                        Note = CASE 
                                WHEN @Note IS NOT NULL THEN @Note
                                ELSE Note
                               END
                    WHERE LoanDetailId = @LoanDetailId";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@LoanDetailId", loanDetailId),
                    new SqlParameter("@ReturnConditionId", returnConditionId),
                    new SqlParameter("@FineAmount", fineAmount),
                    new SqlParameter("@Note", (object?)note ?? DBNull.Value)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }

        // Get borrowed books by reader (not returned yet)
        public static List<LoanDetail> GetBorrowedBooksByReader(int readerId)
        {
            string query = @"
                SELECT 
                    LD.LoanDetailId,
                    LD.LoanId,
                    L.LoanCode,
                    LD.CopyId,
                    BC.Barcode,
                    BT.Name AS BookTitleName,
                    LD.ExpiredDate,
                    LD.LoanConditionId,
                    LCond.ConditionName AS LoanConditionName,
                    LD.ReturnConditionId,
                    LD.ActualReturnDate,
                    LD.FineAmount,
                    LD.Note,
                    L.LoanDate
                FROM LoanDetail LD
                INNER JOIN Loan L ON LD.LoanId = L.LoanId
                INNER JOIN BookCopy BC ON LD.CopyId = BC.CopyId
                INNER JOIN BookTitle BT ON BC.BookTitleId = BT.BookTitleId
                INNER JOIN BookCondition LCond ON LD.LoanConditionId = LCond.ConditionId
                WHERE L.ReaderId = @ReaderId AND LD.ActualReturnDate IS NULL
                ORDER BY LD.ExpiredDate";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@ReaderId", readerId)
            };

            var dt = DatabaseHelper.ExecuteQuery(query, parameters);
            return LoanDetailDataTableToList(dt);
        }

        // Get overdue books - FIXED: Added ReturnConditionId columns
        public static List<LoanDetail> GetOverdueBooks()
        {
            string query = @"
                SELECT 
                    LD.LoanDetailId,
                    LD.LoanId,
                    L.LoanCode,
                    R.ReaderCode,
                    R.FullName AS ReaderName,
                    R.Email,
                    R.Telephone,
                    LD.CopyId,
                    BC.Barcode,
                    BT.Name AS BookTitleName,
                    LD.ExpiredDate,
                    DATEDIFF(DAY, LD.ExpiredDate, GETDATE()) AS OverdueDays,
                    LD.LoanConditionId,
                    LCond.ConditionName AS LoanConditionName,
                    LD.ReturnConditionId,
                    LD.ActualReturnDate,
                    LD.FineAmount,
                    LD.Note,
                    L.LoanDate
                FROM LoanDetail LD
                INNER JOIN Loan L ON LD.LoanId = L.LoanId
                INNER JOIN Reader R ON L.ReaderId = R.ReaderId
                INNER JOIN BookCopy BC ON LD.CopyId = BC.CopyId
                INNER JOIN BookTitle BT ON BC.BookTitleId = BT.BookTitleId
                INNER JOIN BookCondition LCond ON LD.LoanConditionId = LCond.ConditionId
                WHERE LD.ActualReturnDate IS NULL 
                  AND LD.ExpiredDate < GETDATE()
                ORDER BY LD.ExpiredDate";

            var dt = DatabaseHelper.ExecuteQuery(query);
            return LoanDetailDataTableToList(dt);
        }

        // Get loan history by reader
        public static List<LoanDetail> GetLoanHistoryByReader(int readerId)
        {
            string query = @"
                SELECT 
                    LD.LoanDetailId,
                    LD.LoanId,
                    L.LoanCode,
                    LD.CopyId,
                    BC.Barcode,
                    BT.Name AS BookTitleName,
                    LD.ExpiredDate,
                    LD.LoanConditionId,
                    LCond.ConditionName AS LoanConditionName,
                    LD.ReturnConditionId,
                    RCond.ConditionName AS ReturnConditionName,
                    LD.ActualReturnDate,
                    LD.FineAmount,
                    LD.Note,
                    L.LoanDate
                FROM LoanDetail LD
                INNER JOIN Loan L ON LD.LoanId = L.LoanId
                INNER JOIN BookCopy BC ON LD.CopyId = BC.CopyId
                INNER JOIN BookTitle BT ON BC.BookTitleId = BT.BookTitleId
                INNER JOIN BookCondition LCond ON LD.LoanConditionId = LCond.ConditionId
                LEFT JOIN BookCondition RCond ON LD.ReturnConditionId = RCond.ConditionId
                WHERE L.ReaderId = @ReaderId
                ORDER BY L.LoanDate DESC, LD.ExpiredDate";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@ReaderId", readerId)
            };

            var dt = DatabaseHelper.ExecuteQuery(query, parameters);
            return LoanDetailDataTableToList(dt);
        }

        // Calculate suggested fine amount based on overdue days
        public static decimal CalculateFine(DateTime expiredDate, int finePerDay = 5000)
        {
            if (DateTime.Now <= expiredDate)
                return 0;

            var overdueDays = (DateTime.Now - expiredDate).Days;
            return overdueDays * finePerDay;
        }

        // NEW: Get all loans with summary info - FIXED!
        public static List<LoanSummary> GetAllLoans(DateTime fromDate, DateTime toDate, string statusFilter = "Tất cả")
        {
            var list = new List<LoanSummary>();
            try
            {
                // Simplified query without complex CASE in GROUP BY
                string query = @"
                    WITH LoanSummaryCTE AS (
                        SELECT 
                            L.LoanId,
                            L.LoanCode,
                            R.ReaderCode,
                            R.FullName AS ReaderName,
                            E.FullName AS EmployeeName,
                            L.LoanDate,
                            COUNT(LD.LoanDetailId) AS TotalBooks,
                            SUM(CASE WHEN LD.ActualReturnDate IS NOT NULL THEN 1 ELSE 0 END) AS BooksReturned,
                            SUM(ISNULL(LD.FineAmount,0)) AS TotalFine,
                            MIN(CASE WHEN LD.ActualReturnDate IS NULL AND LD.ExpiredDate < GETDATE() THEN 1 ELSE 0 END) AS HasOverdue,
                            MIN(CASE WHEN LD.ActualReturnDate IS NULL THEN 1 ELSE 0 END) AS HasUnreturned
                        FROM Loan L
                        INNER JOIN Reader R ON L.ReaderId = R.ReaderId
                        INNER JOIN Employee E ON L.EmployeeId = E.EmployeeId
                        INNER JOIN LoanDetail LD ON L.LoanId = LD.LoanId
                        WHERE L.LoanDate BETWEEN @FromDate AND @ToDate
                        GROUP BY L.LoanId, L.LoanCode, R.ReaderCode, R.FullName, E.FullName, L.LoanDate
                    )
                    SELECT 
                        LoanId,
                        LoanCode,
                        ReaderCode,
                        ReaderName,
                        EmployeeName,
                        LoanDate,
                        TotalBooks,
                        BooksReturned,
                        TotalFine,
                        CASE 
                            WHEN TotalBooks = BooksReturned THEN N'Đã trả'
                            WHEN HasOverdue = 1 THEN N'Quá hạn'
                            ELSE N'Đang mượn'
                        END AS Status
                    FROM LoanSummaryCTE";

                // Add filter if needed
                if (statusFilter != "Tất cả")
                {
                    query += @"
                    WHERE CASE 
                        WHEN TotalBooks = BooksReturned THEN N'Đã trả'
                        WHEN HasOverdue = 1 THEN N'Quá hạn'
                        ELSE N'Đang mượn'
                    END = @StatusFilter";
                }

                query += " ORDER BY LoanDate DESC";

                var parameters = new List<SqlParameter>
                {
                    new SqlParameter("@FromDate", fromDate),
                    new SqlParameter("@ToDate", toDate)
                };

                if (statusFilter != "Tất cả")
                {
                    parameters.Add(new SqlParameter("@StatusFilter", statusFilter));
                }

                var dt = DatabaseHelper.ExecuteQuery(query, parameters.ToArray());
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new LoanSummary
                    {
                        LoanId = Convert.ToInt32(row["LoanId"]),
                        LoanCode = row["LoanCode"].ToString() ?? string.Empty,
                        ReaderCode = row["ReaderCode"].ToString() ?? string.Empty,
                        ReaderName = row["ReaderName"].ToString() ?? string.Empty,
                        EmployeeName = row["EmployeeName"].ToString() ?? string.Empty,
                        LoanDate = Convert.ToDateTime(row["LoanDate"]),
                        TotalBooks = Convert.ToInt32(row["TotalBooks"]),
                        BooksReturned = Convert.ToInt32(row["BooksReturned"]),
                        TotalFine = row["TotalFine"] == DBNull.Value ? 0 : Convert.ToDecimal(row["TotalFine"]),
                        Status = row["Status"].ToString() ?? string.Empty
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"GetAllLoans Error: {ex.Message}");
            }
            return list;
        }

        // NEW: Search loans - FIXED!
        public static List<LoanSummary> SearchLoans(string searchText, DateTime fromDate, DateTime toDate, string statusFilter = "Tất cả")
        {
            var list = new List<LoanSummary>();
            try
            {
                string query = @"
                    WITH LoanSummaryCTE AS (
                        SELECT 
                            L.LoanId,
                            L.LoanCode,
                            R.ReaderCode,
                            R.FullName AS ReaderName,
                            E.FullName AS EmployeeName,
                            L.LoanDate,
                            COUNT(LD.LoanDetailId) AS TotalBooks,
                            SUM(CASE WHEN LD.ActualReturnDate IS NOT NULL THEN 1 ELSE 0 END) AS BooksReturned,
                            SUM(ISNULL(LD.FineAmount,0)) AS TotalFine,
                            MIN(CASE WHEN LD.ActualReturnDate IS NULL AND LD.ExpiredDate < GETDATE() THEN 1 ELSE 0 END) AS HasOverdue
                        FROM Loan L
                        INNER JOIN Reader R ON L.ReaderId = R.ReaderId
                        INNER JOIN Employee E ON L.EmployeeId = E.EmployeeId
                        INNER JOIN LoanDetail LD ON L.LoanId = LD.LoanId
                        WHERE L.LoanDate BETWEEN @FromDate AND @ToDate
                          AND (L.LoanCode LIKE @Search 
                               OR R.ReaderCode LIKE @Search 
                               OR R.FullName LIKE @Search 
                               OR E.FullName LIKE @Search)
                        GROUP BY L.LoanId, L.LoanCode, R.ReaderCode, R.FullName, E.FullName, L.LoanDate
                    )
                    SELECT 
                        LoanId,
                        LoanCode,
                        ReaderCode,
                        ReaderName,
                        EmployeeName,
                        LoanDate,
                        TotalBooks,
                        BooksReturned,
                        TotalFine,
                        CASE 
                            WHEN TotalBooks = BooksReturned THEN N'Đã trả'
                            WHEN HasOverdue = 1 THEN N'Quá hạn'
                            ELSE N'Đang mượn'
                        END AS Status
                    FROM LoanSummaryCTE
                    ORDER BY LoanDate DESC";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@FromDate", fromDate),
                    new SqlParameter("@ToDate", toDate),
                    new SqlParameter("@Search", $"%{searchText}%")
                };

                var dt = DatabaseHelper.ExecuteQuery(query, parameters);
                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new LoanSummary
                    {
                        LoanId = Convert.ToInt32(row["LoanId"]),
                        LoanCode = row["LoanCode"].ToString() ?? string.Empty,
                        ReaderCode = row["ReaderCode"].ToString() ?? string.Empty,
                        ReaderName = row["ReaderName"].ToString() ?? string.Empty,
                        EmployeeName = row["EmployeeName"].ToString() ?? string.Empty,
                        LoanDate = Convert.ToDateTime(row["LoanDate"]),
                        TotalBooks = Convert.ToInt32(row["TotalBooks"]),
                        BooksReturned = Convert.ToInt32(row["BooksReturned"]),
                        TotalFine = row["TotalFine"] == DBNull.Value ? 0 : Convert.ToDecimal(row["TotalFine"]),
                        Status = row["Status"].ToString() ?? string.Empty
                    });
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SearchLoans Error: {ex.Message}");
            }
            return list;
        }

        // NEW: Get loan details by LoanId
        public static List<LoanDetail> GetLoanDetails(int loanId)
        {
            string query = @"
                SELECT 
                    LD.LoanDetailId,
                    LD.LoanId,
                    LD.CopyId,
                    BC.Barcode,
                    BT.Name AS BookTitleName,
                    LD.ExpiredDate,
                    LD.LoanConditionId,
                    LCond.ConditionName AS LoanConditionName,
                    LD.ReturnConditionId,
                    RCond.ConditionName AS ReturnConditionName,
                    LD.ActualReturnDate,
                    LD.FineAmount,
                    LD.Note
                FROM LoanDetail LD
                INNER JOIN BookCopy BC ON LD.CopyId = BC.CopyId
                INNER JOIN BookTitle BT ON BC.BookTitleId = BT.BookTitleId
                INNER JOIN BookCondition LCond ON LD.LoanConditionId = LCond.ConditionId
                LEFT JOIN BookCondition RCond ON LD.ReturnConditionId = RCond.ConditionId
                WHERE LD.LoanId = @LoanId
                ORDER BY LD.LoanDetailId";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@LoanId", loanId)
            };

            var dt = DatabaseHelper.ExecuteQuery(query, parameters);
            return LoanDetailDataTableToList(dt);
        }

        // Helper: Convert DataTable to dynamic list
        private static List<dynamic> ConvertDataTableToDynamicList(DataTable dt)
        {
            var list = new List<dynamic>();
            foreach (DataRow row in dt.Rows)
            {
                var expando = new System.Dynamic.ExpandoObject() as IDictionary<string, object>;
                foreach (DataColumn col in dt.Columns)
                {
                    expando[col.ColumnName] = row[col] == DBNull.Value ? null : row[col];
                }
                list.Add(expando);
            }
            return list;
        }

        // Helper method to safely convert DataTable to List - IMPROVED
        private static List<LoanDetail> LoanDetailDataTableToList(DataTable dt)
        {
            var list = new List<LoanDetail>();
            foreach (DataRow row in dt.Rows)
            {
                var detail = new LoanDetail
                {
                    LoanDetailId = Convert.ToInt32(row["LoanDetailId"]),
                    LoanId = Convert.ToInt32(row["LoanId"]),
                    CopyId = Convert.ToInt32(row["CopyId"]),
                    Barcode = row["Barcode"]?.ToString() ?? "",
                    BookTitleName = row["BookTitleName"]?.ToString() ?? "",
                    ExpiredDate = Convert.ToDateTime(row["ExpiredDate"]),
                    LoanConditionId = Convert.ToInt32(row["LoanConditionId"]),
                    LoanConditionName = row["LoanConditionName"]?.ToString() ?? "",
                    ActualReturnDate = row["ActualReturnDate"] == DBNull.Value ? null : Convert.ToDateTime(row["ActualReturnDate"]),
                    FineAmount = row["FineAmount"] == DBNull.Value ? 0 : Convert.ToDecimal(row["FineAmount"]),
                    Note = row["Note"]?.ToString() ?? ""
                };

                // Safely handle ReturnConditionId and ReturnConditionName (may not exist in all queries)
                if (dt.Columns.Contains("ReturnConditionId"))
                {
                    detail.ReturnConditionId = row["ReturnConditionId"] == DBNull.Value ? null : Convert.ToInt32(row["ReturnConditionId"]);
                }

                if (dt.Columns.Contains("ReturnConditionName"))
                {
                    detail.ReturnConditionName = row["ReturnConditionName"]?.ToString();
                }

                list.Add(detail);
            }
            return list;
        }
    }
}
