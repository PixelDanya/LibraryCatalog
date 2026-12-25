namespace LibraryCatalog.Models
{
    public class LoanRecord
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int BookId { get; set; }
        public decimal Debt { get; set; }

        public LoanRecord() { Debt = 0m; }

        public LoanRecord(int id, int userId, int bookId, decimal debt = 0m)
        {
            Id = id;
            UserId = userId;
            BookId = bookId;
            Debt = debt;
        }
    }
}