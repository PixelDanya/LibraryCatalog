using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using LibraryCatalog.Data;
using LibraryCatalog.Models;
using LibraryCatalog.Modules;

namespace LibraryCatalog.Forms
{
    public partial class BooksDebtsForm : Form
    {
        private readonly LibraryController _controller;
        private readonly AudioModule _audio;
        private readonly bool _forCurrentUser;

        public BooksDebtsForm(LibraryController controller, AudioModule audio, bool forCurrentUser)
        {
            InitializeComponent();
            _controller = controller;
            _audio = audio;
            _forCurrentUser = forCurrentUser;

            btnBack.Click += (s, e) => this.Close();
            KeyDown += BooksDebtsForm_KeyDown;
            this.Load += (s, e) => RefreshData();
        }

        private void RefreshData()
        {
            List<LoanRecord> records;
            if (_forCurrentUser && _controller.CurrentUser != null)
            {
                records = _controller.GetRecordsForUser(_controller.CurrentUser.Id);
                lblTitle.Text = "Мои брони и задолженности";
            }
            else
            {
                records = _controller.GetAllRecords();
                lblTitle.Text = "Все брони и задолженности";
            }

            var view = records.Select(r => new
            {
                Id = r.Id,
                Читатель = _controller.GetUserLogin(r.UserId),
                Книга = _controller.GetBookTitle(r.BookId),
                Задолженность = r.Debt
            }).ToList();

            dgvRecords.DataSource = view;

            decimal total = _forCurrentUser && _controller.CurrentUser != null
                ? _controller.GetTotalDebt(_controller.CurrentUser.Id)
                : records.Sum(r => r.Debt);

            lblTotalDebt.Text = $"Итого задолженность: {total:N2} ₽";
            lblStatus.Text = $"Записей: {records.Count}";
        }

        private void BooksDebtsForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Escape:
                    this.Close();
                    e.Handled = true;
                    break;
                case Keys.F1:
                    MessageBox.Show("Список выданных книг и задолженностей.\nEsc — назад.",
                        "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    e.Handled = true;
                    break;
                case Keys.Enter:
                case Keys.Delete:
                    e.Handled = true;
                    break;
            }
        }
    }
}