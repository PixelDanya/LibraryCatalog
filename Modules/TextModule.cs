using System.IO;
using System.Windows.Forms;

namespace LibraryCatalog.Modules
{
    public class TextModule
    {
        private readonly RichTextBox _viewer;

        public TextModule(RichTextBox viewer)
        {
            _viewer = viewer;
        }

        public void LoadText(RichTextBox rtf, string fileName)
        {
            string path = Path.Combine(Application.StartupPath, "help", fileName);
            if (File.Exists(path))
            {
                string ext = Path.GetExtension(path).ToLowerInvariant();
                if (ext == ".rtf")
                    rtf.LoadFile(path, RichTextBoxStreamType.RichText);
                else
                    rtf.LoadFile(path, RichTextBoxStreamType.PlainText);
            }
            else
            {
                rtf.Text = "Документ не найден: " + path;
            }
        }

        public void ShowHelp(string title)
        {
            LoadText(_viewer, "instruction.txt");
            _viewer.Visible = true;
            _viewer.BringToFront();
        }

        public void ShowAnnotation(string docFile)
        {
            if (string.IsNullOrEmpty(docFile))
            {
                _viewer.Text = "Аннотация отсутствует.";
                return;
            }
            LoadText(_viewer, docFile);
            _viewer.Visible = true;
            _viewer.BringToFront();
        }

        public void Hide()
        {
            _viewer.Visible = false;
        }
    }
}