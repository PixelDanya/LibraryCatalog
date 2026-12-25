using System;
using System.Linq;
using System.Windows.Forms;
using LibraryCatalog.Data;
using LibraryCatalog.Modules;

namespace LibraryCatalog.Forms
{
    public partial class BookingRequestsForm : Form
    {
        private readonly LibraryController _controller;
        private readonly AudioModule _audio;

        public BookingRequestsForm(LibraryController controller, AudioModule audio)
        {
            InitializeComponent();
            _controller = controller;
            _audio = audio;

            btnConfirm.Click += btnConfirm_Click;
            btnBack.Click += (s, e) => this.Close();
            KeyDown += BookingRequestsForm_KeyDown;
            this.Load += (s, e) => RefreshList();
        }

        private void RefreshList()
        {
            var pending = _controller.GetPendingRequests();
            var view = pending.Select(r => new
            {
                Id = r.Id,
                Читатель = _controller.GetUserLogin(r.UserId),
                Книга = _controller.GetBookTitle(r.BookId),
                Статус = r.Approved ? "Подтверждена" : "Ожидает"
            }).ToList();

            dgvRequests.DataSource = view;
            lblStatus.Text = $"Ожидающих заявок: {pending.Count}";
        }

        private void btnConfirm_Click(object sender, EventArgs e)
        {
            if (dgvRequests.CurrentRow == null)
            {
                lblStatus.Text = "Выберите заявку";
                _audio.PlayError();
                return;
            }

            int id = (int)dgvRequests.CurrentRow.Cells["Id"].Value;
            _controller.ConfirmRequest(id);
            lblStatus.Text = "Заявка подтверждена, книга выдана";
            RefreshList();
        }

        private void BookingRequestsForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    btnConfirm_Click(null, null);
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    this.Close();
                    e.Handled = true;
                    break;
                case Keys.F1:
                    MessageBox.Show("Выберите заявку и нажмите «Подтвердить» (Enter).\nEsc — назад.",
                        "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    e.Handled = true;
                    break;
                case Keys.Delete:
                    e.Handled = true;
                    break;
            }
        }
    }
}