using System;
using System.Windows.Forms;
using LibraryCatalog.Data;
using LibraryCatalog.Modules;

namespace LibraryCatalog.Forms
{
    public partial class AdminPanelForm : Form
    {
        private readonly LibraryController _controller;
        private readonly AudioModule _audio;
        private readonly AnimationModule _animation;

        public AdminPanelForm(LibraryController controller, AudioModule audio, AnimationModule animation)
        {
            InitializeComponent();
            _controller = controller;
            _audio = audio;
            _animation = animation;

            lblUser.Text = $"Пользователь: {_controller.CurrentUser?.Login}  |  Роль: Администратор";

            btnOpenBooks.Click += btnOpenBooks_Click;
            btnOpenUsers.Click += btnOpenUsers_Click;
            btnLogout.Click += (s, e) => this.Close();
            KeyDown += AdminPanelForm_KeyDown;
        }

        private void btnOpenBooks_Click(object sender, EventArgs e)
        {
            var f = new BookListForm(_controller, _audio, _animation, isAdmin: true);
            f.FormClosed += (s, ev) => this.Show();
            this.Hide();
            f.Show();
        }

        private void btnOpenUsers_Click(object sender, EventArgs e)
        {
            var f = new UserListForm(_controller, _audio);
            f.FormClosed += (s, ev) => this.Show();
            this.Hide();
            f.Show();
        }

        private void AdminPanelForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    btnOpenBooks_Click(null, null);
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    this.Close();
                    e.Handled = true;
                    break;
                case Keys.F1:
                    MessageBox.Show("Администратор управляет каталогом книг\nи учётными записями пользователей.\n\nEnter — книги, Esc — выход.",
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