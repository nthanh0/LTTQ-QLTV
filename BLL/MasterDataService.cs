using System.Data;
using System.Data.SqlClient;
using LTTQ_QLTV.DAL;
using LTTQ_QLTV.Models;

namespace LTTQ_QLTV.BLL
{
    public class MasterDataService
    {
        // ==================== CATEGORY ====================
        public static List<Category> GetAllCategories()
        {
            string query = "SELECT * FROM Category ORDER BY CategoryName";
            var dt = DatabaseHelper.ExecuteQuery(query);
            var list = new List<Category>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Category
                {
                    CategoryId = Convert.ToInt32(row["CategoryId"]),
                    CategoryCode = row["CategoryCode"].ToString() ?? "",
                    CategoryName = row["CategoryName"].ToString() ?? ""
                });
            }
            return list;
        }

        public static bool InsertCategory(Category category)
        {
            try
            {
                string query = "INSERT INTO Category (CategoryCode, CategoryName) VALUES (@Code, @Name)";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Code", category.CategoryCode),
                    new SqlParameter("@Name", category.CategoryName)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        public static bool UpdateCategory(Category category)
        {
            try
            {
                string query = "UPDATE Category SET CategoryCode = @Code, CategoryName = @Name WHERE CategoryId = @Id";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", category.CategoryId),
                    new SqlParameter("@Code", category.CategoryCode),
                    new SqlParameter("@Name", category.CategoryName)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        public static bool DeleteCategory(int categoryId)
        {
            try
            {
                string query = "DELETE FROM Category WHERE CategoryId = @Id";
                var parameters = new SqlParameter[] { new SqlParameter("@Id", categoryId) };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        // ==================== PUBLISHER ====================
        public static List<Publisher> GetAllPublishers()
        {
            string query = "SELECT * FROM Publisher ORDER BY PublisherName";
            var dt = DatabaseHelper.ExecuteQuery(query);
            var list = new List<Publisher>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Publisher
                {
                    PublisherId = Convert.ToInt32(row["PublisherId"]),
                    PublisherName = row["PublisherName"].ToString() ?? "",
                    Address = row["Address"].ToString(),
                    Email = row["Email"].ToString()
                });
            }
            return list;
        }

        public static bool InsertPublisher(Publisher publisher)
        {
            try
            {
                string query = "INSERT INTO Publisher (PublisherName, Address, Email) VALUES (@Name, @Address, @Email)";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Name", publisher.PublisherName),
                    new SqlParameter("@Address", (object?)publisher.Address ?? DBNull.Value),
                    new SqlParameter("@Email", (object?)publisher.Email ?? DBNull.Value)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        public static bool UpdatePublisher(Publisher publisher)
        {
            try
            {
                string query = "UPDATE Publisher SET PublisherName = @Name, Address = @Address, Email = @Email WHERE PublisherId = @Id";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", publisher.PublisherId),
                    new SqlParameter("@Name", publisher.PublisherName),
                    new SqlParameter("@Address", (object?)publisher.Address ?? DBNull.Value),
                    new SqlParameter("@Email", (object?)publisher.Email ?? DBNull.Value)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        public static bool DeletePublisher(int publisherId)
        {
            try
            {
                string query = "DELETE FROM Publisher WHERE PublisherId = @Id";
                var parameters = new SqlParameter[] { new SqlParameter("@Id", publisherId) };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        // ==================== AUTHOR ====================
        public static List<Author> GetAllAuthors()
        {
            string query = "SELECT * FROM Author ORDER BY AuthorName";
            var dt = DatabaseHelper.ExecuteQuery(query);
            var list = new List<Author>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Author
                {
                    AuthorId = Convert.ToInt32(row["AuthorId"]),
                    AuthorName = row["AuthorName"].ToString() ?? "",
                    Website = row["Website"].ToString(),
                    Note = row["Note"].ToString()
                });
            }
            return list;
        }

        public static bool InsertAuthor(Author author)
        {
            try
            {
                string query = "INSERT INTO Author (AuthorName, Website, Note) VALUES (@Name, @Website, @Note)";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Name", author.AuthorName),
                    new SqlParameter("@Website", (object?)author.Website ?? DBNull.Value),
                    new SqlParameter("@Note", (object?)author.Note ?? DBNull.Value)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        public static bool UpdateAuthor(Author author)
        {
            try
            {
                string query = "UPDATE Author SET AuthorName = @Name, Website = @Website, Note = @Note WHERE AuthorId = @Id";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", author.AuthorId),
                    new SqlParameter("@Name", author.AuthorName),
                    new SqlParameter("@Website", (object?)author.Website ?? DBNull.Value),
                    new SqlParameter("@Note", (object?)author.Note ?? DBNull.Value)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        public static bool DeleteAuthor(int authorId)
        {
            try
            {
                string query = "DELETE FROM Author WHERE AuthorId = @Id";
                var parameters = new SqlParameter[] { new SqlParameter("@Id", authorId) };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        // ==================== DEPARTMENT ====================
        public static List<Department> GetAllDepartments()
        {
            string query = "SELECT * FROM Department ORDER BY DepartmentName";
            var dt = DatabaseHelper.ExecuteQuery(query);
            var list = new List<Department>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Department
                {
                    DepartmentId = Convert.ToInt32(row["DepartmentId"]),
                    DepartmentName = row["DepartmentName"].ToString() ?? ""
                });
            }
            return list;
        }

        public static bool InsertDepartment(Department dept)
        {
            try
            {
                string query = "INSERT INTO Department (DepartmentName) VALUES (@Name)";
                var parameters = new SqlParameter[] { new SqlParameter("@Name", dept.DepartmentName) };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        public static bool UpdateDepartment(Department dept)
        {
            try
            {
                string query = "UPDATE Department SET DepartmentName = @Name WHERE DepartmentId = @Id";
                var parameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", dept.DepartmentId),
                    new SqlParameter("@Name", dept.DepartmentName)
                };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        public static bool DeleteDepartment(int departmentId)
        {
            try
            {
                string query = "DELETE FROM Department WHERE DepartmentId = @Id";
                var parameters = new SqlParameter[] { new SqlParameter("@Id", departmentId) };
                DatabaseHelper.ExecuteNonQuery(query, parameters);
                return true;
            }
            catch { return false; }
        }

        // ==================== OTHER LOOKUPS ====================
        public static List<Role> GetAllRoles()
        {
            string query = "SELECT * FROM Role ORDER BY RoleName";
            var dt = DatabaseHelper.ExecuteQuery(query);
            var list = new List<Role>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Role
                {
                    RoleId = Convert.ToInt32(row["RoleId"]),
                    RoleName = row["RoleName"].ToString() ?? ""
                });
            }
            return list;
        }

        public static List<BookCondition> GetAllBookConditions()
        {
            string query = "SELECT * FROM BookCondition ORDER BY ConditionId";
            var dt = DatabaseHelper.ExecuteQuery(query);
            var list = new List<BookCondition>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BookCondition
                {
                    ConditionId = Convert.ToInt32(row["ConditionId"]),
                    ConditionName = row["ConditionName"].ToString() ?? ""
                });
            }
            return list;
        }

        public static List<BookStatus> GetAllBookStatuses()
        {
            string query = "SELECT * FROM BookStatus ORDER BY StatusId";
            var dt = DatabaseHelper.ExecuteQuery(query);
            var list = new List<BookStatus>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new BookStatus
                {
                    StatusId = Convert.ToInt32(row["StatusId"]),
                    StatusName = row["StatusName"].ToString() ?? ""
                });
            }
            return list;
        }

        public static List<ReaderType> GetAllReaderTypes()
        {
            string query = "SELECT * FROM ReaderType ORDER BY TypeName";
            var dt = DatabaseHelper.ExecuteQuery(query);
            var list = new List<ReaderType>();
            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ReaderType
                {
                    ReaderTypeId = Convert.ToInt32(row["ReaderTypeId"]),
                    TypeName = row["TypeName"].ToString() ?? ""
                });
            }
            return list;
        }
    }
}
