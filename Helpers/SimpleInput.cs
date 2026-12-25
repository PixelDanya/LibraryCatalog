using System.Drawing;
using System.Windows.Forms;

namespace LibraryCatalog.Helpers
{
    public static class SimpleInput
    {
        public static string Show(string prompt, string title, string defaultValue = "")
        {
            using (var form = new Form())
            {
                form.Text = title;
                form.FormBorderStyle = FormBorderStyle.FixedDialog;
                form.StartPosition = FormStartPosition.CenterParent;
                form.ClientSize = new Size(360, 130);
                form.MaximizeBox = false;
                form.MinimizeBox = false;

                var lbl = new Label
                {
                    Text = prompt,
                    Location = new Point(12, 12),
                    Size = new Size(330, 25)
                };

                var tb = new TextBox
                {
                    Text = defaultValue,
                    Location = new Point(12, 42),
                    Size = new Size(330, 27),
                    Font = new Font("Segoe UI", 11F)
                };

                var btnOk = new Button
                {
                    Text = "OK",
                    DialogResult = DialogResult.OK,
                    Location = new Point(170, 85),
                    Size = new Size(80, 30)
                };

                var btnCancel = new Button
                {
                    Text = "Отмена",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(260, 85),
                    Size = new Size(80, 30)
                };

                form.Controls.Add(lbl);
                form.Controls.Add(tb);
                form.Controls.Add(btnOk);
                form.Controls.Add(btnCancel);
                form.AcceptButton = btnOk;
                form.CancelButton = btnCancel;

                return form.ShowDialog() == DialogResult.OK ? tb.Text : null;
            }
        }
    }
}