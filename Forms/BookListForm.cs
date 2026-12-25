using System;
using System.Windows.Forms;
using LibraryCatalog.Data;
using LibraryCatalog.Models;
using LibraryCatalog.Modules;

namespace LibraryCatalog.Forms
{
    public partial class BookListForm : Form
    {
        private readonly LibraryController _controller;
        private readonly AudioModule _audio;
        private readonly AnimationModule _animation;
        private readonly bool _isAdmin;

        public BookListForm(LibraryController controller, AudioModule audio,
            AnimationModule animation, bool isAdmin)
        {
            InitializeComponent();
            _controller = controller;
            _audio = audio;
            _animation = animation;
            _isAdmin = isAdmin;

            if (_isAdmin)
            {
                btnAdd.Visible = true;
                btnRemove.Visible = true;
                lblTitle.Text = "Управление каталогом книг";
            }

            btnSearch.Click += btnSearch_Click;
            btnDetails.Click += btnDetails_Click;
            btnBack.Click += btnBack_Click;
            btnAdd.Click += btnAdd_Click;
            btnRemove.Click += btnRemove_Click;
            KeyDown += BookListForm_KeyDown;
            dgvBooks.CellDoubleClick += (s, e) => OpenDetails();

            this.Load += (s, e) =>
            {
                RefreshList();
                _animation.Start(picCover, tmrAnim);
            };
        }

        private void RefreshList(string query = null)
        {
            var books = string.IsNullOrWhiteSpace(query)
                ? _controller.GetAllBooks()
                : _controller.FilterBooks(query);

            dgvBooks.DataSource = null;
            dgvBooks.DataSource = books;
            if (dgvBooks.Columns.Count > 0)
            {
                dgvBooks.Columns["Id"].HeaderText = "№";
                dgvBooks.Columns["Id"].Width = 40;
                dgvBooks.Columns["Title"].HeaderText = "Название";
                dgvBooks.Columns["Author"].HeaderText = "Автор";
                dgvBooks.Columns["Available"].HeaderText = "Доступна";
                if (dgvBooks.Columns.Contains("DocFile"))
                    dgvBooks.Columns["DocFile"].Visible = false;
            }
            lblStatus.Text = $"Найдено книг: {books.Count}";
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RefreshList(tbSearch.Text);
            _audio.PlayBeep();
        }

        private void btnDetails_Click(object sender, EventArgs e) => OpenDetails();

        private void OpenDetails()
        {
            if (dgvBooks.CurrentRow == null)
            {
                lblStatus.Text = "Выберите книгу";
                _audio.PlayError();
                return;
            }
            var book = dgvBooks.CurrentRow.DataBoundItem as Book;
            if (book == null) return;

            _animation.Stop(tmrAnim);
            var f = new BookDetailsForm(_controller, _audio, book, _isAdmin);
            f.FormClosed += (s, e) =>
            {
                this.Show();
                RefreshList(tbSearch.Text);
                _animation.Start(picCover, tmrAnim);
            };
            this.Hide();
            f.Show();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            string title = Helpers.SimpleInput.Show("Название книги:", "Добавить книгу", "");
            if (string.IsNullOrWhiteSpace(title)) return;
            string author = Helpers.SimpleInput.Show("Автор:", "Добавить книгу", "");
            if (string.IsNullOrWhiteSpace(author)) return;

            var book = new Book(0, title.Trim(), author.Trim(), true, "");
            _controller.AddBook(book);
            RefreshList();
            lblStatus.Text = "Книга добавлена";
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvBooks.CurrentRow == null) { _audio.PlayError(); return; }
            var book = dgvBooks.CurrentRow.DataBoundItem as Book;
            if (book == null) return;

            if (MessageBox.Show($"Удалить «{book.Title}»?", "Подтверждение",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _controller.RemoveBook(book.Id);
                RefreshList();
                lblStatus.Text = "Книга удалена";
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            _animation.Stop(tmrAnim);
            this.Close();
        }

        private void BookListForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    OpenDetails();
                    e.Handled = true;
                    break;
                case Keys.Delete:
                    if (_isAdmin) btnRemove_Click(null, null);
                    e.Handled = true;
                    break;
                case Keys.F1:
                    MessageBox.Show("Поиск: введите название или автора и нажмите «Найти».\n" +
                        "Enter — подробности, Del — удалить (админ), Esc — назад.",
                        "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    btnBack_Click(null, null);
                    e.Handled = true;
                    break;
            }
        }
    }
}