namespace LTTQ_QLTV.Models
{
    public class BookCopy
    {
        public int CopyId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public int BookTitleId { get; set; }
        public string? BookTitleName { get; set; }
        public string? CategoryName { get; set; } // Thêm để hiển thị thể loại
        public string? Position { get; set; }
        public int BookStatusId { get; set; }
        public string? StatusName { get; set; }
        public int BookConditionId { get; set; }
        public string? ConditionName { get; set; }
        public DateTime AcquiredDate { get; set; }
        
        // Alias cho compatibility với View (deprecated)
        public string? CurrentStatus 
        { 
            get => StatusName; 
            set => StatusName = value; 
        }
        
        public string? CurrentCondition 
        { 
            get => ConditionName; 
            set => ConditionName = value; 
        }
    }
}
