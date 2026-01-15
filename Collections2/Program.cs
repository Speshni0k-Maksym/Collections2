namespace Collections2
{
    using System;
    using System.Collections.Generic;
    using System.Linq;

    namespace WordCollection
    {
        class Program
        {
            static List<string> words = new List<string>();

            static void Main(string[] args)
            {
                bool running = true;

                while (running)
                {
                    Console.WriteLine("\n=== Word Collection Menu ===");
                    Console.WriteLine("1. Enter array of words");
                    Console.WriteLine("2. Display all words");
                    Console.WriteLine("3. Display words by length");
                    Console.WriteLine("4. Delete specific element");
                    Console.WriteLine("5. Add element");
                    Console.WriteLine("6. Exit");
                    Console.Write("Select option: ");

                    string choice = Console.ReadLine();

                    switch (choice)
                    {
                        case "1":
                            EnterWords();
                            break;
                        case "2":
                            DisplayAllWords();
                            break;
                        case "3":
                            DisplayWordsByLength();
                            break;
                        case "4":
                            DeleteElement();
                            break;
                        case "5":
                            AddElement();
                            break;
                        case "6":
                            running = false;
                            Console.WriteLine("Goodbye!");
                            break;
                        default:
                            Console.WriteLine("Invalid option!");
                            break;
                    }
                }
            }

            static void EnterWords()
            {
                words.Clear();
                Console.WriteLine("Enter words separated by spaces or commas:");
                string input = Console.ReadLine();

                char[] separators = new char[] { ' ', ',', ';', '\t' };
                string[] inputWords = input.Split(separators, StringSplitOptions.RemoveEmptyEntries);

                words.AddRange(inputWords);
                Console.WriteLine($"Added {inputWords.Length} words to collection.");
            }

            static void DisplayAllWords()
            {
                if (words.Count == 0)
                {
                    Console.WriteLine("Collection is empty!");
                    return;
                }

                Console.WriteLine($"Total words: {words.Count}");
                for (int i = 0; i < words.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {words[i]} (length: {words[i].Length})");
                }
            }

            static void DisplayWordsByLength()
            {
                if (words.Count == 0)
                {
                    Console.WriteLine("Collection is empty!");
                    return;
                }

                Console.Write("Enter word length: ");
                if (int.TryParse(Console.ReadLine(), out int length) && length >= 0)
                {
                    var filteredWords = words.Where(w => w.Length == length).ToList();

                    if (filteredWords.Count == 0)
                    {
                        Console.WriteLine($"No words with length {length} found.");
                    }
                    else
                    {
                        Console.WriteLine($"Words with length {length}:");
                        foreach (var word in filteredWords)
                        {
                            Console.WriteLine($"- {word}");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Invalid length!");
                }
            }

            static void DeleteElement()
            {
                if (words.Count == 0)
                {
                    Console.WriteLine("Collection is empty!");
                    return;
                }

                DisplayAllWords();
                Console.Write("Enter element number to delete (1 to {0}): ", words.Count);

                if (int.TryParse(Console.ReadLine(), out int index) && index >= 1 && index <= words.Count)
                {
                    string removedWord = words[index - 1];
                    words.RemoveAt(index - 1);
                    Console.WriteLine($"Removed: '{removedWord}'");
                }
                else
                {
                    Console.WriteLine("Invalid index!");
                }
            }

            static void AddElement()
            {
                Console.Write("Enter word to add: ");
                string word = Console.ReadLine().Trim();

                if (!string.IsNullOrEmpty(word))
                {
                    words.Add(word);
                    Console.WriteLine($"Added: '{word}'");
                }
                else
                {
                    Console.WriteLine("Word cannot be empty!");
                }
            }
        }
    }
}
