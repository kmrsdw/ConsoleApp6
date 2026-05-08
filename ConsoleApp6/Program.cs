using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace DictionariesApp
{
    class Program
    {
        static Dictionary<string, List<string>> dictionary =
            new Dictionary<string, List<string>>();

        static string currentDictionaryName = "";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine("=== СЛОВНИКИ ===");
                Console.WriteLine("1. Створити словник");
                Console.WriteLine("2. Відкрити словник");
                Console.WriteLine("0. Вихід");

                Console.Write("\nВаш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        CreateDictionary();
                        break;

                    case "2":
                        OpenDictionary();
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір");
                        Pause();
                        break;
                }
            }
        }

        static void CreateDictionary()
        {
            Console.Clear();

            Console.WriteLine("Тип словника:");
            Console.WriteLine("Наприклад:");
            Console.WriteLine("english-russian");
            Console.WriteLine("russian-english");

            Console.Write("\nВведіть назву словника: ");

            currentDictionaryName = Console.ReadLine();

            dictionary = new Dictionary<string, List<string>>();

            SaveDictionary();

            Console.WriteLine("Словник створено.");

            Pause();

            DictionaryMenu();
        }

        static void OpenDictionary()
        {
            Console.Clear();

            string[] files = Directory.GetFiles(Environment.CurrentDirectory, "*.json");

            if (files.Length == 0)
            {
                Console.WriteLine("Словників немає.");
                Pause();
                return;
            }

            Console.WriteLine("Список словників:\n");

            for (int i = 0; i < files.Length; i++)
            {
                Console.WriteLine($"{i + 1}. {Path.GetFileNameWithoutExtension(files[i])}");
            }

            Console.Write("\nВиберіть словник: ");

            int index = int.Parse(Console.ReadLine()) - 1;

            if (index < 0 || index >= files.Length)
            {
                Console.WriteLine("Невірний вибір.");
                Pause();
                return;
            }

            currentDictionaryName =
                Path.GetFileNameWithoutExtension(files[index]);

            LoadDictionary();

            DictionaryMenu();
        }

        static void DictionaryMenu()
        {
            while (true)
            {
                Console.Clear();

                Console.WriteLine($"=== СЛОВНИК: {currentDictionaryName} ===");

                Console.WriteLine("1. Додати слово");
                Console.WriteLine("2. Замінити слово");
                Console.WriteLine("3. Видалити слово");
                Console.WriteLine("4. Додати переклад");
                Console.WriteLine("5. Видалити переклад");
                Console.WriteLine("6. Знайти переклад");
                Console.WriteLine("7. Експорт слова");
                Console.WriteLine("8. Показати словник");
                Console.WriteLine("9. Повернутися назад");

                Console.Write("\nВаш вибір: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddWord();
                        break;

                    case "2":
                        ReplaceWord();
                        break;

                    case "3":
                        DeleteWord();
                        break;

                    case "4":
                        AddTranslation();
                        break;

                    case "5":
                        DeleteTranslation();
                        break;

                    case "6":
                        FindTranslation();
                        break;

                    case "7":
                        ExportWord();
                        break;

                    case "8":
                        ShowDictionary();
                        break;

                    case "9":
                        return;

                    default:
                        Console.WriteLine("Невірний вибір");
                        Pause();
                        break;
                }
            }
        }

        static void AddWord()
        {
            Console.Clear();

            Console.Write("Введіть слово: ");

            string word = Console.ReadLine();

            if (dictionary.ContainsKey(word))
            {
                Console.WriteLine("Слово вже існує.");
                Pause();
                return;
            }

            dictionary[word] = new List<string>();

            Console.Write("Введіть переклад: ");

            string translation = Console.ReadLine();

            dictionary[word].Add(translation);

            SaveDictionary();

            Console.WriteLine("Слово додано.");

            Pause();
        }

        static void ReplaceWord()
        {
            Console.Clear();

            Console.Write("Старе слово: ");

            string oldWord = Console.ReadLine();

            if (!dictionary.ContainsKey(oldWord))
            {
                Console.WriteLine("Слово не знайдено.");
                Pause();
                return;
            }

            Console.Write("Нове слово: ");

            string newWord = Console.ReadLine();

            dictionary[newWord] = dictionary[oldWord];

            dictionary.Remove(oldWord);

            SaveDictionary();

            Console.WriteLine("Слово замінено.");

            Pause();
        }

        static void DeleteWord()
        {
            Console.Clear();

            Console.Write("Введіть слово: ");

            string word = Console.ReadLine();

            if (dictionary.Remove(word))
            {
                SaveDictionary();

                Console.WriteLine("Слово видалено.");
            }
            else
            {
                Console.WriteLine("Слово не знайдено.");
            }

            Pause();
        }

        static void AddTranslation()
        {
            Console.Clear();

            Console.Write("Введіть слово: ");

            string word = Console.ReadLine();

            if (!dictionary.ContainsKey(word))
            {
                Console.WriteLine("Слово не знайдено.");
                Pause();
                return;
            }

            Console.Write("Новий переклад: ");

            string translation = Console.ReadLine();

            dictionary[word].Add(translation);

            SaveDictionary();

            Console.WriteLine("Переклад додано.");

            Pause();
        }

        static void DeleteTranslation()
        {
            Console.Clear();

            Console.Write("Введіть слово: ");

            string word = Console.ReadLine();

            if (!dictionary.ContainsKey(word))
            {
                Console.WriteLine("Слово не знайдено.");
                Pause();
                return;
            }

            if (dictionary[word].Count == 1)
            {
                Console.WriteLine("Не можна видалити останній переклад.");
                Pause();
                return;
            }

            Console.WriteLine("\nПереклади:");

            for (int i = 0; i < dictionary[word].Count; i++)
            {
                Console.WriteLine($"{i + 1}. {dictionary[word][i]}");
            }

            Console.Write("\nНомер перекладу: ");

            int index = int.Parse(Console.ReadLine()) - 1;

            if (index >= 0 && index < dictionary[word].Count)
            {
                dictionary[word].RemoveAt(index);

                SaveDictionary();

                Console.WriteLine("Переклад видалено.");
            }
            else
            {
                Console.WriteLine("Невірний номер.");
            }

            Pause();
        }

        static void FindTranslation()
        {
            Console.Clear();

            Console.Write("Введіть слово: ");

            string word = Console.ReadLine();

            if (dictionary.ContainsKey(word))
            {
                Console.WriteLine("\nПереклади:");

                foreach (string translation in dictionary[word])
                {
                    Console.WriteLine("- " + translation);
                }
            }
            else
            {
                Console.WriteLine("Слово не знайдено.");
            }

            Pause();
        }

        static void ExportWord()
        {
            Console.Clear();

            Console.Write("Введіть слово: ");

            string word = Console.ReadLine();

            if (!dictionary.ContainsKey(word))
            {
                Console.WriteLine("Слово не знайдено.");
                Pause();
                return;
            }

            string fileName = word + "_export.txt";

            using (StreamWriter writer = new StreamWriter(fileName))
            {
                writer.WriteLine("Слово: " + word);

                writer.WriteLine("Переклади:");

                foreach (string translation in dictionary[word])
                {
                    writer.WriteLine("- " + translation);
                }
            }

            Console.WriteLine("Експорт виконано.");

            Pause();
        }

        static void ShowDictionary()
        {
            Console.Clear();

            if (dictionary.Count == 0)
            {
                Console.WriteLine("Словник порожній.");
            }
            else
            {
                foreach (var item in dictionary)
                {
                    Console.WriteLine($"\n{item.Key}");

                    foreach (string translation in item.Value)
                    {
                        Console.WriteLine("- " + translation);
                    }
                }
            }

            Pause();
        }

        static void SaveDictionary()
        {
            string json =
                JsonSerializer.Serialize(dictionary,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(currentDictionaryName + ".json", json);
        }

        static void LoadDictionary()
        {
            string fileName = currentDictionaryName + ".json";

            if (File.Exists(fileName))
            {
                string json = File.ReadAllText(fileName);

                dictionary =
                    JsonSerializer.Deserialize
                    <Dictionary<string, List<string>>>(json);
            }
        }

        static void Pause()
        {
            Console.WriteLine("\nНатисніть Enter...");
            Console.ReadLine();
        }
    }
}