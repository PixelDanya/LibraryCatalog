using System.Collections.Generic;
using System.Linq;
using LibraryCatalog.Models;
using LibraryCatalog.Modules;

namespace LibraryCatalog.Data
{
    public class LibraryController
    {
        private readonly LocalStorage _store;
        private readonly AudioModule _audio;

        public User CurrentUser { get; private set; }

        public LibraryController(LocalStorage store, AudioModule audio)
        {
            _store = store;
            _audio = audio;
            _store.LoadAll();
        }

        public User Authenticate(string login, string pass)
        {
            var user = _store.Users.FirstOrDefault(u =>
                u.Login.Equals(login, System.StringComparison.OrdinalIgnoreCase)
                && u.Password == pass);

            if (user == null || user.IsBlocked)
            {
                _audio.PlayError();
                return null;
            }

            CurrentUser = user;
            _audio.PlayBeep();
            return user;
        }

        public bool RegisterReader(string login, string pass)
        {
            if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
            {
                _audio.PlayError();
                return false;
            }
            if (_store.Users.Any(u => u.Login.Equals(login, System.StringComparison.OrdinalIgnoreCase)))
            {
                _audio.PlayError();
                return false;
            }

            var user = new User(_store.GetNextUserId(), login.Trim(), pass, "Reader");
            _store.Users.Add(user);
            _store.SaveAll();
            _audio.PlayConfirm();
            return true;
        }

        public bool HasDebts(int userId) =>
            _store.Records.Any(r => r.UserId == userId && r.Debt > 0);

        public decimal GetTotalDebt(int userId) =>
            _store.Records.Where(r => r.UserId == userId).Sum(r => r.Debt);

        public void CreateRequest(int userId, int bookId)
        {
            var book = _store.Books.FirstOrDefault(b => b.Id == bookId);
            if (book == null || !book.Available) { _audio.PlayError(); return; }
            if (HasDebts(userId)) { _audio.PlayError(); return; }

            var req = new BookingRequest(_store.GetNextRequestId(), userId, bookId, false);
            _store.Requests.Add(req);
            _store.SaveAll();
            _audio.PlayConfirm();
        }

        public void ConfirmRequest(int requestId)
        {
            var req = _store.Requests.FirstOrDefault(r => r.Id == requestId);
            if (req == null || req.Approved) { _audio.PlayError(); return; }

            req.Approved = true;
            var book = _store.Books.FirstOrDefault(b => b.Id == req.BookId);
            if (book != null) book.Available = false;

            var record = new LoanRecord(_store.GetNextRecordId(), req.UserId, req.BookId, 0m);
            _store.Records.Add(record);
            _store.SaveAll();
            _audio.PlayConfirm();
        }

        public void AddBook(Book book)
        {
            book.Id = _store.GetNextBookId();
            _store.Books.Add(book);
            _store.SaveAll();
            _audio.PlayBeep();
        }

        public void RemoveBook(int bookId)
        {
            var book = _store.Books.FirstOrDefault(b => b.Id == bookId);
            if (book == null) { _audio.PlayError(); return; }
            _store.Books.Remove(book);
            _store.SaveAll();
            _audio.PlayBeep();
        }

        public List<Book> GetAllBooks() => _store.Books.ToList();

        public List<Book> FilterBooks(string query)
        {
            if (string.IsNullOrWhiteSpace(query)) return GetAllBooks();
            query = query.ToLowerInvariant();
            return _store.Books
                .Where(b => b.Title.ToLowerInvariant().Contains(query)
                         || b.Author.ToLowerInvariant().Contains(query))
                .ToList();
        }

        public Book GetBook(int id) => _store.Books.FirstOrDefault(b => b.Id == id);
        public List<BookingRequest> GetPendingRequests() => _store.Requests.Where(r => !r.Approved).ToList();
        public List<BookingRequest> GetAllRequests() => _store.Requests.ToList();
        public List<LoanRecord> GetRecordsForUser(int userId) => _store.Records.Where(r => r.UserId == userId).ToList();
        public List<LoanRecord> GetAllRecords() => _store.Records.ToList();
        public List<User> GetAllUsers() => _store.Users.ToList();

        public void ChangeRole(int userId, string newRole)
        {
            var u = _store.Users.FirstOrDefault(x => x.Id == userId);
            if (u == null) { _audio.PlayError(); return; }
            u.Role = newRole;
            _store.SaveAll();
            _audio.PlayBeep();
        }

        public void ToggleBlock(int userId)
        {
            var u = _store.Users.FirstOrDefault(x => x.Id == userId);
            if (u == null) { _audio.PlayError(); return; }
            u.IsBlocked = !u.IsBlocked;
            _store.SaveAll();
            _audio.PlayBeep();
        }

        public void Logout() => CurrentUser = null;

        public string GetUserLogin(int userId) =>
            _store.Users.FirstOrDefault(x => x.Id == userId)?.Login ?? "?";

        public string GetBookTitle(int bookId) =>
            _store.Books.FirstOrDefault(x => x.Id == bookId)?.Title ?? "?";
    }
}