using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace NOVAX.StudyHub
{
    public sealed class MainForm : Form
    {
        private readonly Color bg = Color.FromArgb(13, 17, 26);
        private readonly Color side = Color.FromArgb(19, 25, 37);
        private readonly Color card = Color.FromArgb(27, 35, 51);
        private readonly Color card2 = Color.FromArgb(37, 48, 68);
        private readonly Color blue = Color.FromArgb(83, 150, 255);
        private readonly Color fg = Color.FromArgb(236, 241, 250);
        private readonly Color muted = Color.FromArgb(151, 164, 185);

        private AppData data;
        private Panel pageBody;
        private Label pageTitle;
        private Label footer;
        private System.Windows.Forms.Timer focusTimer;
        private int remainingSeconds;
        private int focusMinutes = 25;
        private bool answerVisible;
        private int cardIndex;
        private bool loadingNote;
        private string selectedNoteId;
        private ListBox notesList;
        private ComboBox noteSubject;
        private TextBox noteTitle;
        private TextBox noteContent;

        private static readonly string[] Subjects = {
            "Informatika", "Matematika", "Biologiya", "Kimyo",
            "Fizika", "Tarix", "Ona tili", "Ingliz tili", "Boshqa"
        };
        private static readonly string[] Days = {
            "Dushanba", "Seshanba", "Chorshanba", "Payshanba",
            "Juma", "Shanba", "Yakshanba"
        };

        public MainForm()
        {
            data = DataStore.Load();
            Text = "NOVAX STUDY HUB";
            StartPosition = FormStartPosition.CenterScreen;
            MinimumSize = new Size(1000, 680);
            Size = new Size(1220, 800);
            BackColor = bg;
            ForeColor = fg;
            Font = new Font("Segoe UI", 9F);
            BuildShell();
            focusTimer = new System.Windows.Forms.Timer { Interval = 1000 };
            focusTimer.Tick += FocusTick;
            ShowDashboard();
        }

        private void BuildShell()
        {
            var navigation = new Panel { Dock = DockStyle.Left, Width = 224, BackColor = side, Padding = new Padding(16) };
            navigation.Controls.Add(new Label {
                Text = "NOVAX", Location = new Point(17, 18), AutoSize = true,
                Font = new Font("Segoe UI", 24F, FontStyle.Bold), ForeColor = fg
            });
            navigation.Controls.Add(new Label {
                Text = "STUDY HUB  /  OFFLINE", Location = new Point(20, 59), AutoSize = true,
                Font = new Font("Segoe UI", 8F, FontStyle.Bold), ForeColor = blue
            });

            int y = 118;
            AddNav(navigation, "BOSH SAHIFA", y, ShowDashboard); y += 46;
            AddNav(navigation, "VAZIFALAR", y, ShowTasks); y += 46;
            AddNav(navigation, "KONSPEKTLAR", y, ShowNotes); y += 46;
            AddNav(navigation, "FLASHCARDS", y, ShowFlashcards); y += 46;
            AddNav(navigation, "FOKUS TAYMERI", y, ShowFocus); y += 46;
            AddNav(navigation, "DARS JADVALI", y, ShowSchedule); y += 46;
            AddNav(navigation, "NATIJALAR", y, ShowProgress); y += 46;
            AddNav(navigation, "BACKUP / SOZLAMA", y, ShowBackup);

            navigation.Controls.Add(new Label {
                Text = "MA'LUMOTLAR FAQAT\nSHU KOMPYUTERDA\nSAQLANADI.",
                ForeColor = muted, Font = new Font("Segoe UI", 8F),
                AutoSize = true, Location = new Point(18, 640), Anchor = AnchorStyles.Left | AnchorStyles.Bottom
            });
            Controls.Add(navigation);

            var main = new Panel { Dock = DockStyle.Fill, BackColor = bg, Padding = new Padding(28, 20, 28, 16) };
            pageTitle = new Label { Dock = DockStyle.Top, Height = 58, ForeColor = fg, Font = new Font("Segoe UI", 21F, FontStyle.Bold) };
            pageBody = new Panel { Dock = DockStyle.Fill, BackColor = bg, AutoScroll = true };
            footer = new Label { Dock = DockStyle.Bottom, Height = 28, ForeColor = muted, Text = "Tayyor  •  Offline rejim", TextAlign = ContentAlignment.MiddleLeft };
            main.Controls.Add(pageBody);
            main.Controls.Add(footer);
            main.Controls.Add(pageTitle);
            Controls.Add(main);
        }

        private void AddNav(Panel parent, string title, int y, Action action)
        {
            var b = new Button {
                Text = title, Location = new Point(0, y), Size = new Size(190, 37),
                FlatStyle = FlatStyle.Flat, BackColor = side, ForeColor = fg,
                TextAlign = ContentAlignment.MiddleLeft, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.FlatAppearance.MouseOverBackColor = card2;
            b.Click += (s, e) => action();
            parent.Controls.Add(b);
        }

        private Button ActionButton(string title, int width, EventHandler action)
        {
            var b = new Button {
                Text = title, Width = width, Height = 36, FlatStyle = FlatStyle.Flat,
                BackColor = card2, ForeColor = fg, Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += action;
            return b;
        }

        private Label MakeLabel(string value, int x, int y, int width, int height, float size, bool bold, Color color)
        {
            return new Label {
                Text = value, Location = new Point(x, y), Size = new Size(width, height),
                Font = new Font("Segoe UI", size, bold ? FontStyle.Bold : FontStyle.Regular),
                ForeColor = color, AutoEllipsis = true
            };
        }

        private void SetPage(string title)
        {
            pageTitle.Text = title;
            pageBody.Controls.Clear();
        }

        private void Save()
        {
            try
            {
                DataStore.Save(data);
                footer.Text = "Saqlandi  •  " + DateTime.Now.ToString("HH:mm:ss");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ma'lumotni saqlab bo'lmadi:\n" + ex.Message, "NOVAX STUDY HUB", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel StatCard(string title, string value, string note, int width)
        {
            var p = new Panel { Size = new Size(width, 112), BackColor = card, Margin = new Padding(0, 0, 12, 12) };
            p.Controls.Add(MakeLabel(title.ToUpperInvariant(), 15, 12, width - 30, 20, 8F, true, muted));
            p.Controls.Add(MakeLabel(value, 15, 35, width - 30, 34, 19F, true, fg));
            p.Controls.Add(MakeLabel(note, 15, 76, width - 30, 22, 8F, false, muted));
            return p;
        }

        private void ShowDashboard()
        {
            SetPage("Bugungi reja");
            int todo = data.Tasks.Count(x => !x.Completed);
            int done = data.Tasks.Count(x => x.Completed);
            int notes = data.Notes.Count;
            int minutes = data.FocusSessions.Where(x => x.FinishedAt.Date == DateTime.Today).Sum(x => x.Minutes);

            var stats = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 132, WrapContents = false, BackColor = bg };
            stats.Controls.Add(StatCard("Bajarilmagan vazifalar", todo.ToString(), "Rejadagi topshiriqlar", 220));
            stats.Controls.Add(StatCard("Bajarilgan vazifalar", done.ToString(), "Umumiy natija", 220));
            stats.Controls.Add(StatCard("Konspektlar", notes.ToString(), "Saqlangan yozuvlar", 190));
            stats.Controls.Add(StatCard("Bugungi fokus", minutes + " min", "Tugallangan sessiyalar", 220));
            pageBody.Controls.Add(stats);

            var intro = new Panel { Dock = DockStyle.Top, Height = 92, BackColor = card, Padding = new Padding(18) };
            intro.Controls.Add(MakeLabel("BUGUNGI MAQSAD", 0, 0, 500, 22, 8F, true, blue));
            intro.Controls.Add(MakeLabel("Oz-ozdan, lekin muntazam o'rgan.", 0, 27, 700, 32, 15F, true, fg));
            intro.Controls.Add(MakeLabel(DateTime.Now.ToString("dddd, dd MMMM yyyy"), 0, 60, 700, 20, 8.5F, false, muted));
            pageBody.Controls.Add(intro);

            var upcomingPanel = new Panel { Dock = DockStyle.Top, Height = 350, BackColor = bg, Padding = new Padding(0, 18, 0, 0) };
            upcomingPanel.Controls.Add(MakeLabel("YAQINLASHAYOTGAN VAZIFALAR", 0, 10, 500, 26, 10F, true, fg));
            var upcoming = new ListView {
                View = View.Details, FullRowSelect = true, GridLines = true,
                BackColor = card, ForeColor = fg, BorderStyle = BorderStyle.None,
                Location = new Point(0, 44), Size = new Size(850, 250), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right
            };
            upcoming.Columns.Add("VAZIFA", 340);
            upcoming.Columns.Add("FAN", 170);
            upcoming.Columns.Add("MUDDAT", 160);
            upcoming.Columns.Add("HOLAT", 130);
            foreach (var t in data.Tasks.Where(x => !x.Completed).OrderBy(x => x.DueDate).Take(8))
            {
                var row = new ListViewItem(t.Title);
                row.SubItems.Add(t.Subject);
                row.SubItems.Add(t.DueDate.ToString("dd.MM.yyyy"));
                row.SubItems.Add(t.DueDate.Date < DateTime.Today ? "Muddati o'tgan" : "Kutilmoqda");
                upcoming.Items.Add(row);
            }
            upcomingPanel.Controls.Add(upcoming);
            var add = ActionButton("+ VAZIFA QO'SHISH", 180, (s, e) => AddTask());
            add.Location = new Point(0, 305);
            upcomingPanel.Controls.Add(add);
            pageBody.Controls.Add(upcomingPanel);
            pageBody.Controls.SetChildIndex(stats, 0);
        }

        private void ShowTasks()
        {
            SetPage("Vazifalar va deadline");
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 52, BackColor = bg, WrapContents = false };
            toolbar.Controls.Add(ActionButton("+ VAZIFA", 120, (s, e) => AddTask()));
            toolbar.Controls.Add(ActionButton("BAJARILDI", 120, (s, e) => ToggleTask()));
            toolbar.Controls.Add(ActionButton("O'CHIRISH", 120, (s, e) => DeleteTask()));
            pageBody.Controls.Add(toolbar);

            var list = NewList(new[] { "VAZIFA", "FAN", "MUDDAT", "USTUVORLIK", "HOLAT" }, new[] { 300, 150, 140, 130, 130 });
            list.Name = "tasksList";
            list.Dock = DockStyle.Fill;
            foreach (var t in data.Tasks.OrderBy(x => x.Completed).ThenBy(x => x.DueDate))
            {
                var row = new ListViewItem(t.Title);
                row.SubItems.Add(t.Subject);
                row.SubItems.Add(t.DueDate.ToString("dd.MM.yyyy"));
                row.SubItems.Add(t.Priority);
                row.SubItems.Add(t.Completed ? "Bajarildi" : (t.DueDate.Date < DateTime.Today ? "Kechikkan" : "Kutilmoqda"));
                row.Tag = t.Id;
                list.Items.Add(row);
            }
            pageBody.Controls.Add(list);
            footer.Text = data.Tasks.Count + " ta vazifa  •  " + data.Tasks.Count(x => !x.Completed) + " tasi ochiq";
        }

        private void AddTask()
        {
            using (var form = new TaskEditor())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                data.Tasks.Add(new TaskItem {
                    Id = Guid.NewGuid().ToString("N"),
                    Title = form.TaskTitle,
                    Subject = form.Subject,
                    DueDate = form.DueDate.Date,
                    Priority = form.Priority,
                    Details = form.Details,
                    Completed = false,
                    CreatedAt = DateTime.Now
                });
                Save();
                ShowTasks();
            }
        }

        private string SelectedId(string listName)
        {
            var list = pageBody.Controls.Find(listName, true).FirstOrDefault() as ListView;
            if (list == null || list.SelectedItems.Count == 0) return null;
            return Convert.ToString(list.SelectedItems[0].Tag);
        }

        private void ToggleTask()
        {
            string id = SelectedId("tasksList");
            if (id == null) { MessageBox.Show("Avval vazifani tanlang."); return; }
            var task = data.Tasks.FirstOrDefault(x => x.Id == id);
            if (task == null) return;
            task.Completed = !task.Completed;
            Save();
            ShowTasks();
        }

        private void DeleteTask()
        {
            string id = SelectedId("tasksList");
            if (id == null) { MessageBox.Show("Avval vazifani tanlang."); return; }
            if (MessageBox.Show("Tanlangan vazifa o'chirilsinmi?", "Tasdiqlash", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            data.Tasks.RemoveAll(x => x.Id == id);
            Save();
            ShowTasks();
        }

        private void ShowNotes()
        {
            SetPage("Fanlar bo'yicha konspektlar");
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 48, BackColor = bg };
            toolbar.Controls.Add(ActionButton("+ YANGI KONSPEKT", 180, (s, e) => NewNote()));
            toolbar.Controls.Add(ActionButton("SAQLASH", 120, (s, e) => SaveNote()));
            toolbar.Controls.Add(ActionButton("O'CHIRISH", 120, (s, e) => DeleteNote()));
            pageBody.Controls.Add(toolbar);

            var split = new Panel { Dock = DockStyle.Fill, BackColor = bg };
            notesList = new ListBox { Dock = DockStyle.Left, Width = 245, BackColor = card, ForeColor = fg, BorderStyle = BorderStyle.None, Font = new Font("Segoe UI", 9F) };
            notesList.SelectedIndexChanged += (s, e) => LoadSelectedNote();
            split.Controls.Add(notesList);

            var editor = new Panel { Dock = DockStyle.Fill, BackColor = bg, Padding = new Padding(16, 0, 0, 0) };
            noteSubject = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Location = new Point(16, 4), Width = 210, BackColor = card, ForeColor = fg };
            noteSubject.Items.AddRange(Subjects);
            noteTitle = new TextBox { Location = new Point(16, 45), Width = 520, Height = 30, BackColor = card, ForeColor = fg, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 11F) };
            noteContent = new TextBox { Location = new Point(16, 88), Width = 650, Height = 420, Multiline = true, ScrollBars = ScrollBars.Vertical, AcceptsReturn = true, BackColor = card, ForeColor = fg, BorderStyle = BorderStyle.FixedSingle, Font = new Font("Segoe UI", 10F), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom };
            editor.Controls.Add(MakeLabel("FAN", 16, -16, 150, 18, 8F, true, muted));
            editor.Controls.Add(noteSubject);
            editor.Controls.Add(MakeLabel("SARLAVHA", 16, 27, 150, 18, 8F, true, muted));
            editor.Controls.Add(noteTitle);
            editor.Controls.Add(MakeLabel("KONSPEKT MATNI", 16, 72, 180, 18, 8F, true, muted));
            editor.Controls.Add(noteContent);
            split.Controls.Add(editor);
            pageBody.Controls.Add(split);

            loadingNote = true;
            notesList.Items.Clear();
            foreach (var note in data.Notes.OrderByDescending(x => x.UpdatedAt))
                notesList.Items.Add(new NoteListEntry(note.Id, note.Subject + "  •  " + note.Title));
            loadingNote = false;
            if (notesList.Items.Count > 0) notesList.SelectedIndex = 0;
            else ClearNoteEditor();
        }

        private void NewNote()
        {
            selectedNoteId = null;
            ClearNoteEditor();
            noteTitle.Focus();
        }

        private void ClearNoteEditor()
        {
            if (noteSubject != null && noteSubject.Items.Count > 0) noteSubject.SelectedIndex = 0;
            if (noteTitle != null) noteTitle.Text = "";
            if (noteContent != null) noteContent.Text = "";
        }

        private void LoadSelectedNote()
        {
            if (loadingNote || notesList == null || notesList.SelectedItem == null) return;
            var entry = notesList.SelectedItem as NoteListEntry;
            if (entry == null) return;
            var note = data.Notes.FirstOrDefault(x => x.Id == entry.Id);
            if (note == null) return;
            selectedNoteId = note.Id;
            noteSubject.SelectedItem = note.Subject;
            noteTitle.Text = note.Title;
            noteContent.Text = note.Content;
        }

        private void SaveNote()
        {
            string title = noteTitle.Text.Trim();
            if (title.Length == 0) { MessageBox.Show("Konspekt sarlavhasini kiriting."); return; }
            string subject = Convert.ToString(noteSubject.SelectedItem);
            if (String.IsNullOrEmpty(subject)) subject = "Boshqa";
            NoteItem note = data.Notes.FirstOrDefault(x => x.Id == selectedNoteId);
            if (note == null)
            {
                note = new NoteItem { Id = Guid.NewGuid().ToString("N") };
                data.Notes.Add(note);
                selectedNoteId = note.Id;
            }
            note.Subject = subject;
            note.Title = title;
            note.Content = noteContent.Text;
            note.UpdatedAt = DateTime.Now;
            Save();
            ShowNotes();
        }

        private void DeleteNote()
        {
            if (String.IsNullOrEmpty(selectedNoteId)) { MessageBox.Show("Avval konspektni tanlang."); return; }
            if (MessageBox.Show("Konspekt o'chirilsinmi?", "Tasdiqlash", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
            data.Notes.RemoveAll(x => x.Id == selectedNoteId);
            selectedNoteId = null;
            Save();
            ShowNotes();
        }

        private void ShowFlashcards()
        {
            SetPage("Flashcards  /  eslab qolish");
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, BackColor = bg };
            toolbar.Controls.Add(ActionButton("+ KARTOCHKA", 150, (s, e) => AddCard()));
            toolbar.Controls.Add(ActionButton("OLDINGI", 110, (s, e) => MoveCard(-1)));
            toolbar.Controls.Add(ActionButton("KEYINGI", 110, (s, e) => MoveCard(1)));
            toolbar.Controls.Add(ActionButton("JAVOBNI KO'RISH", 170, (s, e) => { answerVisible = !answerVisible; RenderCard(); }));
            pageBody.Controls.Add(toolbar);

            var display = new Panel { Dock = DockStyle.Fill, BackColor = card, Padding = new Padding(25) };
            var counter = MakeLabel("", 0, 0, 700, 24, 9F, true, blue);
            counter.Name = "cardCounter";
            var question = MakeLabel("", 0, 48, 760, 130, 19F, true, fg);
            question.Name = "cardQuestion";
            var answer = MakeLabel("", 0, 200, 760, 170, 12F, false, muted);
            answer.Name = "cardAnswer";
            display.Controls.Add(counter);
            display.Controls.Add(question);
            display.Controls.Add(answer);
            pageBody.Controls.Add(display);
            RenderCard();
        }

        private void AddCard()
        {
            using (var form = new CardEditor())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                data.Cards.Add(new FlashCard {
                    Id = Guid.NewGuid().ToString("N"), Subject = form.Subject,
                    Question = form.Question, Answer = form.Answer
                });
                cardIndex = data.Cards.Count - 1;
                answerVisible = false;
                Save();
                ShowFlashcards();
            }
        }

        private void MoveCard(int direction)
        {
            if (data.Cards.Count == 0) return;
            cardIndex = (cardIndex + direction + data.Cards.Count) % data.Cards.Count;
            answerVisible = false;
            RenderCard();
        }

        private void RenderCard()
        {
            var counter = pageBody.Controls.Find("cardCounter", true).FirstOrDefault() as Label;
            var question = pageBody.Controls.Find("cardQuestion", true).FirstOrDefault() as Label;
            var answer = pageBody.Controls.Find("cardAnswer", true).FirstOrDefault() as Label;
            if (counter == null || question == null || answer == null) return;
            if (data.Cards.Count == 0)
            {
                counter.Text = "KARTOCHKALAR HALI YO'Q";
                question.Text = "Yangi savol-javob kartochkasi yarating.";
                answer.Text = "";
                return;
            }
            if (cardIndex >= data.Cards.Count) cardIndex = 0;
            var c = data.Cards[cardIndex];
            counter.Text = c.Subject.ToUpperInvariant() + "  •  " + (cardIndex + 1) + " / " + data.Cards.Count;
            question.Text = "SAVOL\n\n" + c.Question;
            answer.Text = answerVisible ? "JAVOB\n\n" + c.Answer : "Javob yashirilgan. Uni ko'rish uchun yuqoridagi tugmani bosing.";
        }

        private void ShowFocus()
        {
            SetPage("Fokus taymeri");
            var box = new Panel { BackColor = card, Size = new Size(650, 440), Location = new Point(0, 5) };
            box.Controls.Add(MakeLabel("CHALG'IMASDAN ISHLA", 0, 34, 650, 28, 10F, true, blue));
            var time = MakeLabel(FormatTime(remainingSeconds > 0 ? remainingSeconds : focusMinutes * 60), 0, 105, 650, 95, 42F, true, fg);
            time.Name = "focusClock";
            time.TextAlign = ContentAlignment.MiddleCenter;
            box.Controls.Add(time);
            var duration = new ComboBox { Location = new Point(220, 220), Width = 210, DropDownStyle = ComboBoxStyle.DropDownList, BackColor = card2, ForeColor = fg };
            duration.Items.AddRange(new object[] { "15 daqiqa", "25 daqiqa", "45 daqiqa", "60 daqiqa" });
            duration.SelectedIndex = focusMinutes == 15 ? 0 : focusMinutes == 45 ? 2 : focusMinutes == 60 ? 3 : 1;
            duration.SelectedIndexChanged += (s, e) =>
            {
                if (focusTimer.Enabled) return;
                int[] values = { 15, 25, 45, 60 };
                focusMinutes = values[Math.Max(0, duration.SelectedIndex)];
                remainingSeconds = focusMinutes * 60;
                UpdateFocusClock();
            };
            box.Controls.Add(duration);
            var start = ActionButton("BOSHLASH", 130, (s, e) => { if (!focusTimer.Enabled) { if (remainingSeconds <= 0) remainingSeconds = focusMinutes * 60; focusTimer.Start(); UpdateFocusClock(); } });
            start.Location = new Point(110, 290);
            var pause = ActionButton("PAUZA", 110, (s, e) => focusTimer.Stop());
            pause.Location = new Point(255, 290);
            var reset = ActionButton("QAYTA", 110, (s, e) => { focusTimer.Stop(); remainingSeconds = focusMinutes * 60; UpdateFocusClock(); });
            reset.Location = new Point(380, 290);
            box.Controls.Add(start); box.Controls.Add(pause); box.Controls.Add(reset);
            box.Controls.Add(MakeLabel("Taymer tugagach, fokus sessiyasi avtomatik qayd etiladi.", 50, 355, 550, 25, 8.5F, false, muted));
            pageBody.Controls.Add(box);
            UpdateFocusClock();
            footer.Text = "Bugun: " + data.FocusSessions.Where(x => x.FinishedAt.Date == DateTime.Today).Sum(x => x.Minutes) + " fokus daqiqasi";
        }

        private void FocusTick(object sender, EventArgs e)
        {
            if (remainingSeconds > 0) remainingSeconds--;
            UpdateFocusClock();
            if (remainingSeconds <= 0)
            {
                focusTimer.Stop();
                data.FocusSessions.Add(new FocusSession { FinishedAt = DateTime.Now, Minutes = focusMinutes });
                Save();
                MessageBox.Show("Ajoyib! " + focusMinutes + " daqiqalik fokus sessiyasi yakunlandi.", "NOVAX STUDY HUB", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ShowFocus();
            }
        }

        private void UpdateFocusClock()
        {
            var label = pageBody.Controls.Find("focusClock", true).FirstOrDefault() as Label;
            if (label != null) label.Text = FormatTime(Math.Max(0, remainingSeconds > 0 ? remainingSeconds : focusMinutes * 60));
        }

        private string FormatTime(int seconds)
        {
            return (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        }

        private void ShowSchedule()
        {
            SetPage("Haftalik dars jadvali");
            var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 50, BackColor = bg };
            toolbar.Controls.Add(ActionButton("+ DARS QO'SHISH", 160, (s, e) => AddSchedule()));
            toolbar.Controls.Add(ActionButton("O'CHIRISH", 120, (s, e) => DeleteSchedule()));
            pageBody.Controls.Add(toolbar);
            var list = NewList(new[] { "KUN", "VAQT", "FAN", "XONA / IZOH" }, new[] { 150, 110, 220, 300 });
            list.Name = "scheduleList";
            list.Dock = DockStyle.Fill;
            foreach (var item in data.Schedule.OrderBy(x => Array.IndexOf(Days, x.Day)).ThenBy(x => x.Time))
            {
                var row = new ListViewItem(item.Day);
                row.SubItems.Add(item.Time);
                row.SubItems.Add(item.Subject);
                row.SubItems.Add(item.Room);
                row.Tag = item.Id;
                list.Items.Add(row);
            }
            pageBody.Controls.Add(list);
        }

        private void AddSchedule()
        {
            using (var form = new ScheduleEditor())
            {
                if (form.ShowDialog(this) != DialogResult.OK) return;
                data.Schedule.Add(new ScheduleItem {
                    Id = Guid.NewGuid().ToString("N"), Day = form.Day,
                    Time = form.Time, Subject = form.Subject, Room = form.Room
                });
                Save();
                ShowSchedule();
            }
        }

        private void DeleteSchedule()
        {
            string id = SelectedId("scheduleList");
            if (id == null) { MessageBox.Show("Avval jadvaldagi darsni tanlang."); return; }
            data.Schedule.RemoveAll(x => x.Id == id);
            Save();
            ShowSchedule();
        }

        private void ShowProgress()
        {
            SetPage("O'qish natijalari");
            int completed = data.Tasks.Count(x => x.Completed);
            int pending = data.Tasks.Count(x => !x.Completed);
            int totalMinutes = data.FocusSessions.Sum(x => x.Minutes);
            int weekMinutes = data.FocusSessions.Where(x => x.FinishedAt >= DateTime.Today.AddDays(-6)).Sum(x => x.Minutes);
            var flow = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 150, WrapContents = false, BackColor = bg };
            flow.Controls.Add(StatCard("Bajarilgan vazifalar", completed.ToString(), "Barcha vaqt", 220));
            flow.Controls.Add(StatCard("Ochiq vazifalar", pending.ToString(), "Hali bajarilishi kerak", 220));
            flow.Controls.Add(StatCard("Jami fokus", totalMinutes + " min", (totalMinutes / 60.0).ToString("0.0") + " soat", 220));
            flow.Controls.Add(StatCard("Oxirgi 7 kun", weekMinutes + " min", "Yaqindagi fokus vaqti", 220));
            pageBody.Controls.Add(flow);
            pageBody.Controls.Add(MakeLabel("Konspektlar: " + data.Notes.Count + " ta", 0, 180, 400, 30, 12F, true, fg));
            pageBody.Controls.Add(MakeLabel("Flashcards: " + data.Cards.Count + " ta", 0, 220, 400, 30, 12F, true, fg));
            pageBody.Controls.Add(MakeLabel("Jadvaldagi darslar: " + data.Schedule.Count + " ta", 0, 260, 400, 30, 12F, true, fg));
            pageBody.Controls.Add(MakeLabel("Maslahat: har kuni kichik maqsad qo'y va uni bajarilgan deb belgilab bor.", 0, 320, 760, 35, 9F, false, muted));
        }

        private void ShowBackup()
        {
            SetPage("Backup va ma'lumotlar");
            var panel = new Panel { Location = new Point(0, 5), Size = new Size(720, 350), BackColor = card, Padding = new Padding(20) };
            panel.Controls.Add(MakeLabel("MA'LUMOTLARINGNI HIMOYA QIL", 0, 0, 600, 28, 11F, true, blue));
            panel.Controls.Add(MakeLabel("Vazifalar, konspektlar, kartochkalar, jadval va fokus natijalari shu kompyuterda saqlanadi.", 0, 42, 640, 45, 9F, false, fg));
            var export = ActionButton("BACKUP EKSPORT", 180, (s, e) => ExportBackup());
            export.Location = new Point(0, 110);
            panel.Controls.Add(export);
            var import = ActionButton("BACKUP IMPORT", 180, (s, e) => ImportBackup());
            import.Location = new Point(195, 110);
            panel.Controls.Add(import);
            panel.Controls.Add(MakeLabel("Saqlash manzili:", 0, 180, 180, 22, 8F, true, muted));
            panel.Controls.Add(MakeLabel(DataStore.FilePath, 0, 205, 650, 45, 9F, false, fg));
            panel.Controls.Add(MakeLabel("Backup faylini boshqalarga yuborishdan oldin ichidagi shaxsiy ma'lumotlarni tekshir.", 0, 275, 650, 34, 8.5F, false, muted));
            pageBody.Controls.Add(panel);
        }

        private void ExportBackup()
        {
            using (var dialog = new SaveFileDialog { Filter = "NOVAX backup (*.json)|*.json", FileName = "NOVAX-StudyHub-Backup-" + DateTime.Now.ToString("yyyyMMdd") + ".json" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                try { DataStore.Export(data, dialog.FileName); MessageBox.Show("Backup saqlandi:\n" + dialog.FileName); }
                catch (Exception ex) { MessageBox.Show("Backup yaratilmadi:\n" + ex.Message); }
            }
        }

        private void ImportBackup()
        {
            using (var dialog = new OpenFileDialog { Filter = "NOVAX backup (*.json)|*.json" })
            {
                if (dialog.ShowDialog(this) != DialogResult.OK) return;
                if (MessageBox.Show("Hozirgi ma'lumotlar import qilinadigan backup bilan almashtiriladi. Davom etilsinmi?", "Backup import", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
                try
                {
                    AppData imported = DataStore.Import(dialog.FileName);
                    data = imported;
                    Save();
                    MessageBox.Show("Backup muvaffaqiyatli yuklandi.");
                    ShowDashboard();
                }
                catch (Exception ex) { MessageBox.Show("Backup faylini o'qib bo'lmadi:\n" + ex.Message); }
            }
        }

        private ListView NewList(string[] columns, int[] widths)
        {
            var list = new ListView {
                View = View.Details, FullRowSelect = true, GridLines = true,
                BackColor = card, ForeColor = fg, BorderStyle = BorderStyle.None,
                MultiSelect = false
            };
            for (int i = 0; i < columns.Length; i++) list.Columns.Add(columns[i], widths[i]);
            return list;
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (focusTimer != null) focusTimer.Stop();
            try { DataStore.Save(data); } catch { }
            base.OnFormClosing(e);
        }

        private sealed class NoteListEntry
        {
            public string Id;
            private readonly string title;
            public NoteListEntry(string id, string title) { Id = id; this.title = title; }
            public override string ToString() { return title; }
        }
    }

    internal sealed class TaskEditor : Form
    {
        private readonly TextBox title = new TextBox();
        private readonly ComboBox subject = new ComboBox();
        private readonly DateTimePicker due = new DateTimePicker();
        private readonly ComboBox priority = new ComboBox();
        private readonly TextBox details = new TextBox();

        public string TaskTitle { get { return title.Text.Trim(); } }
        public string Subject { get { return Convert.ToString(subject.SelectedItem); } }
        public DateTime DueDate { get { return due.Value.Date; } }
        public string Priority { get { return Convert.ToString(priority.SelectedItem); } }
        public string Details { get { return details.Text; } }

        public TaskEditor()
        {
            Text = "Yangi vazifa";
            Size = new Size(490, 460);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            BackColor = Color.FromArgb(19, 25, 37);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            AddLabel("Vazifa nomi", 20, 18); title.SetBounds(20, 42, 420, 28); Controls.Add(title);
            AddLabel("Fan", 20, 82); subject.SetBounds(20, 106, 200, 28); subject.DropDownStyle = ComboBoxStyle.DropDownList; subject.Items.AddRange(new object[] { "Informatika", "Matematika", "Biologiya", "Kimyo", "Fizika", "Tarix", "Ona tili", "Ingliz tili", "Boshqa" }); subject.SelectedIndex = 0; Controls.Add(subject);
            AddLabel("Muddat", 250, 82); due.SetBounds(250, 106, 190, 28); due.Format = DateTimePickerFormat.Short; due.Value = DateTime.Today.AddDays(1); Controls.Add(due);
            AddLabel("Ustuvorlik", 20, 148); priority.SetBounds(20, 172, 200, 28); priority.DropDownStyle = ComboBoxStyle.DropDownList; priority.Items.AddRange(new object[] { "Oddiy", "Muhim", "Juda muhim" }); priority.SelectedIndex = 0; Controls.Add(priority);
            AddLabel("Izoh", 20, 214); details.SetBounds(20, 238, 420, 95); details.Multiline = true; details.ScrollBars = ScrollBars.Vertical; Controls.Add(details);
            var cancel = new Button { Text = "Bekor qilish", DialogResult = DialogResult.Cancel, Left = 230, Top = 350, Width = 100, Height = 34 };
            var save = new Button { Text = "Saqlash", Left = 340, Top = 350, Width = 100, Height = 34 };
            save.Click += (s, e) => { if (TaskTitle.Length == 0) { MessageBox.Show("Vazifa nomini kiriting."); return; } DialogResult = DialogResult.OK; Close(); };
            Controls.Add(cancel); Controls.Add(save); AcceptButton = save; CancelButton = cancel;
        }
        private void AddLabel(string text, int x, int y) { Controls.Add(new Label { Text = text, Left = x, Top = y, AutoSize = true, ForeColor = Color.LightGray }); }
    }

    internal sealed class CardEditor : Form
    {
        private readonly ComboBox subject = new ComboBox();
        private readonly TextBox question = new TextBox();
        private readonly TextBox answer = new TextBox();
        public string Subject { get { return Convert.ToString(subject.SelectedItem); } }
        public string Question { get { return question.Text.Trim(); } }
        public string Answer { get { return answer.Text.Trim(); } }

        public CardEditor()
        {
            Text = "Yangi flashcard";
            Size = new Size(520, 500);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            BackColor = Color.FromArgb(19, 25, 37);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            AddLabel("Fan", 20, 18);
            subject.SetBounds(20, 42, 220, 28); subject.DropDownStyle = ComboBoxStyle.DropDownList;
            subject.Items.AddRange(new object[] { "Informatika", "Matematika", "Biologiya", "Kimyo", "Fizika", "Tarix", "Ona tili", "Ingliz tili", "Boshqa" }); subject.SelectedIndex = 0; Controls.Add(subject);
            AddLabel("Savol", 20, 82);
            question.SetBounds(20, 106, 450, 90); question.Multiline = true; question.ScrollBars = ScrollBars.Vertical; Controls.Add(question);
            AddLabel("Javob", 20, 210);
            answer.SetBounds(20, 234, 450, 130); answer.Multiline = true; answer.ScrollBars = ScrollBars.Vertical; Controls.Add(answer);
            var cancel = new Button { Text = "Bekor qilish", DialogResult = DialogResult.Cancel, Left = 250, Top = 390, Width = 100, Height = 34 };
            var save = new Button { Text = "Saqlash", Left = 365, Top = 390, Width = 105, Height = 34 };
            save.Click += (s, e) => { if (Question.Length == 0 || Answer.Length == 0) { MessageBox.Show("Savol va javobni to'ldiring."); return; } DialogResult = DialogResult.OK; Close(); };
            Controls.Add(cancel); Controls.Add(save); AcceptButton = save; CancelButton = cancel;
        }
        private void AddLabel(string text, int x, int y) { Controls.Add(new Label { Text = text, Left = x, Top = y, AutoSize = true, ForeColor = Color.LightGray }); }
    }

    internal sealed class ScheduleEditor : Form
    {
        private readonly ComboBox day = new ComboBox();
        private readonly DateTimePicker time = new DateTimePicker();
        private readonly ComboBox subject = new ComboBox();
        private readonly TextBox room = new TextBox();
        public string Day { get { return Convert.ToString(day.SelectedItem); } }
        public string Time { get { return time.Value.ToString("HH:mm"); } }
        public string Subject { get { return Convert.ToString(subject.SelectedItem); } }
        public string Room { get { return room.Text.Trim(); } }

        public ScheduleEditor()
        {
            Text = "Dars qo'shish";
            Size = new Size(440, 350);
            StartPosition = FormStartPosition.CenterParent;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = MinimizeBox = false;
            BackColor = Color.FromArgb(19, 25, 37);
            ForeColor = Color.White;
            Font = new Font("Segoe UI", 9F);
            AddLabel("Hafta kuni", 20, 18);
            day.SetBounds(20, 42, 180, 28); day.DropDownStyle = ComboBoxStyle.DropDownList; day.Items.AddRange(new object[] { "Dushanba", "Seshanba", "Chorshanba", "Payshanba", "Juma", "Shanba", "Yakshanba" }); day.SelectedIndex = 0; Controls.Add(day);
            AddLabel("Boshlanish vaqti", 220, 18);
            time.SetBounds(220, 42, 170, 28); time.Format = DateTimePickerFormat.Time; time.ShowUpDown = true; Controls.Add(time);
            AddLabel("Fan", 20, 90);
            subject.SetBounds(20, 114, 370, 28); subject.DropDownStyle = ComboBoxStyle.DropDownList; subject.Items.AddRange(new object[] { "Informatika", "Matematika", "Biologiya", "Kimyo", "Fizika", "Tarix", "Ona tili", "Ingliz tili", "Boshqa" }); subject.SelectedIndex = 0; Controls.Add(subject);
            AddLabel("Xona / izoh", 20, 162);
            room.SetBounds(20, 186, 370, 28); Controls.Add(room);
            var cancel = new Button { Text = "Bekor qilish", DialogResult = DialogResult.Cancel, Left = 175, Top = 240, Width = 100, Height = 34 };
            var save = new Button { Text = "Saqlash", Left = 290, Top = 240, Width = 100, Height = 34 };
            save.Click += (s, e) => { DialogResult = DialogResult.OK; Close(); };
            Controls.Add(cancel); Controls.Add(save); AcceptButton = save; CancelButton = cancel;
        }
        private void AddLabel(string text, int x, int y) { Controls.Add(new Label { Text = text, Left = x, Top = y, AutoSize = true, ForeColor = Color.LightGray }); }
    }
}