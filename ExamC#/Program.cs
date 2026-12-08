using System;
using System.Collections.Generic;

namespace Exam
{
    internal class Program
    {
        static void Main(string[] args)
        {
            DictionaryStorage storage = new DictionaryStorage("dictionaries");
            List<LanguageDictionary> dicts = storage.LoadAll();

            while (true)
            {
                Console.WriteLine("\n1. Create dict | 2. Open dict | 3. List dicts | 0. Exit");
                string choice = Console.ReadLine();
                if (choice == "0")
                {
                    break;
                }

                if (choice == "1")
                {
                    Console.Write("Type (e.g. En-Uk): ");
                    string type = Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(type))
                    {
                        LanguageDictionary dict = new LanguageDictionary(type.Trim());
                        dicts.Add(dict);
                        storage.Save(dict);
                        Console.WriteLine("Created.");
                    }
                }
                else if (choice == "2")
                {
                    LanguageDictionary dict = PickDict(dicts);
                    if (dict != null)
                    {
                        DictMenu(dict, storage);
                    }
                }
                else if (choice == "3")
                {
                    PrintDicts(dicts);
                }
            }
        }

        static void PrintDicts(List<LanguageDictionary> dicts)
        {
            if (dicts.Count == 0)
            {
                Console.WriteLine("No dictionaries.");
                return;
            }

            for (int i = 0; i < dicts.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {dicts[i].DictionaryType} ({dicts[i].Entries.Count} words)");
            }
        }

        static LanguageDictionary PickDict(List<LanguageDictionary> dicts)
        {
            PrintDicts(dicts);
            if (dicts.Count == 0)
            {
                return null;
            }

            Console.Write("Number (0 - back): ");
            if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= dicts.Count)
            {
                return dicts[index - 1];
            }
            return null;
        }

        static void DictMenu(LanguageDictionary dict, DictionaryStorage storage)
        {
            while (true)
            {
                Console.WriteLine($"\n[{dict.DictionaryType}] 1.Add | 2.RepWord | 3.RepTr | 4.DelWord | 5.DelTr | 6.Search | 7.Export | 8.All | 0.Back");
                string choice = Console.ReadLine();
                if (choice == "0")
                {
                    break;
                }

                switch (choice)
                {
                    case "1":
                        Console.Write("Word: ");
                        string word = Console.ReadLine();
                        Console.Write("Translations (comma-separated): ");
                        List<string> trs = ParseList(Console.ReadLine());
                        if (dict.AddWord(word, trs))
                        {
                            storage.Save(dict);
                            Console.WriteLine("Added.");
                        }
                        else
                        {
                            Console.WriteLine("Error (empty or exists).");
                        }
                        break;

                    case "2":
                        Console.Write("Old word: ");
                        string oldWord = Console.ReadLine();
                        Console.Write("New word: ");
                        string newWord = Console.ReadLine();
                        if (dict.ReplaceWord(oldWord, newWord))
                        {
                            storage.Save(dict);
                            Console.WriteLine("Replaced.");
                        }
                        else
                        {
                            Console.WriteLine("Error.");
                        }
                        break;

                    case "3":
                        Console.Write("Word: ");
                        string sw = Console.ReadLine();
                        Console.Write("Old translation: ");
                        string otr = Console.ReadLine();
                        Console.Write("New translation: ");
                        string ntr = Console.ReadLine();
                        if (dict.ReplaceTranslation(sw, otr, ntr))
                        {
                            storage.Save(dict);
                            Console.WriteLine("Replaced.");
                        }
                        else
                        {
                            Console.WriteLine("Error.");
                        }
                        break;

                    case "4":
                        Console.Write("Word to delete: ");
                        if (dict.DeleteWord(Console.ReadLine()))
                        {
                            storage.Save(dict);
                            Console.WriteLine("Deleted.");
                        }
                        else
                        {
                            Console.WriteLine("Not found.");
                        }
                        break;

                    case "5":
                        Console.Write("Word: ");
                        string dw = Console.ReadLine();
                        Console.Write("Translation to delete: ");
                        string dtr = Console.ReadLine();
                        if (dict.DeleteTranslation(dw, dtr, out string msg))
                        {
                            storage.Save(dict);
                        }
                        Console.WriteLine(msg);
                        break;

                    case "6":
                        Console.Write("Search: ");
                        List<string> found = dict.GetTranslations(Console.ReadLine());
                        if (found == null)
                        {
                            Console.WriteLine("Not found.");
                        }
                        else
                        {
                            Console.WriteLine(string.Join(", ", found));
                        }
                        break;

                    case "7":
                        Console.Write("Export word: ");
                        string ew = Console.ReadLine();
                        List<string> etr = dict.GetTranslations(ew);
                        if (etr != null)
                        {
                            string path = storage.ExportWord(dict.DictionaryType, ew, etr);
                            Console.WriteLine("Saved to: " + path);
                        }
                        else
                        {
                            Console.WriteLine("Not found.");
                        }
                        break;

                    case "8":
                        dict.DisplayAll();
                        break;
                }
            }
        }

        static List<string> ParseList(string raw)
        {
            List<string> res = new List<string>();
            if (string.IsNullOrWhiteSpace(raw))
            {
                return res;
            }

            string[] parts = raw.Split(',');
            foreach (string part in parts)
            {
                string trimmed = part.Trim();
                if (trimmed.Length > 0 && !res.Contains(trimmed))
                {
                    res.Add(trimmed);
                }
            }
            return res;
        }
    }
}