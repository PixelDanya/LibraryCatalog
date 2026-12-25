using System;
using System.Drawing;
using System.Windows.Forms;
using LibraryCatalog.Data;
using LibraryCatalog.Modules;

namespace LibraryCatalog.Forms
{
    public partial class ReaderMenuForm : Form
    {
        private readonly LibraryController _controller;
        private readonly AudioModule _audio;
        private readonly AnimationModule _animation;
        private readonly TextModule _text;
        private bool _helpVisible;

        public ReaderMenuForm(LibraryController controller, AudioModule audio, AnimationModule animation)
        {
            InitializeComponent();
            _controller = controller;
            _audio = audio;
            _animation = animation;
            _text = new TextModule(rtfDoc);
            _helpVisible = false;

            lblUser.Text = $"Пользователь: {_controller.CurrentUser?.Login}  |  Роль: Читатель";

            btnOpenBooks.Click += btnOpenBooks_Click;
            btnOpenDebts.Click += btnOpenDebts_Click;
            btnLogout.Click += btnLogout_Click;
            btnHelp.Click += btnHelp_Click;
            KeyDown += ReaderMenuForm_KeyDown;

            this.Load += (s, e) =>
            {
                var bmp = new Bitmap(picHint.Width, picHint.Height);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(Color.FromArgb(200, 230, 255));
                    using (var font = new Font("Segoe UI", 8, FontStyle.Bold))
                        g.DrawString("Анимация\nобложек", font, Brushes.DarkBlue, 15, 8);
                }
                picHint.Image = bmp;
                _animation.Start(picHint, tmrAnimation);
            };
        }

        private void btnOpenBooks_Click(object sender, EventArgs e)
        {
            _animation.Stop(tmrAnimation);
            var f = new BookListForm(_controller, _audio, _animation, isAdmin: false);
            f.FormClosed += (s, ev) => { this.Show(); _animation.Start(picHint, tmrAnimation); };
            this.Hide();
            f.Show();
        }

        private void btnOpenDebts_Click(object sender, EventArgs e)
        {
            _animation.Stop(tmrAnimation);
            var f = new BooksDebtsForm(_controller, _audio, forCurrentUser: true);
            f.FormClosed += (s, ev) => { this.Show(); _animation.Start(picHint, tmrAnimation); };
            this.Hide();
            f.Show();
        }

        private void btnHelp_Click(object sender, EventArgs e) => ToggleHelp();
        private void btnLogout_Click(object sender, EventArgs e)
        {
            _animation.Stop(tmrAnimation);
            this.Close();
        }

        private void ReaderMenuForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Enter:
                    btnOpenBooks_Click(null, null);
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    if (_helpVisible) ToggleHelp();
                    else this.Close();
                    e.Handled = true;
                    break;
                case Keys.F1:
                    ToggleHelp();
                    e.Handled = true;
                    break;
                case Keys.Delete:
                    lblStatus.Text = string.Empty;
                    e.Handled = true;
                    break;
            }
        }

        private void ToggleHelp()
        {
            if (_helpVisible)
            {
                _text.Hide();
                _helpVisible = false;
            }
            else
            {
                _text.ShowHelp("Инструкция читателя");
                _helpVisible = true;
            }
        }
    }
}