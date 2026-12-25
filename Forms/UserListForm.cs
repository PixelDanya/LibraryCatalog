using System;
using System.Linq;
using System.Windows.Forms;
using LibraryCatalog.Data;
using LibraryCatalog.Modules;

namespace LibraryCatalog.Forms
{
    public partial class UserListForm : Form
    {
        private readonly LibraryController _controller;
        private readonly AudioModule _audio;

        public UserListForm(LibraryController controller, AudioModule audio)
        {
            InitializeComponent();
            _controller = controller;
            _audio = audio;

            btnChangeRole.Click += btnChangeRole_Click;
            btnToggleBlock.Click += btnToggleBlock_Click;
            btnBack.Click += (s, e) => this.Close();
            KeyDown += UserListForm_KeyDown;
            this.Load += (s, e) => RefreshList();
        }

        private void RefreshList()
        {
            var users = _controller.GetAllUsers();
            var view = users.Select(u => new
            {
                Id = u.Id,
                Логин = u.Login,
                Роль = u.Role,
                Заблокирован = u.IsBlocked ? "Да" : "Нет"
            }).ToList();

            dgvUsers.DataSource = view;
            lblStatus.Text = $"Пользователей: {users.Count}";
        }

        private int? GetSelectedId()
        {
            if (dgvUsers.CurrentRow == null) return null;
            return (int)dgvUsers.CurrentRow.Cells["Id"].Value;
        }

        private void btnChangeRole_Click(object sender, EventArgs e)
        {
            var id = GetSelectedId();
            if (id == null) { _audio.PlayError(); return; }

            string role = Helpers.SimpleInput.Show(
                "Новая роль (Reader / Librarian / Admin):", "Смена роли", "Reader");
            if (string.IsNullOrWhiteSpace(role)) return;

            role = role.Trim();
            if (role != "Reader" && role != "Librarian" && role != "Admin")
            {
                MessageBox.Show("Допустимые роли: Reader, Librarian, Admin");
                return;
            }
            _controller.ChangeRole(id.Value, role);
            RefreshList();
            lblStatus.Text = "Роль изменена";
        }

        private void btnToggleBlock_Click(object sender, EventArgs e)
        {
            var id = GetSelectedId();
            if (id == null) { _audio.PlayError(); return; }
            _controller.ToggleBlock(id.Value);
            RefreshList();
            lblStatus.Text = "Статус блокировки изменён";
        }

        private void UserListForm_KeyDown(object sender, KeyEventArgs e)
        {
            switch (e.KeyCode)
            {
                case Keys.Delete:
                    btnToggleBlock_Click(null, null);
                    e.Handled = true;
                    break;
                case Keys.Escape:
                    this.Close();
                    e.Handled = true;
                    break;
                case Keys.F1:
                    MessageBox.Show("Смена роли и блокировка пользователей.\nDel — блок/разблок, Esc — назад.",
                        "Справка", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    e.Handled = true;
                    break;
                case Keys.Enter:
                    e.Handled = true;
                    break;
            }
        }
    }
}