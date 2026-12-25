namespace LibraryCatalog.Models
{
    public class BookingRequest
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int BookId { get; set; }
        public bool Approved { get; set; }

        public BookingRequest() { Approved = false; }

        public BookingRequest(int id, int userId, int bookId, bool approved = false)
        {
            Id = id;
            UserId = userId;
            BookId = bookId;
            Approved = approved;
        }
    }
}