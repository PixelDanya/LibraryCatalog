using System;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace LibraryCatalog.Modules
{
    public class AudioModule
    {
        private readonly SoundPlayer _beep;
        private readonly SoundPlayer _confirm;
        private readonly SoundPlayer _error;

        public AudioModule()
        {
            string mediaDir = Path.Combine(Application.StartupPath, "media");
            if (!Directory.Exists(mediaDir))
                Directory.CreateDirectory(mediaDir);

            string beepPath = Path.Combine(mediaDir, "beep.wav");
            string confirmPath = Path.Combine(mediaDir, "confirm.wav");
            string errorPath = Path.Combine(mediaDir, "error.wav");

            EnsureWavFile(beepPath, 880, 150);
            EnsureWavFile(confirmPath, 660, 300);
            EnsureWavFile(errorPath, 220, 400);

            _beep = new SoundPlayer(beepPath);
            _confirm = new SoundPlayer(confirmPath);
            _error = new SoundPlayer(errorPath);
        }

        public void PlayBeep() { try { _beep.Play(); } catch { } }
        public void PlayConfirm() { try { _confirm.Play(); } catch { } }
        public void PlayError() { try { _error.Play(); } catch { } }

        private static void EnsureWavFile(string path, int frequencyHz, int durationMs)
        {
            if (File.Exists(path)) return;

            const int sampleRate = 22050;
            int samples = sampleRate * durationMs / 1000;
            using (var fs = new FileStream(path, FileMode.Create))
            using (var bw = new BinaryWriter(fs))
            {
                bw.Write(new char[] { 'R', 'I', 'F', 'F' });
                bw.Write(36 + samples * 2);
                bw.Write(new char[] { 'W', 'A', 'V', 'E' });
                bw.Write(new char[] { 'f', 'm', 't', ' ' });
                bw.Write(16);
                bw.Write((short)1);
                bw.Write((short)1);
                bw.Write(sampleRate);
                bw.Write(sampleRate * 2);
                bw.Write((short)2);
                bw.Write((short)16);
                bw.Write(new char[] { 'd', 'a', 't', 'a' });
                bw.Write(samples * 2);

                for (int i = 0; i < samples; i++)
                {
                    double t = (double)i / sampleRate;
                    short value = (short)(Math.Sin(2 * Math.PI * frequencyHz * t) * 16000);
                    double fade = 1.0 - (double)i / samples * 0.7;
                    value = (short)(value * fade);
                    bw.Write(value);
                }
            }
        }
    }
}