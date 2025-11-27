using System.Data;
using System.Data.SqlClient;
using LTTQ_QLTV.DAL;
using LTTQ_QLTV.Models;

namespace LTTQ_QLTV.BLL
{
    public class EmployeeService
    {
        public static Employee? GetById(int employeeId)
        {
            string query = @"
                SELECT e.*, r.RoleName 
                FROM Employee e
                LEFT JOIN Role r ON e.RoleId = r.RoleId
                WHERE e.EmployeeId = @EmployeeId";

            var parameters = new SqlParameter[] { new SqlParameter("@EmployeeId", employeeId) };
            var dt = DatabaseHelper.ExecuteQuery(query, parameters);

            if (dt.Rows.Count > 0)
            {
                var row = dt.Rows[0];
                return new Employee
                {
                    EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                    EmployeeCode = row["EmployeeCode"].ToString() ?? "",
                    FullName = row["FullName"].ToString() ?? "",
                    Gender = row["Gender"] == DBNull.Value ? null : Convert.ToBoolean(row["Gender"]),
                    DateOfBirth = row["DateOfBirth"] == DBNull.Value ? null : Convert.ToDateTime(row["DateOfBirth"]),
                    Email = row["Email"].ToString(),
                    Telephone = row["Telephone"].ToString(),
                    RoleId = row["RoleId"] == DBNull.Value ? null : Convert.ToInt32(row["RoleId"]),
                    RoleName = row["RoleName"].ToString(),
                    StartDate = Convert.ToDateTime(row["StartDate"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                };
            }
            return null;
        }

        public static List<Employee> GetAll()
        {
            string query = @"
                SELECT e.*, r.RoleName 
                FROM Employee e
                LEFT JOIN Role r ON e.RoleId = r.RoleId
                ORDER BY e.FullName";

            var dt = DatabaseHelper.ExecuteQuery(query);
            return DataTableToList(dt);
        }

        public static List<Employee> Search(string keyword)
        {
            string query = @"
                SELECT e.*, r.RoleName 
                FROM Employee e
                LEFT JOIN Role r ON e.RoleId = r.RoleId
                WHERE e.FullName LIKE @Keyword 
                   OR e.EmployeeCode LIKE @Keyword 
                   OR e.Email LIKE @Keyword
                ORDER BY e.FullName";

            var parameters = new SqlParameter[]
            {
                new SqlParameter("@Keyword", $"%{keyword}%")
            };

            var dt = DatabaseHelper.ExecuteQuery(query, parameters);
            return DataTableToList(dt);
        }

        private static List<Employee> DataTableToList(DataTable dt)
        {
            var list = new List<Employee>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Employee
                {
                    EmployeeId = Convert.ToInt32(row["EmployeeId"]),
                    EmployeeCode = row["EmployeeCode"].ToString() ?? "",
                    FullName = row["FullName"].ToString() ?? "",
                    Gender = row["Gender"] == DBNull.Value ? null : Convert.ToBoolean(row["Gender"]),
                    DateOfBirth = row["DateOfBirth"] == DBNull.Value ? null : Convert.ToDateTime(row["DateOfBirth"]),
                    Email = row["Email"].ToString(),
                    Telephone = row["Telephone"].ToString(),
                    RoleId = row["RoleId"] == DBNull.Value ? null : Convert.ToInt32(row["RoleId"]),
                    RoleName = row["RoleName"].ToString(),
                    StartDate = Convert.ToDateTime(row["StartDate"]),
                    IsActive = Convert.ToBoolean(row["IsActive"])
                });
            }
            return list;
        }
    }
}
