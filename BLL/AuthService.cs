using System.Data;
using System.Data.SqlClient;
using System.Security.Cryptography;
using System.Text;
using LTTQ_QLTV.DAL;
using LTTQ_QLTV.Models;

namespace LTTQ_QLTV.BLL
{
    public class AuthService
    {
        // Dùng Encoding.Unicode (UTF-16 LE) để khớp cách SQL Server xử lý NVARCHAR khi HASHBYTES('SHA2_512', @Password + @Salt)
        private static byte[] HashPasswordWithSalt(string password, string salt)
        {
            using (var sha512 = SHA512.Create())
            {
                var combinedText = password + salt; // Giống phép nối NVARCHAR
                var bytes = Encoding.Unicode.GetBytes(combinedText); // NVARCHAR -> UTF-16 LE
                return sha512.ComputeHash(bytes);
            }
        }

        public static (bool success, string message, Account? account, Employee? employee, Reader? reader) Login(string username, string password)
        {
            try
            {
                string query = @"
                    SELECT a.AccountId, a.Username, a.PasswordHash, 
                           CAST(a.PasswordSalt AS NVARCHAR(36)) AS PasswordSaltStr,
                           a.EmployeeId, a.ReaderId,
                           e.FullName as EmployeeName, e.RoleId,
                           r.FullName as ReaderName
                    FROM Account a
                    LEFT JOIN Employee e ON a.EmployeeId = e.EmployeeId
                    LEFT JOIN Reader r ON a.ReaderId = r.ReaderId
                    WHERE a.Username = @Username";

                var parameters = new SqlParameter[] { new SqlParameter("@Username", username) };
                var dt = DatabaseHelper.ExecuteQuery(query, parameters);

                if (dt.Rows.Count == 0)
                    return (false, "Tên đăng nhập không tồn tại!", null, null, null);

                var row = dt.Rows[0];
                var saltStr = row["PasswordSaltStr"].ToString() ?? string.Empty;
                var storedHash = (byte[])row["PasswordHash"];

                var computedHash = HashPasswordWithSalt(password, saltStr);

                if (!computedHash.SequenceEqual(storedHash))
                    return (false, "Mật khẩu không chính xác!", null, null, null);

                var account = new Account
                {
                    AccountId = Convert.ToInt32(row["AccountId"]),
                    Username = row["Username"].ToString() ?? string.Empty,
                    EmployeeId = row["EmployeeId"] == DBNull.Value ? null : Convert.ToInt32(row["EmployeeId"]),
                    ReaderId = row["ReaderId"] == DBNull.Value ? null : Convert.ToInt32(row["ReaderId"])
                };

                Employee? employee = null;
                Reader? reader = null;
                if (account.EmployeeId.HasValue) employee = EmployeeService.GetById(account.EmployeeId.Value);
                else if (account.ReaderId.HasValue) reader = ReaderService.GetById(account.ReaderId.Value);

                return (true, "Đăng nhập thành công!", account, employee, reader);
            }
            catch (Exception ex)
            {
                return (false, $"Lỗi: {ex.Message}", null, null, null);
            }
        }

        public static bool CreateAccount(string username, string password, int? employeeId, int? readerId)
        {
            try
            {
                var newSalt = Guid.NewGuid();
                var newSaltStr = newSalt.ToString();
                var passwordHash = HashPasswordWithSalt(password, newSaltStr);

                string query = @"
                    INSERT INTO Account (Username, PasswordHash, PasswordSalt, EmployeeId, ReaderId)
                    VALUES (@Username, @PasswordHash, @Salt, @EmployeeId, @ReaderId)";

                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Username", username),
                    new SqlParameter("@PasswordHash", passwordHash),
                    new SqlParameter("@Salt", newSalt),
                    new SqlParameter("@EmployeeId", (object?)employeeId ?? DBNull.Value),
                    new SqlParameter("@ReaderId", (object?)readerId ?? DBNull.Value)
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }
    }
}
