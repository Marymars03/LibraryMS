namespace LibraryMS.Models
{
    public class BorrowRecord
    {
        public int Id { get; set; }
        public string UserId { get; set; } = "";
        public string UserEmail { get; set; } = "";
        public int BookId { get; set; }
        public Book Book { get; set; } = null!;
        public DateTime BorrowedAt { get; set; } = DateTime.Now;
        public DateTime DueAt { get; set; }
        public DateTime? ReturnedAt { get; set; }
        public bool IsReturned => ReturnedAt.HasValue;
    }
}