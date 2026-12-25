namespace LibraryCatalog.Models
{
    public class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public bool Available { get; set; }
        public string DocFile { get; set; }

        public Book()
        {
            Title = string.Empty;
            Author = string.Empty;
            Available = true;
            DocFile = string.Empty;
        }

        public Book(int id, string title, string author, bool available = true, string docFile = "")
        {
            Id = id;
            Title = title;
            Author = author;
            Available = available;
            DocFile = docFile;
        }
    }
}