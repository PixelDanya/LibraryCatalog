using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using LibraryCatalog.Models;

namespace LibraryCatalog.Data
{
    public class LocalStorage
    {
        public string DataDir { get; private set; }
        public List<User> Users { get; private set; }
        public List<Book> Books { get; private set; }
        public List<BookingRequest> Requests { get; private set; }
        public List<LoanRecord> Records { get; private set; }

        private int _nextUserId = 1;
        private int _nextBookId = 1;
        private int _nextRequestId = 1;
        private int _nextRecordId = 1;

        public LocalStorage()
        {
            DataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
            if (!Directory.Exists(DataDir))
                Directory.CreateDirectory(DataDir);

            Users = new List<User>();
            Books = new List<Book>();
            Requests = new List<BookingRequest>();
            Records = new List<LoanRecord>();
        }

        public void LoadAll()
        {
            Users = LoadUsers();
            Books = LoadBooks();
            Requests = LoadRequests();
            Records = LoadRecords();

            if (Users.Count > 0) _nextUserId = Users.Max(u => u.Id) + 1;
            if (Books.Count > 0) _nextBookId = Books.Max(b => b.Id) + 1;
            if (Requests.Count > 0) _nextRequestId = Requests.Max(r => r.Id) + 1;
            if (Records.Count > 0) _nextRecordId = Records.Max(r => r.Id) + 1;

            if (Users.Count == 0) SeedUsers();
            if (Books.Count == 0) SeedBooks();
        }

        public void SaveAll()
        {
            SaveUsers();
            SaveBooks();
            SaveRequests();
            SaveRecords();
        }

        public int GetNextUserId() => _nextUserId++;
        public int GetNextBookId() => _nextBookId++;
        public int GetNextRequestId() => _nextRequestId++;
        public int GetNextRecordId() => _nextRecordId++;

        private void SeedUsers()
        {
            Users.Add(new User(GetNextUserId(), "admin", "admin", "Admin"));
            Users.Add(new User(GetNextUserId(), "librarian", "lib", "Librarian"));
            Users.Add(new User(GetNextUserId(), "reader", "123", "Reader"));
            Users.Add(new User(GetNextUserId(), "ivanov", "pass", "Reader"));
            SaveUsers();
        }

        private void SeedBooks()
        {
            Books.Add(new Book(GetNextBookId(), "Евгений Онегин", "А.С. Пушкин", true, "onegin.txt"));
            Books.Add(new Book(GetNextBookId(), "Война и мир", "Л.Н. Толстой", true, "warpeace.txt"));
            Books.Add(new Book(GetNextBookId(), "Мастер и Маргарита", "М.А. Булгаков", true, "master.txt"));
            Books.Add(new Book(GetNextBookId(), "Преступление и наказание", "Ф.М. Достоевский", false, "crime.txt"));
            Books.Add(new Book(GetNextBookId(), "Отцы и дети", "И.С. Тургенев", true, "fathers.txt"));
            Books.Add(new Book(GetNextBookId(), "Герой нашего времени", "М.Ю. Лермонтов", true, "hero.txt"));
            Books.Add(new Book(GetNextBookId(), "Анна Каренина", "Л.Н. Толстой", true, "anna.txt"));
            Books.Add(new Book(GetNextBookId(), "Мёртвые души", "Н.В. Гоголь", true, "souls.txt"));
            SaveBooks();
        }

        private List<User> LoadUsers()
        {
            var list = new List<User>();
            string path = Path.Combine(DataDir, "users.csv");
            if (!File.Exists(path)) return list;
            foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                if (p.Length < 5) continue;
                list.Add(new User(int.Parse(p[0]), p[1], p[2], p[3], p[4] == "1"));
            }
            return list;
        }

        private void SaveUsers()
        {
            var sb = new StringBuilder();
            foreach (var u in Users)
                sb.AppendLine($"{u.Id};{u.Login};{u.Password};{u.Role};{(u.IsBlocked ? 1 : 0)}");
            File.WriteAllText(Path.Combine(DataDir, "users.csv"), sb.ToString(), Encoding.UTF8);
        }

        private List<Book> LoadBooks()
        {
            var list = new List<Book>();
            string path = Path.Combine(DataDir, "books.csv");
            if (!File.Exists(path)) return list;
            foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                if (p.Length < 5) continue;
                list.Add(new Book(int.Parse(p[0]), p[1], p[2], p[3] == "1", p[4]));
            }
            return list;
        }

        private void SaveBooks()
        {
            var sb = new StringBuilder();
            foreach (var b in Books)
                sb.AppendLine($"{b.Id};{b.Title};{b.Author};{(b.Available ? 1 : 0)};{b.DocFile}");
            File.WriteAllText(Path.Combine(DataDir, "books.csv"), sb.ToString(), Encoding.UTF8);
        }

        private List<BookingRequest> LoadRequests()
        {
            var list = new List<BookingRequest>();
            string path = Path.Combine(DataDir, "requests.csv");
            if (!File.Exists(path)) return list;
            foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                if (p.Length < 4) continue;
                list.Add(new BookingRequest(int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2]), p[3] == "1"));
            }
            return list;
        }

        private void SaveRequests()
        {
            var sb = new StringBuilder();
            foreach (var r in Requests)
                sb.AppendLine($"{r.Id};{r.UserId};{r.BookId};{(r.Approved ? 1 : 0)}");
            File.WriteAllText(Path.Combine(DataDir, "requests.csv"), sb.ToString(), Encoding.UTF8);
        }

        private List<LoanRecord> LoadRecords()
        {
            var list = new List<LoanRecord>();
            string path = Path.Combine(DataDir, "records.csv");
            if (!File.Exists(path)) return list;
            foreach (var line in File.ReadAllLines(path, Encoding.UTF8))
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var p = line.Split(';');
                if (p.Length < 4) continue;
                list.Add(new LoanRecord(int.Parse(p[0]), int.Parse(p[1]), int.Parse(p[2]),
                    decimal.Parse(p[3], System.Globalization.CultureInfo.InvariantCulture)));
            }
            return list;
        }

        private void SaveRecords()
        {
            var sb = new StringBuilder();
            foreach (var r in Records)
                sb.AppendLine($"{r.Id};{r.UserId};{r.BookId};{r.Debt.ToString(System.Globalization.CultureInfo.InvariantCulture)}");
            File.WriteAllText(Path.Combine(DataDir, "records.csv"), sb.ToString(), Encoding.UTF8);
        }
    }
}