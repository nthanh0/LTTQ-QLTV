namespace LTTQ_QLTV.Models
{
    public class BookTitle
    {
        public int BookTitleId { get; set; }
        public string BookCode { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public int? YearOfPublic { get; set; }
        public int? NumOfPage { get; set; }
        public decimal? Cost { get; set; }
        public int? CategoryId { get; set; }
        public string? CategoryName { get; set; }
        public int? PublisherId { get; set; }
        public string? PublisherName { get; set; }
        public string? ImageURL { get; set; }
    }
}
