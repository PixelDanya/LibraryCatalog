using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryCatalog.Data;
using LibraryCatalog.Models;
using LibraryCatalog.Modules;

namespace LibraryCatalog.Forms
{
    public partial class BookDetailsForm : Form
    {
        private readonly LibraryController _controller;
        private readonly AudioModule _audio;
        private readonly TextModule _text;
        private readonly Book _book;
        private readonly bool _isAdmin;

        public BookDetailsForm(LibraryController controller, AudioModule audio, Book book, bool isAdmin)
        {
            InitializeComponent();
            _controller = controller;
            _audio = audio;
            _book = book;
            _isAdmin = isAdmin;
            _text = new TextModule(rtfAnnotation);

            lblBookTitle.Text = _book.Title;
            lblAuthor.Text = "Автор: " + _book.Author;
            lblAvailable.Text = _book.Available ? "Доступна для бронирования" : "Сейчас выдана";
            lblAvailable.ForeColor = _book.Available ? Color.DarkGreen : Color.DarkRed;

            if (_isAdmin || _controller.CurrentUser?.Role != "Reader")
                btnSendRequest.Visible = false;

            LoadAnnotation();

            btnSendRequest.Click += btnSendRequest_Click;
            btnShowAnnotation.Click += btnShowAnnotation_Click;
            btnBack.Click += btnBack_Click;
            KeyDown += BookDetailsForm_KeyDown;
        }

        private void LoadAnnotation()
        {
            if (!string.IsNullOrEmpty(_book.DocFile))
                _text.ShowAnnotation(_book.DocFile);
            else
                rtfAnnotation.Text = $"«{_book.Title}» — {_book.Author}\n\nАннотация отсутствует в каталоге.";
        }

        private void btnSendRequest_Click(object sender, EventArgs e)
        {
            if (_controller.CurrentUser == null) return;

            if (!_book.Available)
            {
                lblStatus.Text = "Книга недоступна";
                _audio.PlayError();
                return;
            }
            if (_controller.HasDebts(_controller.CurrentUser.Id))
            {
                lblStatus.Text = "У вас есть задолженность — бронирование невозможно";
                lblStatus.ForeColor = Color.DarkRed;
                _audio.PlayError();
                return;
            }

            _controller.CreateRequest(_controller.CurrentUser.Id, _book.Id);
            lblStatus.ForeColor = Color.DarkGreen;
            lblStatus.Text = "Заявка на бронирование отправлена!";
            btnSendRequest.Enabled = false;
        }

        private void btnShowAnnotation_Click(object sender, EventArgs e)
        {
            LoadAnnotation();
            _audio.PlayBeep();
        }

        private void btnBack_Click(object sender, EventArgs e) => this.Close();

        private void BookDetailsForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    if (btnSendRequest.Visible && btnSendRequest.Enabled)
                        btnSendRequest_Click(null, null);
                    e.Handled = true;
                    break;
                case Keys.F1:
                    LoadAnnotation();
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    this.Close();
                    e.Handled = true;
                    break;
                case Keys.Delete:
                    lblStatus.Text = string.Empty;
                    e.Handled = true;
                    break;
            }
        }
    }
}