using System;
using System.Drawing;
using System.Windows.Forms;

namespace LibraryCatalog.Modules
{
    public class AnimationModule
    {
        private Image[] _frames;
        private int _frameIndex;
        private PictureBox _pic;
        private Timer _tmr;
        private bool _blinkMode;

        public AnimationModule()
        {
            _frames = new Image[0];
            _frameIndex = 0;
            _blinkMode = false;
        }

        public void Start(PictureBox pic, Timer tmr)
        {
            _pic = pic;
            _tmr = tmr;
            _blinkMode = false;
            _frameIndex = 0;

            if (_frames == null || _frames.Length == 0)
                CreateDefaultFrames();

            if (_frames.Length > 0 && _pic != null)
                _pic.Image = _frames[0];

            if (_tmr != null)
            {
                _tmr.Interval = 150;
                _tmr.Tick -= OnTick;
                _tmr.Tick += OnTick;
                _tmr.Start();
            }
        }

        public void StartBlink(PictureBox pic, Timer tmr)
        {
            _pic = pic;
            _tmr = tmr;
            _blinkMode = true;

            if (_tmr != null)
            {
                _tmr.Interval = 400;
                _tmr.Tick -= OnTick;
                _tmr.Tick += OnTick;
                _tmr.Start();
            }
        }

        public void Stop(Timer tmr)
        {
            if (tmr != null)
            {
                tmr.Stop();
                tmr.Tick -= OnTick;
            }
            if (_pic != null && _blinkMode)
                _pic.Visible = true;
        }

        private void OnTick(object sender, EventArgs e)
        {
            if (_pic == null) return;

            if (_blinkMode)
            {
                _pic.Visible = !_pic.Visible;
            }
            else if (_frames != null && _frames.Length > 0)
            {
                _frameIndex = (_frameIndex + 1) % _frames.Length;
                _pic.Image = _frames[_frameIndex];
            }
        }

        private void CreateDefaultFrames()
        {
            _frames = new Image[6];
            Color[] colors =
            {
                Color.FromArgb(70, 130, 180),
                Color.FromArgb(100, 149, 237),
                Color.FromArgb(65, 105, 225),
                Color.FromArgb(30, 144, 255),
                Color.FromArgb(0, 191, 255),
                Color.FromArgb(135, 206, 250)
            };
            string[] titles = { "А.С. Пушкин", "Война и мир", "Мастер и Маргарита",
                                "Преступление и наказание", "Евгений Онегин", "Отцы и дети" };

            for (int i = 0; i < 6; i++)
            {
                var bmp = new Bitmap(120, 160);
                using (var g = Graphics.FromImage(bmp))
                {
                    g.Clear(colors[i]);
                    using (var font = new Font("Segoe UI", 9, FontStyle.Bold))
                    using (var brush = new SolidBrush(Color.White))
                    {
                        var rect = new RectangleF(6, 50, 108, 60);
                        g.DrawString(titles[i], font, brush, rect);
                    }
                    g.DrawRectangle(Pens.White, 2, 2, 115, 155);
                }
                _frames[i] = bmp;
            }
        }
    }
}