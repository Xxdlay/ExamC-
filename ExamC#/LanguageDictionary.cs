using System;
using System.Collections.Generic;

namespace Exam
{
    internal class LanguageDictionary
    {
        private string _dictionaryType;
        private Dictionary<string, List<string>> _entries;

        public string DictionaryType
        {
            get { return _dictionaryType; }
            set { _dictionaryType = value; }
        }

        public Dictionary<string, List<string>> Entries
        {
            get { return _entries; }
            set { _entries = value; }
        }

        public LanguageDictionary()
        {
            _entries = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        }

        public LanguageDictionary(string type)
        {
            _dictionaryType = type;
            _entries = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase);
        }

        public bool AddWord(string word, List<string> translations)
        {
            if (string.IsNullOrWhiteSpace(word) || translations == null || translations.Count == 0)
            {
                return false;
            }

            string key = word.Trim();
            if (_entries.ContainsKey(key))
            {
                return false;
            }

            _entries[key] = new List<string>(translations);
            return true;
        }

        public bool ReplaceWord(string oldWord, string newWord)
        {
            if (string.IsNullOrWhiteSpace(oldWord) || string.IsNullOrWhiteSpace(newWord))
            {
                return false;
            }

            string ok = oldWord.Trim();
            string nk = newWord.Trim();
            if (!_entries.TryGetValue(ok, out List<string> trs))
            {
                return false;
            }

            if (!string.Equals(ok, nk, StringComparison.OrdinalIgnoreCase) && _entries.ContainsKey(nk))
            {
                return false;
            }

            _entries.Remove(ok);
            _entries[nk] = trs;
            return true;
        }

        public bool ReplaceTranslation(string word, string oldTr, string newTr)
        {
            if (string.IsNullOrWhiteSpace(word) || string.IsNullOrWhiteSpace(oldTr) || string.IsNullOrWhiteSpace(newTr))
            {
                return false;
            }

            if (!_entries.TryGetValue(word.Trim(), out List<string> trs))
            {
                return false;
            }

            for (int i = 0; i < trs.Count; i++)
            {
                if (string.Equals(trs[i], oldTr.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    trs[i] = newTr.Trim();
                    return true;
                }
            }
            return false;
        }

        public bool DeleteWord(string word)
        {
            if (string.IsNullOrWhiteSpace(word))
            {
                return false;
            }
            return _entries.Remove(word.Trim());
        }

        public bool DeleteTranslation(string word, string tr, out string msg)
        {
            msg = string.Empty;
            if (string.IsNullOrWhiteSpace(word) || string.IsNullOrWhiteSpace(tr))
            {
                msg = "Bad input.";
                return false;
            }

            if (!_entries.TryGetValue(word.Trim(), out List<string> trs))
            {
                msg = "Word not found.";
                return false;
            }

            if (trs.Count <= 1)
            {
                msg = "Cannot delete last translation.";
                return false;
            }

            for (int i = 0; i < trs.Count; i++)
            {
                if (string.Equals(trs[i], tr.Trim(), StringComparison.OrdinalIgnoreCase))
                {
                    trs.RemoveAt(i);
                    msg = "Translation deleted.";
                    return true;
                }
            }

            msg = "Translation not found.";
            return false;
        }

        public List<string> GetTranslations(string word)
        {
            if (!string.IsNullOrWhiteSpace(word) && _entries.TryGetValue(word.Trim(), out List<string> trs))
            {
                return trs;
            }
            return null;
        }

        public void DisplayAll()
        {
            if (_entries.Count == 0)
            {
                Console.WriteLine("Empty.");
                return;
            }

            foreach (KeyValuePair<string, List<string>> kv in _entries)
            {
                Console.WriteLine($"  {kv.Key} -> {string.Join(", ", kv.Value)}");
            }
        }
    }
}