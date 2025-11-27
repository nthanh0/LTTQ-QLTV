namespace LTTQ_QLTV.Models
{
    public class Employee
    {
        public int EmployeeId { get; set; }
        public string EmployeeCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool? Gender { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Email { get; set; }
        public string? Telephone { get; set; }
        public int? RoleId { get; set; }
        public string? RoleName { get; set; }
        public DateTime StartDate { get; set; }
        public bool IsActive { get; set; }
    }
}
