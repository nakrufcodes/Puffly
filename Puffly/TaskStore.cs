using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace Puffly
{
    public class TaskItem
    {
        public string Title { get; set; } = "";
        public bool Done { get; set; }
    }
    public static class TaskStore
    {
        private static readonly string FilePath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "Puffly", "tasks.json");

        public static ObservableCollection<TaskItem> Load()
        {
            try
            {
                if (File.Exists(FilePath))
                {
                    string json = File.ReadAllText(FilePath);
                    var list = JsonSerializer.Deserialize<List<TaskItem>>(json);
                    if (list != null)
                        return new ObservableCollection<TaskItem>(list);
                }
            }
            catch
            {
            }

            return new ObservableCollection<TaskItem>();
        }

        public static void Save(ObservableCollection<TaskItem> tasks)
        {
            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(FilePath));
                string json = JsonSerializer.Serialize(tasks.ToList());
                File.WriteAllText(FilePath, json);
            }
            catch
            {
            }
        }
    }
}
