using System;
using System.Drawing;
using System.Windows.Forms;
using System.Diagnostics;
using System.Media;
using Timer = System.Windows.Forms.Timer;

class Program : Form
{
    Random r = new Random();
    Timer soundTimer = new Timer();
    Process cmdProcess = null;

    public Program()
    {
        Text = "pindikapp";
        Width = 1400;
        Height = 1000;

        // 🔥 BAŞLIK
        Label title = new Label();
        title.Text = "PINDIK PANEL PINDIK APP";
        title.Font = new Font("Arial", 22, FontStyle.Bold);
        title.AutoSize = true;
        title.Left = 450;
        title.Top = 10;
        Controls.Add(title);

        string[] baseNames =
        {
            "Fake Virüs","Program Aç","Ses Başlat","Not Defteri",
            "Hesap Makinesi","Paint Aç","Edge Aç","Mesaj",
            "CMD Aç/Kapat","Hepsini Çalıştır","Renk","Beep",
            "Saat","Yeni Pencere","Ses Durdur","Bilgi"
        };

        // 🔘 128 BUTON
        for (int i = 0; i < 128; i++)
        {
            Button b = new Button();
            b.Text = baseNames[i % 16] + " " + (i + 1);
            b.Width = 200;
            b.Height = 35;

            b.Left = 20 + (i % 6) * 220;
            b.Top = 80 + (i / 6) * 45;

            int index = i;
            b.Click += (s, e) => Handle(index % 16);

            Controls.Add(b);
        }

        soundTimer.Interval = 600;
        soundTimer.Tick += (s, e) => SystemSounds.Hand.Play();
    }

    void Handle(int i)
    {
        switch (i)
        {
            case 0: new FakeRestartForm().Show(); break;

            case 1:
                Process.Start("notepad");
                Process.Start("calc");
                break;

            case 2: soundTimer.Start(); break;
            case 3: Process.Start("notepad"); break;
            case 4: Process.Start("calc"); break;
            case 5: Process.Start("mspaint"); break;

            case 6:
                Process.Start(new ProcessStartInfo { FileName = "https://www.bing.com", UseShellExecute = true });
                break;

            case 7: MessageBox.Show("PINDIK 😄"); break;

            case 8:
                if (cmdProcess == null || cmdProcess.HasExited)
                    cmdProcess = Process.Start("cmd");
                else
                    cmdProcess.Kill();
                break;

            case 9:
                for (int x = 0; x < 6; x++)
                    Handle(x);
                break;

            case 10:
                BackColor = Color.FromArgb(r.Next(255), r.Next(255), r.Next(255));
                break;

            case 11: SystemSounds.Beep.Play(); break;
            case 12: MessageBox.Show(DateTime.Now.ToString()); break;

            case 13:
                new Form() { Text = "Yeni Pencere", Width = 300, Height = 200 }.Show();
                break;

            case 14: soundTimer.Stop(); break;
            case 15: MessageBox.Show("128 BUTON AKTİF 🚀"); break;
        }
    }

    [STAThread]
    static void Main()
    {
        Application.EnableVisualStyles();
        Application.Run(new Program());
    }
}

// 🟦 Fake restart ekranı (zararsız)
class FakeRestartForm : Form
{
    Label lbl = new Label();
    Timer t = new Timer();
    int percent = 0;

    public FakeRestartForm()
    {
        WindowState = FormWindowState.Maximized;
        BackColor = Color.Blue;
        FormBorderStyle = FormBorderStyle.None;

        lbl.ForeColor = Color.White;
        lbl.Font = new Font("Arial", 24);
        lbl.AutoSize = true;
        lbl.Left = 300;
        lbl.Top = 300;

        Controls.Add(lbl);

        t.Interval = 100;
        t.Tick += (s, e) =>
        {
            percent++;
            lbl.Text = "Yeniden başlatılıyor... %" + percent;

            if (percent >= 100)
            {
                t.Stop();
                Close();
            }
        };

        t.Start();

        // ESC ile çık
        this.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Escape)
                Close();
        };
    }
}