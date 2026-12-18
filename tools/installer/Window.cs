using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ReforgedSetup
{
    internal sealed class Window : Form
    {
        readonly Color navy = Color.FromArgb(22, 38, 67);
        readonly Color gold = Color.FromArgb(245, 204, 123);
        readonly Color ink = Color.FromArgb(50, 66, 88);
        readonly TextBox directory;
        readonly Label towerName, message;
        readonly Button browse, choose, clear, install;
        readonly ProgressBar progress;
        readonly LinkLabel loader;
        string archive;
        bool busy, done;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Window());
        }

        public Window()
        {
            SuspendLayout();
            AutoScaleDimensions = new SizeF(96, 96);
            AutoScaleMode = AutoScaleMode.Dpi;
            Font = new Font("Segoe UI", 10);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            ClientSize = new Size(644, 508);
            Text = "Reforged Nightmare  •  Windows setup";
            BackColor = Color.FromArgb(248, 247, 242);
            ForeColor = ink;

            var banner = new Panel { BackColor = navy, Bounds = new Rectangle(0, 0, 644, 94) };
            Controls.Add(banner);
            banner.Controls.Add(new Label { Text = "SUIKODEN II     /     DUNAN ASCENSION    10.0", ForeColor = gold,
                Font = new Font("Segoe UI", 9, FontStyle.Bold), Bounds = new Rectangle(27, 16, 570, 21) });
            banner.Controls.Add(new Label { Text = "Reforged Nightmare", ForeColor = Color.White,
                Font = new Font("Georgia", 23), Bounds = new Rectangle(24, 37, 590, 45) });

            Caption("1    Steam game folder", 111, true);
            directory = new TextBox { ReadOnly = true, Text = Steam.Find(), BackColor = Color.White,
                TabStop = false, Font = new Font("Segoe UI", 9), Bounds = new Rectangle(30, 147, 459, 30) };
            Controls.Add(directory);
            var hint = new ToolTip();
            directory.TextChanged += delegate { hint.SetToolTip(directory, directory.Text); };
            hint.SetToolTip(directory, directory.Text);
            Disposed += delegate { hint.Dispose(); };
            browse = ActionButton("Browse…", 500, 140, 114, PickGame);
            Caption("Close the game first. Use Browse to select the game’s .exe if needed.", 181, false);

            Caption("2    Sajah dungeon   ·   Optional", 221, true);
            var link = new LinkLabel { Text = "Get S2Tower by dimirkoden ↗", AutoSize = true,
                LinkColor = Color.FromArgb(22, 83, 135), Location = new Point(417, 225) };
            link.LinkClicked += delegate {
                try { Process.Start(new ProcessStartInfo("https://www.nexusmods.com/suikoden1and2hdremaster/mods/34") { UseShellExecute = true }); }
                catch (Exception e) { MessageBox.Show(this, e.Message, "Could not open browser"); }
            };
            Controls.Add(link);
            choose = ActionButton("Select ZIP…", 500, 252, 114, PickTower);
            clear = ActionButton("Clear", 414, 252, 78, delegate { SetTower(null); });
            towerName = Caption("", 258, false);
            towerName.AutoEllipsis = true;
            SetTower(null);
            Caption("You can add the dungeon later by running setup again.", 296, false);

            Controls.Add(new Panel { BackColor = Color.FromArgb(220, 221, 219), Bounds = new Rectangle(30, 334, 584, 1) });
            message = Caption("Setup downloads BepInEx 697 if needed and installs the 10.0 mod and profile.\nIt keeps your existing settings and leaves saves alone.", 351, false);
            message.Height = 69;
            progress = new ProgressBar { Bounds = new Rectangle(30, 425, 298, 8), Visible = false, Style = ProgressBarStyle.Marquee };
            Controls.Add(progress);
            loader = new LinkLabel { Visible = false, Text = "BepInEx 697 download ↗", AutoSize = true,
                LinkColor = link.LinkColor, Location = new Point(26, 450) };
            loader.LinkClicked += delegate {
                try { Process.Start(new ProcessStartInfo(Setup.LoaderUrl) { UseShellExecute = true }); }
                catch (Exception e) { MessageBox.Show(this, e.Message, "Could not open browser"); }
            };
            Controls.Add(loader);
            install = ActionButton("Install Reforged Nightmare", 346, 435, 268, Install);
            install.BackColor = navy;
            install.ForeColor = Color.White;
            install.Height = 46;
            install.Font = new Font("Segoe UI", 11, FontStyle.Bold);
            FormClosing += (s, e) => { if (busy) e.Cancel = true; };
            ResumeLayout();
        }

        Label Caption(string text, int top, bool title)
        {
            var label = new Label { Text = text, Bounds = new Rectangle(26, top, 594, 27),
                Font = title ? new Font("Segoe UI", 12, FontStyle.Bold) : Font, ForeColor = title ? navy : ink };
            Controls.Add(label);
            return label;
        }

        Button ActionButton(string text, int x, int y, int width, EventHandler click)
        {
            var button = new Button { Text = text, Bounds = new Rectangle(x, y, width, 38),
                BackColor = Color.White, FlatStyle = FlatStyle.Flat };
            button.FlatAppearance.BorderColor = Color.FromArgb(180, 189, 201);
            button.Click += click;
            Controls.Add(button);
            return button;
        }

        void PickGame(object sender, EventArgs args)
        {
            using (var dialog = new OpenFileDialog { Title = "Choose the game in your Steam library", Filter = "Suikoden I and II HD Remaster|" + Steam.Game + ".exe" })
                if (dialog.ShowDialog(this) == DialogResult.OK) directory.Text = Path.GetDirectoryName(dialog.FileName);
        }

        void PickTower(object sender, EventArgs args)
        {
            using (var dialog = new OpenFileDialog { Title = "Select the original S2Tower 0.9.0 ZIP", Filter = "S2Tower archive|*.zip" })
                if (dialog.ShowDialog(this) == DialogResult.OK) SetTower(dialog.FileName);
        }

        void SetTower(string file)
        {
            archive = file;
            clear.Visible = file != null;
            towerName.Width = file == null ? 465 : 380;
            towerName.Text = file == null ? "Add the original S2Tower 0.9.0 ZIP or skip this step." : Path.GetFileName(file);
        }

        async void Install(object sender, EventArgs args)
        {
            if (done) { Close(); return; }
            if (directory.Text.Length == 0) { PickGame(sender, args); if (directory.Text.Length == 0) return; }
            string destination = directory.Text;
            browse.Enabled = choose.Enabled = clear.Enabled = install.Enabled = false;
            loader.Visible = false;
            busy = progress.Visible = true;
            install.Text = "Installing…";
            try
            {
                var job = new Setup(destination, text => Invoke(new Action(() => message.Text = text)));
                message.Text = await Task.Run(() => job.Install(archive));
                done = true;
                install.Text = "Finish";
            }
            catch (Exception e)
            {
                message.Text = "Setup stopped. Resolve the issue and try again with the game closed.";
                loader.Visible = e.Message.Contains("BepInEx link");
                MessageBox.Show(this, e.Message, "Installation stopped", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                install.Text = "Try again";
                browse.Enabled = choose.Enabled = clear.Enabled = true;
            }
            finally
            {
                install.Enabled = true;
                busy = progress.Visible = false;
            }
        }
    }
}
