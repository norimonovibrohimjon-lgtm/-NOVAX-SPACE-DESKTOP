using System;
using System.IO;
using System.Linq;
using System.Drawing;
using System.Diagnostics;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.IO.Compression;
using System.Windows.Forms;
using Microsoft.VisualBasic.FileIO;

namespace NOVAX.Space
{
    public sealed class MainForm : Form
    {
        readonly Color bg = Color.FromArgb(15, 18, 27);
        readonly Color panel = Color.FromArgb(27, 33, 48);
        readonly Color accent = Color.FromArgb(83, 145, 255);
        readonly Color fg = Color.FromArgb(235, 240, 250);
        readonly Color muted = Color.FromArgb(151, 163, 184);
        Panel body, nav;
        Label heading, status;
        ListView files;
        TextBox path, search;
        string current = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);

        public MainForm()
        {
            Text = "NOVAX SPACE";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(900, 600);
            Size = new Size(1160, 740);
            BackColor = bg; ForeColor = fg;
            Font = new Font("Segoe UI", 9F);
            BuildLayout();
            ShowFiles();
        }

        Button MakeButton(string text, int width, EventHandler click)
        {
            var b = new Button { Text = text, Width = width, Height = 34, FlatStyle = FlatStyle.Flat,
                BackColor = panel, ForeColor = fg, Cursor = Cursors.Hand, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold) };
            b.FlatAppearance.BorderSize = 0;
            b.Click += click;
            return b;
        }

        void BuildLayout()
        {
            nav = new Panel { Dock = DockStyle.Left, Width = 210, BackColor = Color.FromArgb(20, 25, 37), Padding = new Padding(16) };
            var logo = new Label { Text = "NOVAX", Font = new Font("Segoe UI", 23, FontStyle.Bold), ForeColor = fg, AutoSize = true, Location = new Point(16, 18) };
            var sub = new Label { Text = "SPACE / DESKTOP", ForeColor = accent, AutoSize = true, Location = new Point(19, 56) };
            nav.Controls.Add(logo); nav.Controls.Add(sub);
            int y = 112;
            AddNav("FILES", y, ShowFiles); y += 48;
            AddNav("STORAGE", y, ShowStorage); y += 48;
            AddNav("DUPLICATES", y, ShowDuplicates); y += 48;
            AddNav("BACKUP", y, ShowBackup); y += 48;
            AddNav("ABOUT", y, ShowAbout);
            Controls.Add(nav);

            var main = new Panel { Dock = DockStyle.Fill, BackColor = bg, Padding = new Padding(26, 20, 26, 18) };
            heading = new Label { Text = "File workspace", Font = new Font("Segoe UI", 21, FontStyle.Bold), ForeColor = fg, Dock = DockStyle.Top, Height = 54 };
            body = new Panel { Dock = DockStyle.Fill, BackColor = bg };
            status = new Label { Dock = DockStyle.Bottom, Height = 26, ForeColor = muted, Text = "Ready", TextAlign = ContentAlignment.MiddleLeft };
            main.Controls.Add(body); main.Controls.Add(status); main.Controls.Add(heading);
            Controls.Add(main);
        }

        void AddNav(string text, int y, Action action)
        {
            var b = MakeButton(text, 174, (s, e) => action());
            b.Location = new Point(0, y); b.TextAlign = ContentAlignment.MiddleLeft;
            nav.Controls.Add(b);
        }

        void Page(string title)
        {
            heading.Text = title;
            body.Controls.Clear();
        }

        void ShowFiles()
        {
            Page("File workspace");
            var bar = new Panel { Dock = DockStyle.Top, Height = 76, BackColor = bg };
            path = new TextBox { Text = current, Location = new Point(0, 5), Width = 570, Height = 28, BackColor = panel, ForeColor = fg, BorderStyle = BorderStyle.FixedSingle, Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right };
            var go = MakeButton("GO", 62, (s,e) => Navigate(path.Text));
            go.Location = new Point(580, 3); go.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            var up = MakeButton("UP", 58, (s,e) => { try { var p = Directory.GetParent(current); if (p != null) Navigate(p.FullName); } catch { } });
            up.Location = new Point(650, 3); up.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            search = new TextBox { Text = "", Location = new Point(0, 43), Width = 330, Height = 26, BackColor = panel, ForeColor = fg, BorderStyle = BorderStyle.FixedSingle };
            search.TextChanged += (s,e) => LoadFiles();
            bar.Controls.Add(path); bar.Controls.Add(go); bar.Controls.Add(up); bar.Controls.Add(search);
            files = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, BackColor = panel, ForeColor = fg, BorderStyle = BorderStyle.None, MultiSelect = false };
            files.Columns.Add("NAME", 400); files.Columns.Add("TYPE", 130); files.Columns.Add("SIZE", 110); files.Columns.Add("MODIFIED", 170);
            files.DoubleClick += (s,e) => OpenSelected();
            var menu = new ContextMenuStrip();
            menu.Items.Add("Open", null, (s,e) => OpenSelected());
            menu.Items.Add("Copy path", null, (s,e) => { if (files.SelectedItems.Count > 0) Clipboard.SetText(files.SelectedItems[0].Tag.ToString()); });
            menu.Items.Add("Rename", null, (s,e) => RenameSelected());
            menu.Items.Add("Move to Recycle Bin", null, (s,e) => RecycleSelected());
            files.ContextMenuStrip = menu;
            body.Controls.Add(files); body.Controls.Add(bar);
            LoadFiles();
        }

        void Navigate(string p)
        {
            if (!Directory.Exists(p)) { MessageBox.Show("Folder not found or access denied."); return; }
            current = Path.GetFullPath(p); if (path != null) path.Text = current; LoadFiles();
        }

        void LoadFiles()
        {
            if (files == null || !Directory.Exists(current)) return;
            files.BeginUpdate(); files.Items.Clear();
            string q = search == null ? "" : search.Text.Trim();
            try
            {
                foreach (var d in new DirectoryInfo(current).GetDirectories().OrderBy(x => x.Name))
                {
                    if (d.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    var i = new ListViewItem("▸  " + d.Name); i.SubItems.Add("Folder"); i.SubItems.Add("—"); i.SubItems.Add(d.LastWriteTime.ToString("yyyy-MM-dd HH:mm")); i.Tag = d.FullName; files.Items.Add(i);
                }
                foreach (var f in new DirectoryInfo(current).GetFiles().OrderBy(x => x.Name))
                {
                    if (f.Name.IndexOf(q, StringComparison.OrdinalIgnoreCase) < 0) continue;
                    var i = new ListViewItem(f.Name); i.SubItems.Add(f.Extension); i.SubItems.Add(Bytes(f.Length)); i.SubItems.Add(f.LastWriteTime.ToString("yyyy-MM-dd HH:mm")); i.Tag = f.FullName; files.Items.Add(i);
                }
                status.Text = files.Items.Count + " items  •  " + current;
            }
            catch (Exception ex) { status.Text = ex.Message; }
            files.EndUpdate();
        }

        void OpenSelected()
        {
            if (files.SelectedItems.Count == 0) return;
            string p = files.SelectedItems[0].Tag.ToString();
            try { if (Directory.Exists(p)) Navigate(p); else Process.Start(p); }
            catch (Exception ex) { MessageBox.Show(ex.Message, "NOVAX SPACE"); }
        }

        void RenameSelected()
        {
            if (files.SelectedItems.Count == 0) return;
            string old = files.SelectedItems[0].Tag.ToString();
            string name = Microsoft.VisualBasic.Interaction.InputBox("Enter a new name:", "Rename", Path.GetFileName(old));
            if (String.IsNullOrWhiteSpace(name)) return;
            try { string target = Path.Combine(Path.GetDirectoryName(old), name); if (Directory.Exists(old)) Directory.Move(old,target); else File.Move(old,target); LoadFiles(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void RecycleSelected()
        {
            if (files.SelectedItems.Count == 0) return;
            string p = files.SelectedItems[0].Tag.ToString();
            if (MessageBox.Show("Move this item to the Recycle Bin?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            try { if (Directory.Exists(p)) FileSystem.DeleteDirectory(p, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin); else FileSystem.DeleteFile(p, UIOption.OnlyErrorDialogs, RecycleOption.SendToRecycleBin); LoadFiles(); }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        void ShowStorage()
        {
            Page("Storage overview");
            var list = new ListView { Dock = DockStyle.Fill, View = View.Details, BackColor = panel, ForeColor = fg, BorderStyle = BorderStyle.None };
            list.Columns.Add("DRIVE", 110); list.Columns.Add("LABEL", 220); list.Columns.Add("TOTAL", 150); list.Columns.Add("USED", 150); list.Columns.Add("FREE", 150);
            foreach (var d in DriveInfo.GetDrives().Where(x => x.IsReady))
            {
                long used = d.TotalSize - d.AvailableFreeSpace;
                var i = new ListViewItem(d.Name); i.SubItems.Add(d.VolumeLabel); i.SubItems.Add(Bytes(d.TotalSize)); i.SubItems.Add(Bytes(used)); i.SubItems.Add(Bytes(d.AvailableFreeSpace)); list.Items.Add(i);
            }
            body.Controls.Add(list);
        }

        void ShowDuplicates()
        {
            Page("Duplicate finder");
            var info = new Label { Text = "Find identical files by SHA-256. Results are report-only; nothing is deleted.", ForeColor = muted, Dock = DockStyle.Top, Height = 38 };
            var box = new TextBox { Text = current, Width = 560, Location = new Point(0, 48), BackColor = panel, ForeColor = fg };
            var go = MakeButton("SCAN", 90, (s,e) => ScanDuplicates(box.Text));
            go.Location = new Point(570, 45);
            body.Controls.Add(info); body.Controls.Add(box); body.Controls.Add(go);
        }

        void ScanDuplicates(string root)
        {
            if (!Directory.Exists(root)) { MessageBox.Show("Folder not found."); return; }
            var result = new List<string>();
            var groups = new Dictionary<string, List<string>>();
            try
            {
                foreach (string f in Directory.EnumerateFiles(root, "*", System.IO.SearchOption.AllDirectories))
                {
                    try
                    {
                        var fi = new FileInfo(f);
                        string key = fi.Length + ":" + Hash(f);
                        if (!groups.ContainsKey(key)) groups[key] = new List<string>();
                        groups[key].Add(f);
                    }
                    catch { }
                }
                foreach (var g in groups.Values.Where(x => x.Count > 1)) result.AddRange(g);
                var view = new ListBox { Dock = DockStyle.Fill, BackColor = panel, ForeColor = fg };
                view.Items.AddRange(result.ToArray());
                body.Controls.Clear(); body.Controls.Add(view);
                status.Text = result.Count + " files in duplicate groups. No files were deleted.";
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        string Hash(string file)
        {
            using (var sha = SHA256.Create())
            using (var stream = File.OpenRead(file))
                return BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", "");
        }

        void ShowBackup()
        {
            Page("Folder backup");
            var source = new TextBox { Text = current, Width = 650, Location = new Point(0, 20), BackColor = panel, ForeColor = fg };
            var dest = new TextBox { Text = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments), "NOVAX-Backup.zip"), Width = 650, Location = new Point(0, 62), BackColor = panel, ForeColor = fg };
            var b = MakeButton("CREATE ZIP", 120, (s,e) => {
                try { if (!Directory.Exists(source.Text)) throw new DirectoryNotFoundException("Source folder not found."); if (File.Exists(dest.Text)) File.Delete(dest.Text); ZipFile.CreateFromDirectory(source.Text, dest.Text, CompressionLevel.Optimal, true); MessageBox.Show("Backup created:\n" + dest.Text); }
                catch (Exception ex) { MessageBox.Show(ex.Message); }
            });
            b.Location = new Point(0, 108);
            body.Controls.Add(new Label { Text = "Source folder", ForeColor = muted, Location = new Point(0, 0), AutoSize = true });
            body.Controls.Add(source);
            body.Controls.Add(new Label { Text = "ZIP destination", ForeColor = muted, Location = new Point(0, 43), AutoSize = true });
            body.Controls.Add(dest); body.Controls.Add(b);
        }

        void ShowAbout()
        {
            Page("About NOVAX SPACE");
            body.Controls.Add(new Label { Text = "NOVAX SPACE  •  PREVIEW 0.1.0\n\nA local-first Windows workspace for files, storage, duplicate checks and backups.\n\nBuilt with C# Windows Forms and .NET Framework 4.8.\n\nENGINEERING TOMORROW", ForeColor = fg, Font = new Font("Segoe UI", 12), AutoSize = true, Location = new Point(8, 18) });
        }

        static string Bytes(long n)
        {
            string[] u = { "B", "KB", "MB", "GB", "TB" }; double v = n; int i = 0;
            while (v >= 1024 && i < u.Length - 1) { v /= 1024; i++; }
            return v.ToString("0.##") + " " + u[i];
        }
    }
}
