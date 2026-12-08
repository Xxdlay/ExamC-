using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace Exam
{
    internal class DictionaryStorage
    {
        private readonly string _dir;
        private readonly JsonSerializerOptions _opts;

        public DictionaryStorage(string dir)
        {
            _dir = dir;
            _opts = new JsonSerializerOptions
            {
                WriteIndented = true
            };
            Directory.CreateDirectory(_dir);
        }

        public void Save(LanguageDictionary dict)
        {
            if (dict == null)
            {
                return;
            }

            string path = Path.Combine(_dir, SafeName(dict.DictionaryType) + ".json");
            File.WriteAllText(path, JsonSerializer.Serialize(dict, _opts));
        }

        public List<LanguageDictionary> LoadAll()
        {
            List<LanguageDictionary> list = new List<LanguageDictionary>();
            if (!Directory.Exists(_dir))
            {
                return list;
            }

            string[] files = Directory.GetFiles(_dir, "*.json");
            foreach (string file in files)
            {
                try
                {
                    string json = File.ReadAllText(file);
                    LanguageDictionary d = JsonSerializer.Deserialize<LanguageDictionary>(json, _opts);
                    if (d != null)
                    {
                        if (d.Entries == null)
                        {
                            d.Entries = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
                        }
                        else
                        {
                            d.Entries = new Dictionary<string, List<string>>(d.Entries, StringComparer.OrdinalIgnoreCase);
                        }
                        list.Add(d);
                    }
                }
                catch
                {
                }
            }
            return list;
        }

        public string ExportWord(string dictType, string word, List<string> trs)
        {
            string path = Path.Combine(_dir, $"export_{SafeName(dictType)}_{SafeName(word)}.txt");
            string text = $"Dictionary: {dictType}\nWord: {word.Trim()}\nTranslations:\n- " + string.Join("\n- ", trs);
            File.WriteAllText(path, text);
            return path;
        }

        private string SafeName(string s)
        {
            if (string.IsNullOrWhiteSpace(s))
            {
                return "dict";
            }

            char[] invalid = Path.GetInvalidFileNameChars();
            foreach (char c in invalid)
            {
                s = s.Replace(c, '_');
            }
            return s.Trim().Replace(' ', '_');
        }
    }
}