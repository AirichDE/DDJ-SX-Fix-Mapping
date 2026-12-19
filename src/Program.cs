using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Win32;

namespace DdjSxFix
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }

    internal sealed class MainForm : Form
    {
        private const string DriverUrl = "https://support.alphatheta.com/en-US/articles/22976875955609?product=4416570097177";
        private const string FirmwareUrl = "https://support.alphatheta.com/en-US/articles/22976696032025";
        private const string InstagramUrl = "https://www.instagram.com/ravescanner/";
        private const string SourceUrl = "https://github.com/AirichDE/DDJ-SX-Fix-Mapping";
        private const string MappingName = "PIONEER DDJ-SX.midi.csv";
        private const string MappingName2 = "PIONEER DDJ-SX 2IN2OUT.midi.csv";

        private readonly Label statusRekordbox = new Label();
        private readonly Label statusDriver = new Label();
        private readonly Label statusMapping = new Label();
        private readonly TextBox log = new TextBox();

        public MainForm()
        {
            Text = "Pioneer DDJ-SX Fix and Mapping";
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            ClientSize = new Size(880, 608);
            BackColor = Color.FromArgb(18, 18, 20);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 10F);
            AutoScaleMode = AutoScaleMode.None;
            try
            {
                Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath);
            }
            catch
            {
            }

            Controls.Add(MakeLabel("Pioneer DDJ-SX", 32, 24, 20F, FontStyle.Bold, Color.White));
            Controls.Add(MakeLabel("Fix and mapping for rekordbox 7", 32, 62, 12F, FontStyle.Regular, Color.FromArgb(190, 190, 196)));
            Controls.Add(MakeLabel("By Daniel Airich", 32, 94, 10F, FontStyle.Regular, Color.FromArgb(255, 176, 64)));

            var instagram = MakeLink("Instagram  @ravescanner", 32, 122);
            instagram.Click += delegate { OpenUrl(InstagramUrl); };
            Controls.Add(instagram);

            var source = MakeLink("Source code on GitHub", 280, 122);
            source.Click += delegate { OpenUrl(SourceUrl); };
            Controls.Add(source);

            Controls.Add(MakeCard(32, 156, 260, 132, "1", "rekordbox", "Restore the DDJ-SX mapping if rekordbox created an empty user file."));
            Controls.Add(MakeCard(310, 156, 260, 132, "2", "Driver", "Download Windows driver 1.100 from the official Pioneer page."));
            Controls.Add(MakeCard(588, 156, 260, 132, "3", "Firmware", "Install firmware 1.07 only when the unit is older than 1.07."));

            statusRekordbox.SetBounds(32, 304, 816, 24);
            statusDriver.SetBounds(32, 328, 816, 24);
            statusMapping.SetBounds(32, 352, 816, 24);
            Controls.Add(statusRekordbox);
            Controls.Add(statusDriver);
            Controls.Add(statusMapping);

            var install = MakeButton("Install mapping fix", 32, 390, 210, Color.FromArgb(255, 140, 32), Color.Black);
            install.Click += delegate { InstallMapping(); };
            Controls.Add(install);

            var driver = MakeButton("Open driver page", 254, 390, 156, Color.FromArgb(42, 42, 48), Color.White);
            driver.Click += delegate { OpenUrl(DriverUrl); };
            Controls.Add(driver);

            var firmware = MakeButton("Open firmware page", 422, 390, 176, Color.FromArgb(42, 42, 48), Color.White);
            firmware.Click += delegate { OpenUrl(FirmwareUrl); };
            Controls.Add(firmware);

            var github = MakeButton("Open source", 610, 390, 120, Color.FromArgb(42, 42, 48), Color.White);
            github.Click += delegate { OpenUrl(SourceUrl); };
            Controls.Add(github);

            var refresh = MakeButton("Refresh", 742, 390, 106, Color.FromArgb(42, 42, 48), Color.White);
            refresh.Click += delegate { RefreshStatus(); };
            Controls.Add(refresh);

            log.SetBounds(32, 448, 816, 112);
            log.Multiline = true;
            log.ReadOnly = true;
            log.ScrollBars = ScrollBars.Vertical;
            log.BackColor = Color.FromArgb(28, 28, 32);
            log.ForeColor = Color.FromArgb(220, 220, 224);
            log.BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(log);

            Controls.Add(MakeLabel("Core, Creative or Professional is required. The Free plan cannot control the DDJ-SX.", 32, 572, 9F, FontStyle.Regular, Color.FromArgb(160, 160, 168)));

            ScaleForDpi();
            RefreshStatus();
            Shown += delegate { KeepOnScreen(); };
        }

        private void KeepOnScreen()
        {
            Rectangle area = Screen.FromControl(this).WorkingArea;
            if (Width > area.Width)
            {
                Left = area.Left;
            }
            if (Height > area.Height)
            {
                Top = area.Top;
            }
            if (Left + Width > area.Right)
            {
                Left = Math.Max(area.Left, area.Right - Width);
            }
            if (Top + Height > area.Bottom)
            {
                Top = Math.Max(area.Top, area.Bottom - Height);
            }
        }

        private void ScaleForDpi()
        {
            float scale;
            using (Graphics g = CreateGraphics())
            {
                scale = g.DpiX / 96f;
            }

            if (scale < 1.01f)
            {
                return;
            }

            ClientSize = new Size(
                (int)Math.Round(ClientSize.Width * scale),
                (int)Math.Round(ClientSize.Height * scale));
            ScaleControls(this, scale);
        }

        private static void ScaleControls(Control parent, float scale)
        {
            foreach (Control control in parent.Controls)
            {
                control.Left = (int)Math.Round(control.Left * scale);
                control.Top = (int)Math.Round(control.Top * scale);
                control.Width = (int)Math.Round(control.Width * scale);
                control.Height = (int)Math.Round(control.Height * scale);
                if (control.HasChildren)
                {
                    ScaleControls(control, scale);
                }
            }
        }

        private void RefreshStatus()
        {
            string rekordbox = FindRekordbox();
            string factory = FindFactoryMapping(rekordbox, MappingName);
            string userMapping = UserMappingPath();
            bool driver = DriverInstalled();

            SetStatus(statusRekordbox, rekordbox != null, rekordbox != null ? "rekordbox found" : "rekordbox 7 was not found");
            SetStatus(statusDriver, driver, driver ? "DDJ-SX driver is present" : "DDJ-SX driver was not detected");
            bool mappingOk = File.Exists(userMapping) && new FileInfo(userMapping).Length > 1000;
            SetStatus(statusMapping, mappingOk, mappingOk ? "User mapping is present" : "User mapping is missing or empty");

            log.Clear();
            Append("Factory mapping: " + (factory ?? "not found"));
            Append("User mapping: " + userMapping);
            Append("KEY LOCK on the left deck must be lit for rekordbox.");
            Append("Audio device: Pioneer DDJ_SX ASIO. Mode: PERFORMANCE.");
            Append("Source: " + SourceUrl);
        }

        private void InstallMapping()
        {
            try
            {
                string rekordbox = FindRekordbox();
                if (rekordbox == null)
                {
                    MessageBox.Show(this, "Install rekordbox 7 first.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string factory = FindFactoryMapping(rekordbox, MappingName);
                if (factory == null)
                {
                    MessageBox.Show(this, "The rekordbox mapping PIONEER DDJ-SX.midi.csv was not found.", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Pioneer", "rekordbox6", "MidiMappings");
                Directory.CreateDirectory(folder);
                string destination = Path.Combine(folder, MappingName);
                if (File.Exists(destination))
                {
                    string backup = destination + ".bak-" + DateTime.Now.ToString("yyyyMMdd-HHmmss");
                    File.Copy(destination, backup, true);
                    Append("Backup: " + backup);
                }

                File.Copy(factory, destination, true);
                string factory2 = FindFactoryMapping(rekordbox, MappingName2);
                if (factory2 != null)
                {
                    File.Copy(factory2, Path.Combine(folder, MappingName2), true);
                }

                long size = new FileInfo(destination).Length;
                if (size < 1000)
                {
                    throw new InvalidOperationException("The restored mapping is too small.");
                }

                Append("Mapping installed: " + destination + " (" + size + " bytes)");
                RefreshStatus();
                MessageBox.Show(this, "Mapping fix installed.\n\nRestart rekordbox, choose PERFORMANCE, set audio to Pioneer DDJ_SX ASIO, and turn on KEY LOCK on the left deck.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                Append("Error: " + ex.Message);
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static string FindRekordbox()
        {
            string[] candidates =
            {
                @"C:\Program Files\rekordbox\rekordbox 7.3.0\rekordbox.exe",
                @"C:\Program Files\Pioneer\rekordbox 7\rekordbox.exe"
            };
            foreach (string candidate in candidates)
            {
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }

            string root = @"C:\Program Files\rekordbox";
            if (!Directory.Exists(root))
            {
                return null;
            }

            string[] files = Directory.GetFiles(root, "rekordbox.exe", SearchOption.AllDirectories);
            return files.Length > 0 ? files[0] : null;
        }

        private static string FindFactoryMapping(string rekordboxExe, string name)
        {
            if (!string.IsNullOrEmpty(rekordboxExe))
            {
                string local = Path.Combine(Path.GetDirectoryName(rekordboxExe) ?? "", "MidiMappings", name);
                if (File.Exists(local))
                {
                    return local;
                }
            }

            string fallback = Path.Combine(@"C:\Program Files\rekordbox\rekordbox 7.3.0\MidiMappings", name);
            if (File.Exists(fallback))
            {
                return fallback;
            }

            string root = @"C:\Program Files\rekordbox";
            if (!Directory.Exists(root))
            {
                return null;
            }

            string[] files = Directory.GetFiles(root, name, SearchOption.AllDirectories);
            return files.Length > 0 ? files[0] : null;
        }

        private static string UserMappingPath()
        {
            return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Pioneer", "rekordbox6", "MidiMappings", MappingName);
        }

        private static bool DriverInstalled()
        {
            string[] keys =
            {
                @"SOFTWARE\ASIO\Pioneer DDJ_SX ASIO",
                @"SOFTWARE\WOW6432Node\ASIO\Pioneer DDJ_SX ASIO"
            };
            foreach (string path in keys)
            {
                using (RegistryKey key = Registry.LocalMachine.OpenSubKey(path))
                {
                    if (key != null)
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private void Append(string text)
        {
            log.AppendText(text + Environment.NewLine);
        }

        private static void OpenUrl(string url)
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }

        private static void SetStatus(Label label, bool ok, string text)
        {
            label.Text = (ok ? "OK    " : "CHECK    ") + text;
            label.ForeColor = ok ? Color.FromArgb(92, 214, 132) : Color.FromArgb(255, 176, 64);
        }

        private static Label MakeLabel(string text, int x, int y, float size, FontStyle style, Color color)
        {
            return new Label
            {
                Text = text,
                Left = x,
                Top = y,
                AutoSize = true,
                Font = new Font("Segoe UI", size, style),
                ForeColor = color,
                BackColor = Color.Transparent
            };
        }

        private static LinkLabel MakeLink(string text, int x, int y)
        {
            return new LinkLabel
            {
                Text = text,
                Left = x,
                Top = y,
                AutoSize = true,
                LinkColor = Color.FromArgb(120, 180, 255),
                ActiveLinkColor = Color.White,
                BackColor = Color.Transparent
            };
        }

        private Panel MakeCard(int x, int y, int width, int height, string number, string title, string body)
        {
            var panel = new Panel
            {
                Left = x,
                Top = y,
                Width = width,
                Height = height,
                BackColor = Color.FromArgb(30, 30, 34)
            };
            panel.Controls.Add(new Label { Text = number, Left = 16, Top = 14, AutoSize = true, Font = new Font("Segoe UI", 14F, FontStyle.Bold), ForeColor = Color.FromArgb(255, 140, 32) });
            panel.Controls.Add(new Label { Text = title, Left = 42, Top = 18, AutoSize = true, Font = new Font("Segoe UI", 12F, FontStyle.Bold), ForeColor = Color.White });
            panel.Controls.Add(new Label
            {
                Text = body,
                Left = 16,
                Top = 54,
                Width = width - 32,
                Height = height - 66,
                ForeColor = Color.FromArgb(190, 190, 196)
            });
            return panel;
        }

        private static Button MakeButton(string text, int x, int y, int width, Color back, Color fore)
        {
            var button = new Button
            {
                Text = text,
                Left = x,
                Top = y,
                Width = width,
                Height = 42,
                FlatStyle = FlatStyle.Flat,
                BackColor = back,
                ForeColor = fore,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold)
            };
            button.FlatAppearance.BorderSize = 0;
            return button;
        }
    }
}
