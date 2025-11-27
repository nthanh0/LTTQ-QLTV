namespace LTTQ_QLTV.Models
{
    public class Category
    {
        public int CategoryId { get; set; }
        public string CategoryCode { get; set; } = string.Empty;
        public string CategoryName { get; set; } = string.Empty;
    }

    public class Publisher
    {
        public int PublisherId { get; set; }
        public string PublisherName { get; set; } = string.Empty;
        public string? Address { get; set; }
        public string? Email { get; set; }
    }

    public class Author
    {
        public int AuthorId { get; set; }
        public string AuthorName { get; set; } = string.Empty;
        public string? Website { get; set; }
        public string? Note { get; set; }
    }

    public class Department
    {
        public int DepartmentId { get; set; }
        public string DepartmentName { get; set; } = string.Empty;
    }

    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
    }

    public class BookCondition
    {
        public int ConditionId { get; set; }
        public string ConditionName { get; set; } = string.Empty;
    }

    public class BookStatus
    {
        public int StatusId { get; set; }
        public string StatusName { get; set; } = string.Empty;
    }

    public class ReaderType
    {
        public int ReaderTypeId { get; set; }
        public string TypeName { get; set; } = string.Empty;
    }
}
