namespace LTTQ_QLTV.Models
{
    public class Account
    {
        public int AccountId { get; set; }
        public string Username { get; set; } = string.Empty;
        public byte[]? PasswordHash { get; set; }
        public Guid PasswordSalt { get; set; }
        public int? EmployeeId { get; set; }
        public int? ReaderId { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
