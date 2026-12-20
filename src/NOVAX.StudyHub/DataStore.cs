using System;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace NOVAX.StudyHub
{
    internal static class DataStore
    {
        private static readonly string Folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "NOVAX", "StudyHub");
        public static readonly string FilePath = Path.Combine(Folder, "study-data.json");

        private static JavaScriptSerializer Serializer()
        {
            return new JavaScriptSerializer { MaxJsonLength = Int32.MaxValue, RecursionLimit = 100 };
        }

        public static AppData Load()
        {
            try
            {
                if (!File.Exists(FilePath)) return new AppData();
                string json = File.ReadAllText(FilePath, Encoding.UTF8);
                var loaded = Serializer().Deserialize<AppData>(json);
                if (loaded == null) return new AppData();
                if (loaded.Tasks == null) loaded.Tasks = new System.Collections.Generic.List<TaskItem>();
                if (loaded.Notes == null) loaded.Notes = new System.Collections.Generic.List<NoteItem>();
                if (loaded.Cards == null) loaded.Cards = new System.Collections.Generic.List<FlashCard>();
                if (loaded.Schedule == null) loaded.Schedule = new System.Collections.Generic.List<ScheduleItem>();
                if (loaded.FocusSessions == null) loaded.FocusSessions = new System.Collections.Generic.List<FocusSession>();
                return loaded;
            }
            catch
            {
                return new AppData();
            }
        }

        public static void Save(AppData data)
        {
            Directory.CreateDirectory(Folder);
            string json = Serializer().Serialize(data);
            string temp = FilePath + ".tmp";
            File.WriteAllText(temp, json, new UTF8Encoding(false));
            if (File.Exists(FilePath))
            {
                string previous = FilePath + ".bak";
                try { if (File.Exists(previous)) File.Delete(previous); File.Replace(temp, FilePath, previous); }
                catch { File.Copy(temp, FilePath, true); File.Delete(temp); }
            }
            else File.Move(temp, FilePath);
        }

        public static AppData Import(string path)
        {
            string json = File.ReadAllText(path, Encoding.UTF8);
            var imported = Serializer().Deserialize<AppData>(json);
            if (imported == null) throw new InvalidDataException("Backup file is empty or invalid.");
            if (imported.Tasks == null || imported.Notes == null || imported.Cards == null ||
                imported.Schedule == null || imported.FocusSessions == null)
                throw new InvalidDataException("Backup is missing required data sections.");
            return imported;
        }

        public static void Export(AppData data, string path)
        {
            File.WriteAllText(path, Serializer().Serialize(data), new UTF8Encoding(false));
        }
    }
}