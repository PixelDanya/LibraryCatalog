using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryCatalog.Data;
using LibraryCatalog.Modules;

namespace LibraryCatalog.Forms
{
    public partial class AuthForm : Form
    {
        private readonly LibraryController _controller;
        private readonly AudioModule _audio;
        private readonly AnimationModule _animation;

        public AuthForm(LibraryController controller, AudioModule audio, AnimationModule animation)
        {
            InitializeComponent();
            _controller = controller;
            _audio = audio;
            _animation = animation;

            btnLogin.Click += btnLogin_Click;
            btnRegister.Click += btnRegister_Click;
            KeyDown += AuthForm_KeyDown;

            this.Load += (s, e) =>
            {
                var bmp = new Bitmap(picHint.Width, picHint.Height);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.FromArgb(255, 230, 150));
                    using (var font = new Font("Segoe UI", 9, FontStyle.Bold))
                        g.DrawString("F1 — справка", font, Brushes.DarkBlue, 10, 10);
                }
                picHint.Image = bmp;
                _animation.StartBlink(picHint, tmrAnimation);
            };
        }

        private void btnLogin_Click(object sender, EventArgs e) => DoLogin();
        private void btnRegister_Click(object sender, EventArgs e) => DoRegister();

        private void AuthForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    DoLogin();
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    Application.Exit();
                    e.Handled = true;
                    break;
                case Keys.F1:
                    MessageBox.Show(
                        "Городская библиотека им. Пушкина\n\n" +
                        "Демо-учётные записи:\n" +
                        "  admin / admin  — Администратор\n" +
                        "  librarian / lib  — Библиотекарь\n" +
                        "  reader / 123  — Читатель\n\n" +
                        "Клавиши: Enter — войти, Esc — выход, F1 — справка",
                        "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    e.Handled = true;
                    break;
                case Keys.Delete:
                    tbLogin.Clear();
                    tbPassword.Clear();
                    lblStatus.Text = string.Empty;
                    e.Handled = true;
                    break;
            }
        }

        private void DoLogin()
        {
            string login = tbLogin.Text.Trim();
            string pass = tbPassword.Text;
            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(pass))
            {
                lblStatus.Text = "Введите логин и пароль";
                _audio.PlayError();
                return;
            }

            var user = _controller.Authenticate(login, pass);
            if (user == null)
            {
                lblStatus.Text = "Неверный логин/пароль или аккаунт заблокирован";
                return;
            }

            _animation.Stop(tmrAnimation);
            this.Hide();

            Form next = null;
            switch (user.Role)
            {
                case "Admin":
                    next = new AdminPanelForm(_controller, _audio, _animation);
                    break;
                case "Librarian":
                    next = new LibrarianMenuForm(_controller, _audio, _animation);
                    break;
                default:
                    next = new ReaderMenuForm(_controller, _audio, _animation);
                    break;
            }

            next.FormClosed += (s, e) =>
            {
                _controller.Logout();
                tbPassword.Clear();
                lblStatus.Text = string.Empty;
                this.Show();
                _animation.StartBlink(picHint, tmrAnimation);
            };
            next.Show();
        }

        private void DoRegister()
        {
            string login = tbLogin.Text.Trim();
            string pass = tbPassword.Text;
            if (_controller.RegisterReader(login, pass))
            {
                lblStatus.ForeColor = Color.DarkGreen;
                lblStatus.Text = "Регистрация успешна! Теперь войдите.";
            }
            else
            {
                lblStatus.ForeColor = Color.DarkRed;
                lblStatus.Text = "Ошибка регистрации (логин занят или пустой)";
            }
        }
    }
}