using System.Data;
using System.Data.SqlClient;
using LTTQ_QLTV.DAL;
using LTTQ_QLTV.Models;

namespace LTTQ_QLTV.BLL
{
    public class ReaderService
    {
        public static Reader? GetById(int readerId)
        {
            string query = @"SELECT * FROM V_ReaderDetails WHERE ReaderId = @ReaderId";
            var parameters = new SqlParameter[] { new SqlParameter("@ReaderId", readerId) };
            var dt = DatabaseHelper.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                return new Reader
                {
                    ReaderId = Convert.ToInt32(row["ReaderId"]),
                    ReaderCode = row["ReaderCode"].ToString() ?? "",
                    FullName = row["FullName"].ToString() ?? "",
                    Gender = row["GenderText"].ToString() == "Nam",
                    DateOfBirth = row["DateOfBirth"] == DBNull.Value ? null : Convert.ToDateTime(row["DateOfBirth"]),
                    NationalId = row["NationalId"].ToString(),
                    ReaderTypeName = row["ReaderType"].ToString(),
                    Email = row["Email"].ToString(),
                    Telephone = row["Telephone"].ToString(),
                    DepartmentName = row["DepartmentName"].ToString(),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                };
            }
            return null;
        }

        public static List<Reader> GetAll()
        {
            string query = "SELECT * FROM V_ReaderDetails ORDER BY FullName";
            var dt = DatabaseHelper.ExecuteQuery(query);
            return DataTableToList(dt);
        }

        public static List<Reader> Search(string keyword)
        {
            string query = @"
                SELECT * FROM V_ReaderDetails 
                WHERE FullName LIKE @Keyword 
                   OR ReaderCode LIKE @Keyword 
                   OR NationalId LIKE @Keyword
                   OR Email LIKE @Keyword
                ORDER BY FullName";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Keyword", $"%{keyword}%")
            };

            var dt = DatabaseHelper.ExecuteQuery(query, parameters);
            return DataTableToList(dt);
        }

        public static bool Insert(Reader reader)
        {
            try
            {
                string query = @"
                    INSERT INTO Reader (FullName, Gender, DateOfBirth, NationalId, ReaderTypeId, 
                                       Email, Telephone, Address, DepartmentId, IsActive)
                    VALUES (@FullName, @Gender, @DateOfBirth, @NationalId, @ReaderTypeId,
                           @Email, @Telephone, @Address, @DepartmentId, @IsActive)";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@FullName", reader.FullName),
                    new SqlParameter("@Gender", (object?)reader.Gender ?? DBNull.Value),
                    new SqlParameter("@DateOfBirth", (object?)reader.DateOfBirth ?? DBNull.Value),
                    new SqlParameter("@NationalId", (object?)reader.NationalId ?? DBNull.Value),
                    new SqlParameter("@ReaderTypeId", (object?)reader.ReaderTypeId ?? DBNull.Value),
                    new SqlParameter("@Email", (object?)reader.Email ?? DBNull.Value),
                    new SqlParameter("@Telephone", (object?)reader.Telephone ?? DBNull.Value),
                    new SqlParameter("@Address", (object?)reader.Address ?? DBNull.Value),
                    new SqlParameter("@DepartmentId", (object?)reader.DepartmentId ?? DBNull.Value),
                    new SqlParameter("@IsActive", reader.IsActive)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool Update(Reader reader)
        {
            try
            {
                string query = @"
                    UPDATE Reader 
                    SET FullName = @FullName,
                        Gender = @Gender,
                        DateOfBirth = @DateOfBirth,
                        NationalId = @NationalId,
                        ReaderTypeId = @ReaderTypeId,
                        Email = @Email,
                        Telephone = @Telephone,
                        Address = @Address,
                        DepartmentId = @DepartmentId,
                        IsActive = @IsActive
                    WHERE ReaderId = @ReaderId";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@ReaderId", reader.ReaderId),
                    new SqlParameter("@FullName", reader.FullName),
                    new SqlParameter("@Gender", (object?)reader.Gender ?? DBNull.Value),
                    new SqlParameter("@DateOfBirth", (object?)reader.DateOfBirth ?? DBNull.Value),
                    new SqlParameter("@NationalId", (object?)reader.NationalId ?? DBNull.Value),
                    new SqlParameter("@ReaderTypeId", (object?)reader.ReaderTypeId ?? DBNull.Value),
                    new SqlParameter("@Email", (object?)reader.Email ?? DBNull.Value),
                    new SqlParameter("@Telephone", (object?)reader.Telephone ?? DBNull.Value),
                    new SqlParameter("@Address", (object?)reader.Address ?? DBNull.Value),
                    new SqlParameter("@DepartmentId", (object?)reader.DepartmentId ?? DBNull.Value),
                    new SqlParameter("@IsActive", reader.IsActive)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }

        public static bool Delete(int readerId)
        {
            try
            {
                string query = "DELETE FROM Reader WHERE ReaderId = @ReaderId";
                var parameters = new SqlParameter[] { new SqlParameter("@ReaderId", readerId) };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static List<Reader> DataTableToList(DataTable dt)
        {
            var list = new List<Reader>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Reader
                {
                    ReaderId = Convert.ToInt32(row["ReaderId"]),
                    ReaderCode = row["ReaderCode"].ToString() ?? "",
                    FullName = row["FullName"].ToString() ?? "",
                    Gender = row["GenderText"].ToString() == "Nam",
                    DateOfBirth = row["DateOfBirth"] == DBNull.Value ? null : Convert.ToDateTime(row["DateOfBirth"]),
                    NationalId = row["NationalId"].ToString(),
                    ReaderTypeName = row["ReaderType"].ToString(),
                    Email = row["Email"].ToString(),
                    Telephone = row["Telephone"].ToString(),
                    DepartmentName = row["DepartmentName"].ToString(),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                });
            }
            return list;
        }
    }
}
