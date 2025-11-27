namespace LTTQ_QLTV.Models
{
    public class Loan
    {
        public int LoanId { get; set; }
        public string LoanCode { get; set; } = string.Empty;
        public int ReaderId { get; set; }
        public string? ReaderName { get; set; }
        public int EmployeeId { get; set; }
        public string? EmployeeName { get; set; }
        public DateTime LoanDate { get; set; }
        public string? Note { get; set; }
    }

    public class LoanDetail
    {
        public int LoanDetailId { get; set; }
        public int LoanId { get; set; }
        public int CopyId { get; set; }
        public string? Barcode { get; set; }
        public string? BookTitleName { get; set; }
        public DateTime ExpiredDate { get; set; }
        public int LoanConditionId { get; set; }
        public string? LoanConditionName { get; set; }
        public int? ReturnConditionId { get; set; }
        public string? ReturnConditionName { get; set; }
        public DateTime? ActualReturnDate { get; set; }
        public decimal FineAmount { get; set; }
        public string? Note { get; set; }
    }

    // NEW: Strongly typed summary model for DataGridView binding
    public class LoanSummary
    {
        public int LoanId { get; set; }
        public string LoanCode { get; set; } = string.Empty;
        public string ReaderCode { get; set; } = string.Empty;
        public string ReaderName { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public DateTime LoanDate { get; set; }
        public int TotalBooks { get; set; }
        public int BooksReturned { get; set; }
        public decimal TotalFine { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}
