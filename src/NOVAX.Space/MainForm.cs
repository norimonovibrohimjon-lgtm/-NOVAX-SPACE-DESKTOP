using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Management;
using System.Text;
using System.Windows.Forms;
using Microsoft.Win32;

namespace NOVAX.Space
{
    public sealed class MainForm : Form
    {
        private readonly Color background = Color.FromArgb(13, 17, 26);
        private readonly Color sidebar = Color.FromArgb(19, 25, 37);
        private readonly Color surface = Color.FromArgb(27, 35, 51);
        private readonly Color surface2 = Color.FromArgb(35, 45, 64);
        private readonly Color accent = Color.FromArgb(80, 150, 255);
        private readonly Color textColor = Color.FromArgb(235, 241, 250);
        private readonly Color muted = Color.FromArgb(151, 164, 185);
        private Panel content;
        private Label pageTitle;
        private Label footer;
        private List<DiagnosticEvent> lastEvents = new List<DiagnosticEvent>();
        private List<string> lastDriverIssues = new List<string>();
        private List<string> lastStartup = new List<string>();

        public MainForm()
        {
            Text = "NOVAX PC LAB";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(980, 650);
            Size = new Size(1220, 790);
            BackColor = background;
            ForeColor = textColor;
            Font = new Font("Segoe UI", 9F);
            BuildShell();
            ShowDashboard();
        }

        private void BuildShell()
        {
            var side = new Panel { Dock = DockStyle.Left, Width = 224, BackColor = sidebar, Padding = new Padding(16) };
            var logo = new Label { Text = "NOVAX", Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = textColor, AutoSize = true, Location = new Point(17, 18) };
            var product = new Label { Text = "PC LAB  /  DIAGNOSTICS", Font = new Font("Segoe UI", 8.5F, FontStyle.Bold), ForeColor = accent, AutoSize = true, Location = new Point(20, 58) };
            side.Controls.Add(logo);
            side.Controls.Add(product);

            int y = 118;
            AddNav(side, "OVERVIEW", y, ShowDashboard); y += 48;
            AddNav(side, "EVENT LOG", y, ShowEvents); y += 48;
            AddNav(side, "DEVICE ERRORS", y, ShowDevices); y += 48;
            AddNav(side, "STARTUP APPS", y, ShowStartup); y += 48;
            AddNav(side, "STORAGE", y, ShowStorage); y += 48;
            AddNav(side, "EXPORT REPORT", y, ShowReport);

            var sideNote = new Label
            {
                Text = "READ-ONLY CHECKS\nNo registry edits.\nNo automatic deletion.",
                ForeColor = muted,
                Font = new Font("Segoe UI", 8F),
                AutoSize = true,
                Location = new Point(18, 620)
            };
            sideNote.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
            side.Controls.Add(sideNote);
            Controls.Add(side);

            var main = new Panel { Dock = DockStyle.Fill, BackColor = background, Padding = new Padding(28, 22, 28, 18) };
            pageTitle = new Label { Dock = DockStyle.Top, Height = 54, ForeColor = textColor, Font = new Font("Segoe UI", 21F, FontStyle.Bold), Text = "System overview" };
            content = new Panel { Dock = DockStyle.Fill, BackColor = background, AutoScroll = true };
            footer = new Label { Dock = DockStyle.Bottom, Height = 28, ForeColor = muted, TextAlign = ContentAlignment.MiddleLeft, Text = "Ready  •  Local diagnostics only" };
            main.Controls.Add(content);
            main.Controls.Add(footer);
            main.Controls.Add(pageTitle);
            Controls.Add(main);
        }

        private void AddNav(Panel side, string text, int y, Action action)
        {
            var button = new Button
            {
                Text = text,
                Location = new Point(0, y),
                Size = new Size(190, 38),
                FlatStyle = FlatStyle.Flat,
                BackColor = sidebar,
                ForeColor = textColor,
                TextAlign = ContentAlignment.MiddleLeft,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            button.FlatAppearance.BorderSize = 0;
            button.FlatAppearance.MouseOverBackColor = surface2;
            button.Click += (s, e) => action();
            side.Controls.Add(button);
        }

        private Button MakeButton(string title, int width, EventHandler handler)
        {
            var b = new Button
            {
                Text = title,
                Width = width,
                Height = 36,
                FlatStyle = FlatStyle.Flat,
                BackColor = surface2,
                ForeColor = textColor,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += handler;
            return b;
        }

        private void SetPage(string title)
        {
            pageTitle.Text = title;
            content.Controls.Clear();
        }

        private Label TextLabel(string value, int x, int y, int width, int height, float size, bool bold, Color color)
        {
            return new Label
            {
                Text = value,
                Location = new Point(x, y),
                Size = new Size(width, height),
                ForeColor = color,
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                AutoEllipsis = true
            };
        }

        private Panel MakeCard(string title, string value, string detail, int x, int y, int width)
        {
            var card = new Panel { Location = new Point(x, y), Size = new Size(width, 118), BackColor = surface };
            card.Controls.Add(TextLabel(title.ToUpperInvariant(), 16, 13, width - 32, 20, 8F, true, muted));
            card.Controls.Add(TextLabel(value, 16, 38, width - 32, 34, 17F, true, textColor));
            card.Controls.Add(TextLabel(detail, 16, 79, width - 32, 24, 8.5F, false, muted));
            return card;
        }

        private void ShowDashboard()
        {
            SetPage("System overview");
            Cursor = Cursors.WaitCursor;
            try
            {
                string os = WmiFirst("SELECT Caption FROM Win32_OperatingSystem", "Caption", "Windows");
                string cpu = WmiFirst("SELECT Name FROM Win32_Processor", "Name", "CPU unavailable");
                string gpu = WmiFirst("SELECT Name FROM Win32_VideoController", "Name", "GPU unavailable");
                string memory = GetMemoryText();
                string computer = Environment.MachineName;
                string arch = Environment.Is64BitOperatingSystem ? "64-bit OS" : "32-bit OS";
                DriveSummary drive = GetDriveSummary();

                content.Controls.Add(MakeCard("Operating system", Trim(os, 25), arch + "  •  " + Environment.OSVersion.VersionString, 0, 0, 270));
                content.Controls.Add(MakeCard("Processor", Trim(cpu, 26), Environment.ProcessorCount + " logical processor(s)", 286, 0, 270));
                content.Controls.Add(MakeCard("Memory", memory, "Installed physical memory", 572, 0, 230));
                content.Controls.Add(MakeCard("Graphics", Trim(gpu, 25), "First detected display adapter", 0, 134, 420));
                content.Controls.Add(MakeCard("Storage", drive.TotalText, drive.FreeText + " free across ready drives", 436, 134, 366));

                content.Controls.Add(TextLabel("DEVICE", 0, 280, 150, 22, 8F, true, muted));
                content.Controls.Add(TextLabel(computer, 0, 303, 350, 28, 13F, true, textColor));
                content.Controls.Add(TextLabel("Last scan: not yet run. Open Event Log and Device Errors to inspect Windows warnings.", 0, 342, 780, 35, 9F, false, muted));

                var refresh = MakeButton("REFRESH SYSTEM INFO", 190, (s, e) => ShowDashboard());
                refresh.Location = new Point(0, 400);
                content.Controls.Add(refresh);
                footer.Text = "Overview loaded  •  Data read from Windows system information";
            }
            catch (Exception ex)
            {
                content.Controls.Add(TextLabel("Could not load all system details: " + ex.Message, 0, 10, 760, 80, 10F, false, Color.Orange));
            }
            finally { Cursor = Cursors.Default; }
        }

        private void ShowEvents()
        {
            SetPage("Windows event log");
            content.Controls.Add(TextLabel("Recent System warnings and errors help identify unexpected shutdowns, driver resets and hardware reports.", 0, 0, 820, 42, 9F, false, muted));
            var scan = MakeButton("SCAN LAST 14 DAYS", 170, (s, e) => ScanEvents());
            scan.Location = new Point(0, 52);
            content.Controls.Add(scan);
            var list = CreateList(new[] { "TIME", "LEVEL", "SOURCE", "EVENT ID", "SUMMARY" }, new[] { 145, 85, 150, 85, 390 });
            list.Name = "eventList";
            list.Location = new Point(0, 102);
            list.Size = new Size(850, 470);
            content.Controls.Add(list);
            if (lastEvents.Count > 0) FillEventList(list, lastEvents);
            footer.Text = "Event Log reads Windows System events; administrator rights may reveal more entries.";
        }

        private void ScanEvents()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var found = new List<DiagnosticEvent>();
                using (var log = new EventLog("System"))
                {
                    foreach (EventLogEntry entry in log.Entries)
                    {
                        try
                        {
                            if (entry.TimeGenerated < DateTime.Now.AddDays(-14)) continue;
                            if (entry.EntryType != EventLogEntryType.Error && entry.EntryType != EventLogEntryType.Warning) continue;
                            string source = entry.Source ?? "";
                            long id = entry.InstanceId & 0xFFFF;
                            if (!IsRelevantSource(source, id)) continue;
                            string message = SafeMessage(entry.Message);
                            found.Add(new DiagnosticEvent
                            {
                                Time = entry.TimeGenerated,
                                Level = entry.EntryType.ToString(),
                                Source = source,
                                Id = id,
                                Message = message,
                                Explanation = ExplainEvent(source, id)
                            });
                        }
                        catch { }
                    }
                }
                lastEvents = found.OrderByDescending(x => x.Time).Take(120).ToList();
                ShowEvents();
                var list = content.Controls.OfType<ListView>().FirstOrDefault(x => x.Name == "eventList");
                if (list != null) FillEventList(list, lastEvents);
                footer.Text = "Scan complete  •  " + lastEvents.Count + " relevant warning/error event(s) found";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Windows event log could not be read.\n" + ex.Message, "NOVAX PC LAB", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { Cursor = Cursors.Default; }
        }

        private bool IsRelevantSource(string source, long id)
        {
            string s = source.ToLowerInvariant();
            return s.Contains("whea") || s.Contains("kernel-power") || s.Contains("display") ||
                   s.Contains("disk") || s.Contains("storahci") || s.Contains("ntfs") ||
                   s.Contains("volmgr") || s.Contains("bugcheck") || id == 41 || id == 18 ||
                   id == 4101 || id == 7 || id == 51 || id == 55 || id == 1001;
        }

        private string ExplainEvent(string source, long id)
        {
            string s = source.ToLowerInvariant();
            if (id == 41 && s.Contains("kernel-power")) return "Windows detected that the previous shutdown was not clean.";
            if (id == 18 && s.Contains("whea")) return "Windows Hardware Error Architecture reported a hardware-level error.";
            if (id == 4101 || s.Contains("display")) return "A display driver or graphics device reported a timeout or recovery.";
            if (s.Contains("disk") || s.Contains("ntfs") || id == 7 || id == 51 || id == 55)
                return "A storage or file-system warning was recorded. Check the full message and back up important files.";
            if (id == 1001 || s.Contains("bugcheck")) return "Windows recorded a system bugcheck report.";
            return "Windows recorded a warning or error. Review the event details.";
        }

        private void FillEventList(ListView list, List<DiagnosticEvent> events)
        {
            list.BeginUpdate();
            list.Items.Clear();
            foreach (var ev in events)
            {
                var item = new ListViewItem(ev.Time.ToString("yyyy-MM-dd HH:mm"));
                item.SubItems.Add(ev.Level);
                item.SubItems.Add(ev.Source);
                item.SubItems.Add(ev.Id.ToString());
                item.SubItems.Add(Trim(ev.Explanation, 95));
                item.Tag = ev;
                list.Items.Add(item);
            }
            list.DoubleClick += (s, e) =>
            {
                if (list.SelectedItems.Count == 0) return;
                var ev = list.SelectedItems[0].Tag as DiagnosticEvent;
                if (ev == null) return;
                MessageBox.Show(ev.Explanation + "\n\n" + ev.Source + " / " + ev.Id +
                    "\n" + ev.Time.ToString("yyyy-MM-dd HH:mm:ss") + "\n\n" + ev.Message,
                    "Event details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };
            list.EndUpdate();
        }

        private void ShowDevices()
        {
            SetPage("Device and driver errors");
            content.Controls.Add(TextLabel("Checks Plug and Play device status through Windows Management Instrumentation (WMI). No drivers are changed.", 0, 0, 840, 42, 9F, false, muted));
            var scan = MakeButton("CHECK DEVICES", 150, (s, e) => ScanDevices());
            scan.Location = new Point(0, 52);
            content.Controls.Add(scan);
            var list = CreateList(new[] { "DEVICE", "STATUS CODE", "DEVICE STATUS" }, new[] { 350, 120, 380 });
            list.Name = "deviceList";
            list.Location = new Point(0, 102);
            list.Size = new Size(850, 470);
            content.Controls.Add(list);
            if (lastDriverIssues.Count > 0)
                foreach (string issue in lastDriverIssues) list.Items.Add(new ListViewItem(issue.Split('|')));
            footer.Text = "Device scan is read-only. A status code is a clue, not a diagnosis by itself.";
        }

        private void ScanDevices()
        {
            Cursor = Cursors.WaitCursor;
            try
            {
                var issues = new List<string>();
                using (var searcher = new ManagementObjectSearcher("SELECT Name, ConfigManagerErrorCode FROM Win32_PnPEntity WHERE ConfigManagerErrorCode <> 0"))
                using (var results = searcher.Get())
                {
                    foreach (ManagementObject item in results)
                    using (item)
                    {
                        string name = Convert.ToString(item["Name"]);
                        string code = Convert.ToString(item["ConfigManagerErrorCode"]);
                        issues.Add((String.IsNullOrWhiteSpace(name) ? "Unknown device" : name) + "|" + code + "|" + DeviceCodeExplanation(code));
                    }
                }
                lastDriverIssues = issues;
                ShowDevices();
                var list = content.Controls.OfType<ListView>().FirstOrDefault(x => x.Name == "deviceList");
                if (list != null)
                    foreach (string issue in issues)
                        list.Items.Add(new ListViewItem(issue.Split('|')));
                footer.Text = "Device scan complete  •  " + issues.Count + " device issue(s) reported by Windows";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Device status query failed.\n" + ex.Message, "NOVAX PC LAB", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally { Cursor = Cursors.Default; }
        }

        private string DeviceCodeExplanation(string code)
        {
            switch (code)
            {
                case "1": return "Device is not configured correctly.";
                case "10": return "Device failed to start.";
                case "22": return "Device is disabled.";
                case "28": return "Drivers are not installed.";
                case "31": return "Windows could not load the required driver.";
                case "43": return "Windows stopped the device after reporting a problem.";
                case "45": return "Device is not currently connected.";
                default: return "Windows reports a device configuration issue.";
            }
        }

        private void ShowStartup()
        {
            SetPage("Startup applications");
            content.Controls.Add(TextLabel("Read-only list of applications configured to run when Windows starts. Disable or remove items only after checking what they do.", 0, 0, 840, 50, 9F, false, muted));
            var scan = MakeButton("READ STARTUP LIST", 170, (s, e) => ScanStartup());
            scan.Location = new Point(0, 58);
            content.Controls.Add(scan);
            var list = CreateList(new[] { "SOURCE", "APPLICATION", "COMMAND" }, new[] { 130, 210, 510 });
            list.Name = "startupList";
            list.Location = new Point(0, 108);
            list.Size = new Size(850, 460);
            content.Controls.Add(list);
            if (lastStartup.Count > 0)
                foreach (string line in lastStartup) list.Items.Add(new ListViewItem(line.Split('|')));
            footer.Text = "Startup entries are read from standard Windows Run registry locations.";
        }

        private void ScanStartup()
        {
            var results = new List<string>();
            ReadRunKey(Registry.CurrentUser, @"Software\Microsoft\Windows\CurrentVersion\Run", "Current user", results);
            ReadRunKey(Registry.LocalMachine, @"Software\Microsoft\Windows\CurrentVersion\Run", "All users", results);
            ReadRunKey(Registry.LocalMachine, @"Software\WOW6432Node\Microsoft\Windows\CurrentVersion\Run", "32-bit apps", results);
            lastStartup = results;
            ShowStartup();
            var list = content.Controls.OfType<ListView>().FirstOrDefault(x => x.Name == "startupList");
            if (list != null)
                foreach (string line in results) list.Items.Add(new ListViewItem(line.Split('|')));
            footer.Text = "Startup scan complete  •  " + results.Count + " entry/entries found";
        }

        private void ReadRunKey(RegistryKey root, string path, string label, List<string> output)
        {
            try
            {
                using (RegistryKey key = root.OpenSubKey(path, false))
                {
                    if (key == null) return;
                    foreach (string name in key.GetValueNames())
                        output.Add(label + "|" + name + "|" + Convert.ToString(key.GetValue(name, "")));
                }
            }
            catch { output.Add(label + "|Access limited|Could not read this registry key"); }
        }

        private void ShowStorage()
        {
            SetPage("Storage status");
            content.Controls.Add(TextLabel("Capacity of locally attached, ready drives. This page does not run disk repair or change partitions.", 0, 0, 840, 40, 9F, false, muted));
            var list = CreateList(new[] { "DRIVE", "LABEL", "FILE SYSTEM", "TOTAL", "USED", "FREE" }, new[] { 90, 150, 110, 130, 130, 130 });
            list.Location = new Point(0, 52);
            list.Size = new Size(850, 400);
            try
            {
                foreach (DriveInfo drive in DriveInfo.GetDrives().Where(d => d.IsReady))
                {
                    long used = drive.TotalSize - drive.AvailableFreeSpace;
                    var row = new ListViewItem(drive.Name);
                    row.SubItems.Add(drive.VolumeLabel);
                    row.SubItems.Add(drive.DriveFormat);
                    row.SubItems.Add(Bytes(drive.TotalSize));
                    row.SubItems.Add(Bytes(used));
                    row.SubItems.Add(Bytes(drive.AvailableFreeSpace));
                    list.Items.Add(row);
                }
            }
            catch (Exception ex) { footer.Text = "Storage query warning: " + ex.Message; }
            content.Controls.Add(list);
        }

        private void ShowReport()
        {
            SetPage("Diagnostic report");
            content.Controls.Add(TextLabel("Collect a local report containing system details, current drive capacity, recent relevant Windows events, device status and startup entries.", 0, 0, 850, 56, 9F, false, muted));
            var run = MakeButton("RUN ALL CHECKS", 170, (s, e) =>
            {
                ScanEventsQuietly();
                ScanDevicesQuietly();
                ScanStartup();
                footer.Text = "Checks completed. You can now export the report.";
            });
            run.Location = new Point(0, 70);
            content.Controls.Add(run);
            var export = MakeButton("EXPORT .TXT REPORT", 190, (s, e) => ExportReport());
            export.Location = new Point(184, 70);
            content.Controls.Add(export);
            content.Controls.Add(TextLabel("The report stays on your computer unless you choose to share it. Review it before sending it to anyone.", 0, 126, 820, 48, 9F, false, muted));
        }

        private void ScanEventsQuietly()
        {
            try
            {
                var found = new List<DiagnosticEvent>();
                using (var log = new EventLog("System"))
                    foreach (EventLogEntry entry in log.Entries)
                    {
                        try
                        {
                            if (entry.TimeGenerated < DateTime.Now.AddDays(-14)) continue;
                            if (entry.EntryType != EventLogEntryType.Error && entry.EntryType != EventLogEntryType.Warning) continue;
                            string src = entry.Source ?? "";
                            long id = entry.InstanceId & 0xFFFF;
                            if (!IsRelevantSource(src, id)) continue;
                            found.Add(new DiagnosticEvent { Time = entry.TimeGenerated, Level = entry.EntryType.ToString(), Source = src, Id = id, Message = SafeMessage(entry.Message), Explanation = ExplainEvent(src, id) });
                        }
                        catch { }
                    }
                lastEvents = found.OrderByDescending(x => x.Time).Take(120).ToList();
            }
            catch { }
        }

        private void ScanDevicesQuietly()
        {
            try
            {
                var issues = new List<string>();
                using (var searcher = new ManagementObjectSearcher("SELECT Name, ConfigManagerErrorCode FROM Win32_PnPEntity WHERE ConfigManagerErrorCode <> 0"))
                using (var results = searcher.Get())
                    foreach (ManagementObject item in results)
                    using (item)
                        issues.Add(Convert.ToString(item["Name"]) + "|" + Convert.ToString(item["ConfigManagerErrorCode"]) + "|" + DeviceCodeExplanation(Convert.ToString(item["ConfigManagerErrorCode"])));
                lastDriverIssues = issues;
            }
            catch { }
        }

        private void ExportReport()
        {
            using (var dialog = new SaveFileDialog { Filter = "Text report (*.txt)|*.txt", FileName = "NOVAX-PC-LAB-Report-" + DateTime.Now.ToString("yyyyMMdd-HHmm") + ".txt" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try
                {
                    var sb = new StringBuilder();
                    sb.AppendLine("NOVAX PC LAB - DIAGNOSTIC REPORT");
                    sb.AppendLine("Generated: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
                    sb.AppendLine("Computer: " + Environment.MachineName);
                    sb.AppendLine("User: " + Environment.UserName);
                    sb.AppendLine();
                    sb.AppendLine("[SYSTEM]");
                    sb.AppendLine("OS: " + WmiFirst("SELECT Caption FROM Win32_OperatingSystem", "Caption", "Unknown"));
                    sb.AppendLine("Version: " + Environment.OSVersion);
                    sb.AppendLine("CPU: " + WmiFirst("SELECT Name FROM Win32_Processor", "Name", "Unknown"));
                    sb.AppendLine("GPU: " + String.Join("; ", WmiList("SELECT Name FROM Win32_VideoController", "Name")));
                    sb.AppendLine("RAM: " + GetMemoryText());
                    sb.AppendLine();
                    sb.AppendLine("[STORAGE]");
                    foreach (DriveInfo d in DriveInfo.GetDrives().Where(x => x.IsReady))
                        sb.AppendLine(d.Name + " " + Bytes(d.TotalSize) + " total, " + Bytes(d.AvailableFreeSpace) + " free");
                    sb.AppendLine();
                    sb.AppendLine("[RECENT WINDOWS EVENTS - LAST 14 DAYS]");
                    foreach (var ev in lastEvents)
                        sb.AppendLine(ev.Time.ToString("s") + " | " + ev.Level + " | " + ev.Source + " | " + ev.Id + " | " + ev.Explanation + " | " + ev.Message);
                    sb.AppendLine();
                    sb.AppendLine("[DEVICE ISSUES]");
                    foreach (string row in lastDriverIssues) sb.AppendLine(row.Replace("|", " | "));
                    sb.AppendLine();
                    sb.AppendLine("[STARTUP ENTRIES]");
                    foreach (string row in lastStartup) sb.AppendLine(row.Replace("|", " | "));
                    sb.AppendLine();
                    sb.AppendLine("This report is informational and is not a definitive hardware diagnosis.");
                    sb.AppendLine("Review and remove personal information before sharing this file.");
                    File.WriteAllText(dialog.FileName, sb.ToString(), Encoding.UTF8);
                    MessageBox.Show("Report exported:\n" + dialog.FileName, "NOVAX PC LAB", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    footer.Text = "Report exported  •  " + dialog.FileName;
                }
                catch (Exception ex) { MessageBox.Show("Report export failed.\n" + ex.Message); }
            }
        }

        private ListView CreateList(string[] headers, int[] widths)
        {
            var list = new ListView
            {
                View = View.Details,
                FullRowSelect = true,
                GridLines = true,
                BackColor = surface,
                ForeColor = textColor,
                BorderStyle = BorderStyle.FixedSingle,
                MultiSelect = false,
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            for (int i = 0; i < headers.Length; i++) list.Columns.Add(headers[i], widths[i]);
            return list;
        }

        private string WmiFirst(string query, string property, string fallback)
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher(query))
                using (var results = searcher.Get())
                    foreach (ManagementObject item in results)
                    using (item)
                        return Convert.ToString(item[property]);
            }
            catch { }
            return fallback;
        }

        private List<string> WmiList(string query, string property)
        {
            var values = new List<string>();
            try
            {
                using (var searcher = new ManagementObjectSearcher(query))
                using (var results = searcher.Get())
                    foreach (ManagementObject item in results)
                    using (item)
                    {
                        string value = Convert.ToString(item[property]);
                        if (!String.IsNullOrWhiteSpace(value)) values.Add(value);
                    }
            }
            catch { }
            return values;
        }

        private string GetMemoryText()
        {
            try
            {
                string bytes = WmiFirst("SELECT TotalPhysicalMemory FROM Win32_ComputerSystem", "TotalPhysicalMemory", "0");
                double gb = Convert.ToDouble(bytes) / (1024.0 * 1024.0 * 1024.0);
                return gb.ToString("0.0") + " GB";
            }
            catch { return "Unavailable"; }
        }

        private DriveSummary GetDriveSummary()
        {
            long total = 0, free = 0;
            try
            {
                foreach (DriveInfo d in DriveInfo.GetDrives().Where(x => x.IsReady))
                { total += d.TotalSize; free += d.AvailableFreeSpace; }
            }
            catch { }
            return new DriveSummary { TotalText = Bytes(total), FreeText = Bytes(free) };
        }

        private string SafeMessage(string message)
        {
            if (String.IsNullOrWhiteSpace(message)) return "(No event message available)";
            return message.Replace("\r", " ").Replace("\n", " ").Trim();
        }

        private string Trim(string value, int max)
        {
            if (String.IsNullOrEmpty(value) || value.Length <= max) return value;
            return value.Substring(0, max - 1) + "…";
        }

        private string Bytes(long value)
        {
            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double n = value;
            int i = 0;
            while (n >= 1024 && i < units.Length - 1) { n /= 1024; i++; }
            return n.ToString("0.##") + " " + units[i];
        }

        private sealed class DiagnosticEvent
        {
            public DateTime Time;
            public string Level;
            public string Source;
            public long Id;
            public string Message;
            public string Explanation;
        }

        private sealed class DriveSummary
        {
            public string TotalText;
            public string FreeText;
        }
    }
}