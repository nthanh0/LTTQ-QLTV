using System.Data;
using System.Data.SqlClient;
using LTTQ_QLTV.DAL;
using LTTQ_QLTV.Models;

namespace LTTQ_QLTV.BLL
{
    public class BookService
    {
        public static List<BookTitle> GetAllBookTitles()
        {
            string query = "SELECT * FROM V_BookTitleDetails ORDER BY BookName";
            var dt = DatabaseHelper.ExecuteQuery(query);
            return BookTitleDataTableToList(dt);
        }

        public static List<BookTitle> SearchBookTitles(string keyword)
        {
            string query = @"
                SELECT * FROM V_BookTitleDetails 
                WHERE BookName LIKE @Keyword 
                   OR BookCode LIKE @Keyword 
                   OR CategoryName LIKE @Keyword
                ORDER BY BookName";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Keyword", $"%{keyword}%")
            };

            var dt = DatabaseHelper.ExecuteQuery(query, parameters);
            return BookTitleDataTableToList(dt);
        }

        public static BookTitle? GetBookTitleById(int bookTitleId)
        {
            string query = "SELECT * FROM V_BookTitleDetails WHERE BookTitleId = @BookTitleId";
            var parameters = new SqlParameter[] { new SqlParameter("@BookTitleId", bookTitleId) };
            var dt = DatabaseHelper.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                return BookTitleDataTableToList(dt)[0];
            }
            return null;
        }

        public static List<BookCopy> GetBookCopiesByTitleId(int bookTitleId)
        {
            string query = @"
                SELECT BC.CopyId, BC.Barcode, BC.BookTitleId, BT.Name AS BookTitleName, 
                       BC.Position, BC.BookStatusId, BS.StatusName, 
                       BC.BookConditionId, BCond.ConditionName, BC.AcquiredDate,
                       C.CategoryName
                FROM BookCopy BC
                INNER JOIN BookTitle BT ON BC.BookTitleId = BT.BookTitleId
                LEFT JOIN Category C ON BT.CategoryId = C.CategoryId
                INNER JOIN BookStatus BS ON BC.BookStatusId = BS.StatusId
                INNER JOIN BookCondition BCond ON BC.BookConditionId = BCond.ConditionId
                WHERE BC.BookTitleId = @BookTitleId
                ORDER BY BC.Barcode";

            var parameters = new SqlParameter[] { new SqlParameter("@BookTitleId", bookTitleId) };
            var dt = DatabaseHelper.ExecuteQuery(query, parameters);
            return BookCopyDataTableToList(dt);
        }

        public static List<BookCopy> GetAllBookCopies()
        {
            // FIX: Join với bảng gốc để lấy đủ ID
            string query = @"
                SELECT BC.CopyId, BC.Barcode, BC.BookTitleId, BT.Name AS BookTitleName, 
                       BC.Position, BC.BookStatusId, BS.StatusName, 
                       BC.BookConditionId, BCond.ConditionName, BC.AcquiredDate,
                       C.CategoryName
                FROM BookCopy BC
                INNER JOIN BookTitle BT ON BC.BookTitleId = BT.BookTitleId
                LEFT JOIN Category C ON BT.CategoryId = C.CategoryId
                INNER JOIN BookStatus BS ON BC.BookStatusId = BS.StatusId
                INNER JOIN BookCondition BCond ON BC.BookConditionId = BCond.ConditionId
                ORDER BY BT.Name, BC.Barcode";
            var dt = DatabaseHelper.ExecuteQuery(query);
            return BookCopyDataTableToList(dt);
        }

        public static List<BookCopy> GetAvailableBookCopies()
        {
            string query = @"
                SELECT BC.CopyId, BC.Barcode, BC.BookTitleId, BT.Name AS BookTitleName, 
                       BC.Position, BC.BookStatusId, BS.StatusName, 
                       BC.BookConditionId, BCond.ConditionName, BC.AcquiredDate,
                       C.CategoryName
                FROM BookCopy BC
                INNER JOIN BookTitle BT ON BC.BookTitleId = BT.BookTitleId
                LEFT JOIN Category C ON BT.CategoryId = C.CategoryId
                INNER JOIN BookStatus BS ON BC.BookStatusId = BS.StatusId
                INNER JOIN BookCondition BCond ON BC.BookConditionId = BCond.ConditionId
                WHERE BS.StatusName = N'Sẵn sàng'
                ORDER BY BT.Name";
            var dt = DatabaseHelper.ExecuteQuery(query);
            return BookCopyDataTableToList(dt);
        }

        public static BookCopy? GetBookCopyByBarcode(string barcode)
        {
            string query = @"
                SELECT BC.CopyId, BC.Barcode, BC.BookTitleId, BT.Name AS BookTitleName, 
                       BC.Position, BC.BookStatusId, BS.StatusName, 
                       BC.BookConditionId, BCond.ConditionName, BC.AcquiredDate,
                       C.CategoryName
                FROM BookCopy BC
                INNER JOIN BookTitle BT ON BC.BookTitleId = BT.BookTitleId
                LEFT JOIN Category C ON BT.CategoryId = C.CategoryId
                INNER JOIN BookStatus BS ON BC.BookStatusId = BS.StatusId
                INNER JOIN BookCondition BCond ON BC.BookConditionId = BCond.ConditionId
                WHERE BC.Barcode = @Barcode";
            var parameters = new SqlParameter[] { new SqlParameter("@Barcode", barcode) };
            var dt = DatabaseHelper.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                return BookCopyDataTableToList(dt)[0];
            }
            return null;
        }

        public static bool InsertBookTitle(BookTitle book)
        {
            try
            {
                string query = @"
                    INSERT INTO BookTitle (Name, YearOfPublic, NumOfPage, Cost, CategoryId, PublisherId, ImageURL)
                    VALUES (@Name, @YearOfPublic, @NumOfPage, @Cost, @CategoryId, @PublisherId, @ImageURL)";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Name", book.Name),
                    new SqlParameter("@YearOfPublic", (object?)book.YearOfPublic ?? DBNull.Value),
                    new SqlParameter("@NumOfPage", (object?)book.NumOfPage ?? DBNull.Value),
                    new SqlParameter("@Cost", (object?)book.Cost ?? DBNull.Value),
                    new SqlParameter("@CategoryId", (object?)book.CategoryId ?? DBNull.Value),
                    new SqlParameter("@PublisherId", (object?)book.PublisherId ?? DBNull.Value),
                    new SqlParameter("@ImageURL", (object?)book.ImageURL ?? DBNull.Value)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool UpdateBookTitle(BookTitle book)
        {
            try
            {
                string query = @"
                    UPDATE BookTitle 
                    SET Name = @Name,
                        YearOfPublic = @YearOfPublic,
                        NumOfPage = @NumOfPage,
                        Cost = @Cost,
                        CategoryId = @CategoryId,
                        PublisherId = @PublisherId,
                        ImageURL = @ImageURL
                    WHERE BookTitleId = @BookTitleId";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@BookTitleId", book.BookTitleId),
                    new SqlParameter("@Name", book.Name),
                    new SqlParameter("@YearOfPublic", (object?)book.YearOfPublic ?? DBNull.Value),
                    new SqlParameter("@NumOfPage", (object?)book.NumOfPage ?? DBNull.Value),
                    new SqlParameter("@Cost", (object?)book.Cost ?? DBNull.Value),
                    new SqlParameter("@CategoryId", (object?)book.CategoryId ?? DBNull.Value),
                    new SqlParameter("@PublisherId", (object?)book.PublisherId ?? DBNull.Value),
                    new SqlParameter("@ImageURL", (object?)book.ImageURL ?? DBNull.Value)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool InsertBookCopy(BookCopy copy)
        {
            try
            {
                string query = @"
                    INSERT INTO BookCopy (Barcode, BookTitleId, Position, BookStatusId, BookConditionId, AcquiredDate)
                    VALUES (@Barcode, @BookTitleId, @Position, @BookStatusId, @BookConditionId, @AcquiredDate)";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Barcode", copy.Barcode),
                    new SqlParameter("@BookTitleId", copy.BookTitleId),
                    new SqlParameter("@Position", (object?)copy.Position ?? DBNull.Value),
                    new SqlParameter("@BookStatusId", copy.BookStatusId),
                    new SqlParameter("@BookConditionId", copy.BookConditionId),
                    new SqlParameter("@AcquiredDate", copy.AcquiredDate)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool UpdateBookCopy(BookCopy copy)
        {
            try
            {
                string query = @"
                    UPDATE BookCopy 
                    SET Barcode = @Barcode,
                        BookTitleId = @BookTitleId,
                        Position = @Position,
                        BookStatusId = @BookStatusId,
                        BookConditionId = @BookConditionId,
                        AcquiredDate = @AcquiredDate
                    WHERE CopyId = @CopyId";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@CopyId", copy.CopyId),
                    new SqlParameter("@Barcode", copy.Barcode),
                    new SqlParameter("@BookTitleId", copy.BookTitleId),
                    new SqlParameter("@Position", (object?)copy.Position ?? DBNull.Value),
                    new SqlParameter("@BookStatusId", copy.BookStatusId),
                    new SqlParameter("@BookConditionId", copy.BookConditionId),
                    new SqlParameter("@AcquiredDate", copy.AcquiredDate)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static List<BookTitle> BookTitleDataTableToList(DataTable dt)
        {
            var list = new List<BookTitle>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BookTitle
                {
                    BookTitleId = Convert.ToInt32(row["BookTitleId"]),
                    BookCode = row["BookCode"].ToString() ?? "",
                    Name = row["BookName"].ToString() ?? "",
                    YearOfPublic = row["YearOfPublic"] == DBNull.Value ? null : Convert.ToInt32(row["YearOfPublic"]),
                    NumOfPage = row["NumOfPage"] == DBNull.Value ? null : Convert.ToInt32(row["NumOfPage"]),
                    Cost = row["Cost"] == DBNull.Value ? null : Convert.ToDecimal(row["Cost"]),
                    CategoryName = row["CategoryName"].ToString(),
                    PublisherName = row["PublisherName"].ToString(),
                    ImageURL = row["ImageURL"].ToString()
                });
            }
            return list;
        }

        private static List<BookCopy> BookCopyDataTableToList(DataTable dt)
        {
            var list = new List<BookCopy>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BookCopy
                {
                    CopyId = Convert.ToInt32(row["CopyId"]),
                    Barcode = row["Barcode"].ToString() ?? "",
                    BookTitleId = Convert.ToInt32(row["BookTitleId"]),
                    BookTitleName = row["BookTitleName"]?.ToString(),
                    Position = row["Position"]?.ToString(),
                    BookStatusId = Convert.ToInt32(row["BookStatusId"]),
                    StatusName = row["StatusName"]?.ToString(),
                    BookConditionId = Convert.ToInt32(row["BookConditionId"]),
                    ConditionName = row["ConditionName"]?.ToString(),
                    AcquiredDate = Convert.ToDateTime(row["AcquiredDate"]),
                    CategoryName = row.Table.Columns.Contains("CategoryName") ? row["CategoryName"]?.ToString() : null
                });
            }
            return list;
        }
    }
}
