// Splitter GUI - splits a large file into fixed-size .pkgpart chunks.
// Output naming matches the CLI splitter: <name>_001.pkgpart, <name>_002.pkgpart, ...
// Chunk size is in MB where 1 MB = 1,000,000 bytes (same as the CLI).

using System;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: System.Reflection.AssemblyTitle("Splitter")]
[assembly: System.Reflection.AssemblyProduct("Splitter")]
[assembly: System.Reflection.AssemblyDescription("Split large files into fixed-size .pkgpart chunks")]
[assembly: System.Reflection.AssemblyCompany("Diaa Eldin Atya")]
[assembly: System.Reflection.AssemblyCopyright("© 2026 Diaa Eldin Atya")]
[assembly: System.Reflection.AssemblyVersion("1.0.0.0")]
[assembly: System.Reflection.AssemblyFileVersion("1.0.0.0")]

namespace SplitterGui
{
    static class AppInfo
    {
        public const string Name = "Splitter";
        public const string Version = "1.0.0";
        public const string Author = "Diaa Eldin Atya";
        public const string Email = "diaa2.eldin.atya@gmail.com";
        public const string GitHubUser = "CodewithD2";
        public const string GitHubProfile = "https://github.com/CodewithD2";
        public const string RepoUrl = "https://github.com/CodewithD2/splitter-gui";

        static Icon icon;

        // The .ico is embedded at build time (-resource:assets\splitter.ico,SplitterGui.splitter.ico)
        public static Icon AppIcon
        {
            get
            {
                if (icon == null)
                {
                    using (var s = typeof(AppInfo).Assembly.GetManifestResourceStream("SplitterGui.splitter.ico"))
                        icon = s != null ? new Icon(s) : SystemIcons.Application;
                }
                return icon;
            }
        }

        // Big logo for the About box. Loaded from an embedded PNG because .NET Framework
        // can't read the PNG-compressed 256px frame inside the .ico.
        public static Bitmap Logo()
        {
            var s = typeof(AppInfo).Assembly.GetManifestResourceStream("SplitterGui.icon.png");
            if (s == null) return SystemIcons.Application.ToBitmap();
            using (s) using (var img = Image.FromStream(s)) return new Bitmap(img);
        }

        public static void Open(string url)
        {
            try { Process.Start(url); } catch { }
        }
    }

    sealed class AboutForm : Form
    {
        public AboutForm()
        {
            Text = "حول البرنامج";
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 10f);
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterParent;
            Icon = AppInfo.AppIcon;
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            Padding = new Padding(22, 18, 22, 14);
            BackColor = Color.White;

            var col = new FlowLayoutPanel
            {
                FlowDirection = FlowDirection.TopDown,
                AutoSize = true,
                WrapContents = false,
                Dock = DockStyle.Fill,
            };

            var logo = new PictureBox
            {
                Image = AppInfo.Logo(),
                SizeMode = PictureBoxSizeMode.Zoom,
                Size = new Size(96, 96),
                Anchor = AnchorStyles.None,
                Margin = new Padding(0, 0, 0, 6),
            };
            col.Controls.Add(Centered(logo));

            col.Controls.Add(Centered(new Label
            {
                Text = AppInfo.Name,
                Font = new Font("Segoe UI Semibold", 18f),
                AutoSize = true,
                ForeColor = Color.FromArgb(49, 46, 129),
            }));
            col.Controls.Add(Centered(new Label
            {
                Text = "الإصدار ‎" + AppInfo.Version,
                AutoSize = true,
                ForeColor = Color.DimGray,
            }));
            col.Controls.Add(Centered(new Label
            {
                Text = "برنامج بسيط لتقسيم الملفات الكبيرة لأجزاء بحجم ثابت (‎.pkgpart‎)",
                AutoSize = true,
                Margin = new Padding(3, 10, 3, 14),
            }));

            col.Controls.Add(Row("البرمجة:", new Label { Text = AppInfo.Author, AutoSize = true, Font = new Font(Font, FontStyle.Bold) }));
            col.Controls.Add(Row("GitHub:", Link("@" + AppInfo.GitHubUser, AppInfo.GitHubProfile)));
            col.Controls.Add(Row("الإيميل:", Link(AppInfo.Email, "mailto:" + AppInfo.Email)));
            col.Controls.Add(Row("الكود:", Link("splitter-gui", AppInfo.RepoUrl)));

            var ok = new Button { Text = "تمام", AutoSize = true, DialogResult = DialogResult.OK, Margin = new Padding(3, 16, 3, 3), Padding = new Padding(14, 0, 14, 0) };
            col.Controls.Add(Centered(ok));
            AcceptButton = CancelButton = ok;

            Controls.Add(col);
        }

        // A full-width cell so the child sits in the middle of the dialog
        static Control Centered(Control c)
        {
            var p = new TableLayoutPanel { ColumnCount = 1, AutoSize = true, Dock = DockStyle.Top, Margin = new Padding(0), MinimumSize = new Size(420, 0) };
            p.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
            c.Anchor = AnchorStyles.None;
            p.Controls.Add(c, 0, 0);
            return p;
        }

        static Control Row(string caption, Control value)
        {
            var p = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0, 2, 0, 2) };
            p.Controls.Add(new Label { Text = caption, AutoSize = true, Width = 80, MinimumSize = new Size(80, 0), ForeColor = Color.DimGray });
            p.Controls.Add(value);
            return p;
        }

        static LinkLabel Link(string text, string url)
        {
            var l = new LinkLabel { Text = text, AutoSize = true, RightToLeft = RightToLeft.No, LinkColor = Color.FromArgb(79, 70, 229) };
            l.LinkClicked += delegate { AppInfo.Open(url); };
            return l;
        }
    }

    static class Program
    {
        [DllImport("user32.dll")]
        static extern bool SetProcessDPIAware();

        [STAThread]
        static void Main(string[] args)
        {
            try { SetProcessDPIAware(); } catch { }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm(args.Length > 0 ? args[0] : null));
        }
    }

    sealed class SplitProgress
    {
        public long Done;
        public long Total;
        public int Part;
        public int PartCount;
    }

    static class Splitter
    {
        public const long MB = 1000L * 1000L;

        public static string PartName(string baseName, int partNum)
        {
            return baseName + "_" + partNum.ToString("D3") + ".pkgpart";
        }

        public static int PartCount(long fileSize, long chunkBytes)
        {
            if (fileSize == 0) return 0;
            return (int)((fileSize + chunkBytes - 1) / chunkBytes);
        }

        // Splits the file; returns the number of parts written.
        // On cancel, deletes the part that was being written and rethrows.
        public static int Split(string inputPath, string outDir, long chunkBytes,
                                IProgress<SplitProgress> progress, CancellationToken ct)
        {
            string baseName = Path.GetFileNameWithoutExtension(inputPath);
            var buffer = new byte[4 * 1024 * 1024];
            var info = new SplitProgress();

            using (var input = new FileStream(inputPath, FileMode.Open, FileAccess.Read,
                                              FileShare.Read, buffer.Length, FileOptions.SequentialScan))
            {
                info.Total = input.Length;
                info.PartCount = PartCount(input.Length, chunkBytes);
                var lastReport = Stopwatch.StartNew();
                int part = 0;

                while (input.Position < input.Length)
                {
                    part++;
                    info.Part = part;
                    string partPath = Path.Combine(outDir, PartName(baseName, part));
                    try
                    {
                        using (var output = new FileStream(partPath, FileMode.Create, FileAccess.Write,
                                                           FileShare.None, buffer.Length))
                        {
                            long written = 0;
                            while (written < chunkBytes)
                            {
                                ct.ThrowIfCancellationRequested();
                                int want = (int)Math.Min(buffer.Length, chunkBytes - written);
                                int read = input.Read(buffer, 0, want);
                                if (read <= 0) break;
                                output.Write(buffer, 0, read);
                                written += read;
                                info.Done += read;

                                if (lastReport.ElapsedMilliseconds >= 200)
                                {
                                    progress.Report(Snapshot(info));
                                    lastReport.Restart();
                                }
                            }
                        }
                    }
                    catch
                    {
                        TryDelete(partPath);
                        throw;
                    }
                }

                progress.Report(Snapshot(info));
                return part;
            }
        }

        static SplitProgress Snapshot(SplitProgress p)
        {
            return new SplitProgress { Done = p.Done, Total = p.Total, Part = p.Part, PartCount = p.PartCount };
        }

        static void TryDelete(string path)
        {
            try { if (File.Exists(path)) File.Delete(path); } catch { }
        }
    }

    sealed class MainForm : Form
    {
        readonly TextBox fileBox = new TextBox();
        readonly Button fileBtn = new Button();
        readonly Label fileInfo = new Label();
        readonly NumericUpDown sizeBox = new NumericUpDown();
        readonly ComboBox presetBox = new ComboBox();
        readonly TextBox outBox = new TextBox();
        readonly Button outBtn = new Button();
        readonly Label partsInfo = new Label();
        readonly ProgressBar bar = new ProgressBar();
        readonly Label statusLabel = new Label();
        readonly Button startBtn = new Button();
        readonly Button cancelBtn = new Button();
        readonly Button openBtn = new Button();

        CancellationTokenSource cts;
        bool outDirAuto = true;
        bool running;

        static readonly string[] PresetNames = { "1 GB", "2 GB", "3 GB", "4 GB", "15 GB" };
        static readonly int[] PresetMb = { 1000, 2000, 3000, 4000, 15000 };

        public MainForm(string initialFile)
        {
            Text = "Splitter - تقسيم الملفات الكبيرة";
            Icon = AppInfo.AppIcon;
            KeyPreview = true;
            KeyDown += (s, e) => { if (e.KeyCode == Keys.F1) { ShowAbout(); e.Handled = true; } };
            RightToLeft = RightToLeft.Yes;
            RightToLeftLayout = true;
            Font = new Font("Segoe UI", 10f);
            AutoScaleMode = AutoScaleMode.Dpi;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            AllowDrop = true;
            Padding = new Padding(14);
            AutoSize = true;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;

            var grid = new TableLayoutPanel
            {
                ColumnCount = 3,
                AutoSize = true,
                Dock = DockStyle.Fill,
            };
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 430));
            grid.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));

            // Row: input file
            grid.Controls.Add(MakeLabel("الملف:"), 0, 0);
            fileBox.Dock = DockStyle.Fill;
            fileBox.ReadOnly = true;
            fileBox.RightToLeft = RightToLeft.No;
            fileBox.TabStop = false;
            grid.Controls.Add(fileBox, 1, 0);
            fileBtn.Text = "اختيار...";
            fileBtn.AutoSize = true;
            fileBtn.Click += delegate { PickFile(); };
            grid.Controls.Add(fileBtn, 2, 0);

            fileInfo.AutoSize = true;
            fileInfo.ForeColor = Color.DimGray;
            fileInfo.Text = "اختار ملف أو اسحبه وارميه هنا";
            grid.Controls.Add(fileInfo, 1, 1);

            // Row: chunk size
            grid.Controls.Add(MakeLabel("حجم الجزء:"), 0, 2);
            var sizeRow = new FlowLayoutPanel { AutoSize = true, WrapContents = false, Margin = new Padding(0) };
            sizeBox.Minimum = 1;
            sizeBox.Maximum = 1000000;
            sizeBox.Value = 3000;
            sizeBox.ThousandsSeparator = true;
            sizeBox.Width = 110;
            sizeBox.RightToLeft = RightToLeft.No;
            sizeBox.ValueChanged += delegate { SyncPreset(); UpdateInfo(); };
            sizeRow.Controls.Add(sizeBox);
            sizeRow.Controls.Add(new Label { Text = "MB", AutoSize = true, Margin = new Padding(4, 7, 12, 0) });
            presetBox.DropDownStyle = ComboBoxStyle.DropDownList;
            presetBox.Items.AddRange(PresetNames);
            presetBox.Items.Add("مخصص");
            presetBox.Width = 100;
            presetBox.RightToLeft = RightToLeft.No;
            presetBox.SelectedIndexChanged += delegate
            {
                int i = presetBox.SelectedIndex;
                if (i >= 0 && i < PresetMb.Length) sizeBox.Value = PresetMb[i];
            };
            sizeRow.Controls.Add(presetBox);
            grid.Controls.Add(sizeRow, 1, 2);
            grid.SetColumnSpan(sizeRow, 2);

            // Row: output folder
            grid.Controls.Add(MakeLabel("حفظ في:"), 0, 3);
            outBox.Dock = DockStyle.Fill;
            outBox.ReadOnly = true;
            outBox.RightToLeft = RightToLeft.No;
            outBox.TabStop = false;
            grid.Controls.Add(outBox, 1, 3);
            outBtn.Text = "تغيير...";
            outBtn.AutoSize = true;
            outBtn.Click += delegate { PickOutDir(); };
            grid.Controls.Add(outBtn, 2, 3);

            partsInfo.AutoSize = true;
            partsInfo.ForeColor = Color.DimGray;
            grid.Controls.Add(partsInfo, 1, 4);
            grid.SetColumnSpan(partsInfo, 2);

            // Row: progress
            bar.Dock = DockStyle.Fill;
            bar.Height = 22;
            bar.Maximum = 1000;
            bar.Margin = new Padding(3, 12, 3, 3);
            grid.Controls.Add(bar, 0, 5);
            grid.SetColumnSpan(bar, 3);

            statusLabel.AutoSize = true;
            statusLabel.Text = "جاهز";
            grid.Controls.Add(statusLabel, 0, 6);
            grid.SetColumnSpan(statusLabel, 3);

            // Row: buttons
            var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Fill, Margin = new Padding(0, 10, 0, 0) };
            startBtn.Text = "ابدأ التقسيم";
            startBtn.AutoSize = true;
            startBtn.Padding = new Padding(10, 2, 10, 2);
            startBtn.Font = new Font(Font, FontStyle.Bold);
            startBtn.Click += async delegate { await StartSplit(); };
            cancelBtn.Text = "إلغاء";
            cancelBtn.AutoSize = true;
            cancelBtn.Enabled = false;
            cancelBtn.Click += delegate { if (cts != null) { cts.Cancel(); cancelBtn.Enabled = false; } };
            openBtn.Text = "فتح الفولدر";
            openBtn.AutoSize = true;
            openBtn.Enabled = false;
            openBtn.Click += delegate { if (Directory.Exists(outBox.Text)) Process.Start("explorer.exe", "\"" + outBox.Text + "\""); };
            buttons.Controls.Add(startBtn);
            buttons.Controls.Add(cancelBtn);
            buttons.Controls.Add(openBtn);
            var aboutLink = new LinkLabel
            {
                Text = "حول البرنامج",
                AutoSize = true,
                Margin = new Padding(24, 9, 3, 3),
                LinkColor = Color.FromArgb(79, 70, 229),
            };
            aboutLink.LinkClicked += delegate { ShowAbout(); };
            buttons.Controls.Add(aboutLink);
            grid.Controls.Add(buttons, 0, 7);
            grid.SetColumnSpan(buttons, 3);

            Controls.Add(grid);
            AcceptButton = startBtn;

            DragEnter += (s, e) =>
            {
                e.Effect = !running && e.Data.GetDataPresent(DataFormats.FileDrop) ? DragDropEffects.Copy : DragDropEffects.None;
            };
            DragDrop += (s, e) =>
            {
                var files = e.Data.GetData(DataFormats.FileDrop) as string[];
                if (files != null && files.Length > 0 && File.Exists(files[0])) SetFile(files[0]);
            };
            FormClosing += (s, e) =>
            {
                if (!running) return;
                if (MessageBox.Show(this, "التقسيم شغال. توقفه وتقفل؟", "Splitter", MessageBoxButtons.YesNo,
                        MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2, RtlOptions) == DialogResult.Yes)
                {
                    if (cts != null) cts.Cancel();
                }
                else e.Cancel = true;
            };

            SyncPreset();
            UpdateInfo();
            if (initialFile != null && File.Exists(initialFile)) SetFile(initialFile);
        }

        void ShowAbout()
        {
            using (var f = new AboutForm()) f.ShowDialog(this);
        }

        static MessageBoxOptions RtlOptions
        {
            get { return MessageBoxOptions.RightAlign | MessageBoxOptions.RtlReading; }
        }

        static Label MakeLabel(string text)
        {
            return new Label { Text = text, AutoSize = true, Anchor = AnchorStyles.Right | AnchorStyles.Left, Margin = new Padding(3, 7, 8, 3) };
        }

        long ChunkBytes { get { return (long)sizeBox.Value * Splitter.MB; } }

        void SyncPreset()
        {
            int idx = Array.IndexOf(PresetMb, (int)sizeBox.Value);
            presetBox.SelectedIndex = idx >= 0 ? idx : PresetNames.Length;
        }

        void PickFile()
        {
            using (var dlg = new OpenFileDialog { Title = "اختار الملف اللي عايز تقسمه", Filter = "كل الملفات|*.*|PKG|*.pkg" })
            {
                if (dlg.ShowDialog(this) == DialogResult.OK) SetFile(dlg.FileName);
            }
        }

        void PickOutDir()
        {
            using (var dlg = new FolderBrowserDialog { Description = "اختار فولدر حفظ الأجزاء", ShowNewFolderButton = true })
            {
                if (Directory.Exists(outBox.Text)) dlg.SelectedPath = outBox.Text;
                if (dlg.ShowDialog(this) == DialogResult.OK)
                {
                    outBox.Text = dlg.SelectedPath;
                    outDirAuto = false;
                    UpdateInfo();
                }
            }
        }

        void SetFile(string path)
        {
            fileBox.Text = path;
            if (outDirAuto) outBox.Text = Path.Combine(Path.GetDirectoryName(path), "parts");
            bar.Value = 0;
            statusLabel.Text = "جاهز";
            openBtn.Enabled = false;
            UpdateInfo();
            ActiveControl = startBtn;
        }

        void UpdateInfo()
        {
            if (!File.Exists(fileBox.Text))
            {
                partsInfo.Text = "";
                startBtn.Enabled = false;
                return;
            }
            long size = new FileInfo(fileBox.Text).Length;
            fileInfo.Text = "الحجم: " + FormatSize(size) + "  (‎" + size.ToString("N0") + "‎ بايت)";
            int count = Splitter.PartCount(size, ChunkBytes);
            string text = "هيتقسم لـ " + count + " جزء";
            long free = FreeSpace(outBox.Text);
            if (free >= 0) text += "  •  المساحة الفاضية: " + FormatSize(free);
            partsInfo.Text = text;
            partsInfo.ForeColor = free >= 0 && free < size ? Color.Firebrick : Color.DimGray;
            startBtn.Enabled = !running && size > 0;
        }

        static long FreeSpace(string dir)
        {
            try
            {
                string root = Path.GetPathRoot(Path.GetFullPath(dir));
                return new DriveInfo(root).AvailableFreeSpace;
            }
            catch { return -1; }
        }

        // Wrapped in left-to-right marks so "2.5 GB" isn't flipped inside Arabic text.
        static string FormatSize(double bytes)
        {
            string s;
            if (bytes >= 1e9) s = (bytes / 1e9).ToString("0.##") + " GB";
            else if (bytes >= 1e6) s = (bytes / 1e6).ToString("0.#") + " MB";
            else if (bytes >= 1e3) s = (bytes / 1e3).ToString("0") + " KB";
            else s = bytes.ToString("0") + " B";
            return "‎" + s + "‎";
        }

        static string FormatTime(double seconds)
        {
            if (double.IsNaN(seconds) || double.IsInfinity(seconds) || seconds < 0) return "--";
            var t = TimeSpan.FromSeconds(Math.Round(seconds));
            return t.TotalHours >= 1 ? t.ToString(@"h\:mm\:ss") : t.ToString(@"m\:ss");
        }

        async Task StartSplit()
        {
            string input = fileBox.Text;
            string outDir = outBox.Text;
            long chunk = ChunkBytes;
            if (!File.Exists(input)) return;

            long size = new FileInfo(input).Length;
            int count = Splitter.PartCount(size, chunk);
            string baseName = Path.GetFileNameWithoutExtension(input);

            // Free space check: the parts together need as much space as the original file.
            long free = FreeSpace(outDir);
            if (free >= 0 && free < size)
            {
                MessageBox.Show(this,
                    "المساحة مش كفاية.\n\nمحتاج: " + FormatSize(size) + "\nالفاضي: " + FormatSize(free) +
                    "\n\nفضّي مساحة أو اختار فولدر على درايف تاني.",
                    "Splitter", MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, RtlOptions);
                return;
            }

            try { Directory.CreateDirectory(outDir); }
            catch (Exception ex)
            {
                MessageBox.Show(this, "مش قادر أعمل الفولدر:\n" + ex.Message, "Splitter",
                    MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, RtlOptions);
                return;
            }

            if (File.Exists(Path.Combine(outDir, Splitter.PartName(baseName, 1))))
            {
                if (MessageBox.Show(this, "فيه أجزاء قديمة بنفس الاسم في الفولدر ده. أكتب فوقها؟", "Splitter",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2, RtlOptions) != DialogResult.Yes)
                    return;
            }

            SetRunning(true);
            cts = new CancellationTokenSource();
            var token = cts.Token;
            var clock = Stopwatch.StartNew();

            var progress = new Progress<SplitProgress>(p =>
            {
                double frac = p.Total > 0 ? (double)p.Done / p.Total : 1;
                bar.Value = (int)Math.Round(frac * bar.Maximum);
                double secs = clock.Elapsed.TotalSeconds;
                double speed = secs > 0 ? p.Done / secs : 0;
                double eta = speed > 0 ? (p.Total - p.Done) / speed : double.NaN;
                statusLabel.Text = string.Format("{0:0.0}%  •  جزء {1} من {2}  •  {3}/ث  •  فاضل {4}",
                    frac * 100, p.Part, p.PartCount, FormatSize(speed), FormatTime(eta));
            });

            try
            {
                int written = await Task.Run(() => Splitter.Split(input, outDir, chunk, progress, token));
                bar.Value = bar.Maximum;
                statusLabel.Text = "خلص ✔  اتقسم لـ " + written + " جزء في " + FormatTime(clock.Elapsed.TotalSeconds);
                openBtn.Enabled = true;
            }
            catch (OperationCanceledException)
            {
                statusLabel.Text = "اتلغى. الأجزاء اللي خلصت لسه موجودة في الفولدر.";
                openBtn.Enabled = true;
            }
            catch (Exception ex)
            {
                statusLabel.Text = "حصل خطأ";
                MessageBox.Show(this, "حصل خطأ أثناء التقسيم:\n" + ex.Message, "Splitter",
                    MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, RtlOptions);
            }
            finally
            {
                cts.Dispose();
                cts = null;
                SetRunning(false);
            }
        }

        void SetRunning(bool value)
        {
            running = value;
            fileBtn.Enabled = outBtn.Enabled = sizeBox.Enabled = presetBox.Enabled = !value;
            cancelBtn.Enabled = value;
            UpdateInfo();
        }
    }
}
