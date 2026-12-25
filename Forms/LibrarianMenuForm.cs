using System;
using System.Windows.Forms;
using LibraryCatalog.Data;
using LibraryCatalog.Modules;

namespace LibraryCatalog.Forms
{
    public partial class LibrarianMenuForm : Form
    {
        private readonly LibraryController _controller;
        private readonly AudioModule _audio;
        private readonly AnimationModule _animation;

        public LibrarianMenuForm(LibraryController controller, AudioModule audio, AnimationModule animation)
        {
            InitializeComponent();
            _controller = controller;
            _audio = audio;
            _animation = animation;

            lblUser.Text = $"Пользователь: {_controller.CurrentUser?.Login}  |  Роль: Библиотекарь";

            btnOpenRequests.Click += btnOpenRequests_Click;
            btnOpenDebts.Click += btnOpenDebts_Click;
            btnLogout.Click += (s, e) => this.Close();
            KeyDown += LibrarianMenuForm_KeyDown;
        }

        private void btnOpenRequests_Click(object sender, EventArgs e)
        {
            var f = new BookingRequestsForm(_controller, _audio);
            f.FormClosed += (s, ev) => this.Show();
            this.Hide();
            f.Show();
        }

        private void btnOpenDebts_Click(object sender, EventArgs e)
        {
            var f = new BooksDebtsForm(_controller, _audio, forCurrentUser: false);
            f.FormClosed += (s, ev) => this.Show();
            this.Hide();
            f.Show();
        }

        private void LibrarianMenuForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    btnOpenRequests_Click(null, null);
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    this.Close();
                    e.Handled = true;
                    break;
                case Keys.F1:
                    MessageBox.Show("Библиотекарь подтверждает заявки на бронирование\nи просматривает задолженности.\n\nEnter — заявки, Esc — выход.",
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