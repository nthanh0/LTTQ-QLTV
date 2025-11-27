namespace LTTQ_QLTV.Models
{
    public class Reader
    {
        public int ReaderId { get; set; }
        public string ReaderCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public bool? Gender { get; set; }

        // Computed property for display
        public string GenderDisplay => Gender == true ? "Nam" : (Gender == false ? "Nữ" : "");

        public DateTime? DateOfBirth { get; set; }
        public string? NationalId { get; set; }
        public int? ReaderTypeId { get; set; }
        public string? ReaderTypeName { get; set; }
        public string? Email { get; set; }
        public string? Telephone { get; set; }
        public string? Address { get; set; }
        public int? DepartmentId { get; set; }
        public string? DepartmentName { get; set; }
        public bool IsActive { get; set; }
    }
}
