using System;
using System.IO;
using System.Text.Json;

namespace MagazineApp
{
    public class Magazine
    {
        public string Title { get; set; }
        public string Publisher { get; set; }
        public DateTime ReleaseDate { get; set; }
        public int PageCount { get; set; }

        public override string ToString()
        {
            return $"Magazine Title:    {Title}\n" +
                   $"Publisher:         {Publisher}\n" +
                   $"Release Date:      {ReleaseDate.ToShortDateString()}\n" +
                   $"Page Count:        {PageCount}\n";
        }
    }

    class Program
    {
        private const string FilePath = "magazine.json";

        static void Main()
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.InputEncoding = System.Text.Encoding.UTF8;

            Magazine magazine = null;
            bool exit = false;
            string errorMessage = "";

            while (!exit)
            {
                Console.Clear();
                if (!string.IsNullOrEmpty(errorMessage))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(errorMessage);
                    Console.ResetColor();
                    errorMessage = "";
                }

                Console.WriteLine("PROGRAM MENU");
                Console.WriteLine("1. Enter magazine information");
                Console.WriteLine("2. Display magazine information");
                Console.WriteLine("3. Save magazine to file (Serialization)");
                Console.WriteLine("4. Load magazine from file (Deserialization)");
                Console.WriteLine("5. Exit");
                Console.Write("Select an option (1-5): ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        magazine = InputMagazineData();
                        break;
                    case "2":
                        Console.Clear();
                        DisplayMagazine(magazine);
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;
                    case "3":
                        Console.Clear();
                        SerializeAndSave(magazine);
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;
                    case "4":
                        Console.Clear();
                        magazine = LoadAndDeserialize();
                        Console.WriteLine("\nPress any key to return to menu...");
                        Console.ReadKey();
                        break;
                    case "5":
                        exit = true;
                        Console.Clear();
                        Console.WriteLine("Exiting program.");
                        break;
                    default:
                        errorMessage = "Error: Invalid choice. Please try again.";
                        break;
                }
            }
        }

        static Magazine InputMagazineData()
        {
            Magazine mag = new Magazine();
            string innerError = "";

            Console.Clear();
            Console.WriteLine("Enter Magazine Data");
            Console.Write("Enter magazine title: ");
            mag.Title = Console.ReadLine();

            Console.Write("Enter publisher name: ");
            mag.Publisher = Console.ReadLine();

            DateTime date;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("-Enter Magazine Data");
                Console.WriteLine($"Enter magazine title: {mag.Title}");
                Console.WriteLine($"Enter publisher name: {mag.Publisher}");

                if (!string.IsNullOrEmpty(innerError))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(innerError);
                    Console.ResetColor();
                    innerError = "";
                }

                Console.Write("Enter release date (YYYY-MM-DD or DD.MM.YYYY): ");
                if (DateTime.TryParse(Console.ReadLine(), out date))
                {
                    mag.ReleaseDate = date;
                    break;
                }
                innerError = "Error: Invalid date format. Please try again.";
            }

            int pages;
            while (true)
            {
                Console.Clear();
                Console.WriteLine("Enter Magazine Data");
                Console.WriteLine($"Enter magazine title: {mag.Title}");
                Console.WriteLine($"Enter publisher name: {mag.Publisher}");
                Console.WriteLine($"Enter release date: {mag.ReleaseDate.ToShortDateString()}");

                if (!string.IsNullOrEmpty(innerError))
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(innerError);
                    Console.ResetColor();
                    innerError = "";
                }

                Console.Write("Enter page count: ");
                if (int.TryParse(Console.ReadLine(), out pages) && pages > 0)
                {
                    mag.PageCount = pages;
                    break;
                }
                innerError = "Error: Page count must be a positive integer.";
            }

            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("Success: Data successfully saved to RAM!");
            Console.ResetColor();
            Console.WriteLine("\nPress any key to return to menu...");
            Console.ReadKey();

            return mag;
        }

        static void DisplayMagazine(Magazine mag)
        {
            if (mag == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: No data to display. Please enter or load data first.");
                Console.ResetColor();
                return;
            }

            Console.WriteLine("Magazine Information");
            Console.WriteLine(mag.ToString());
        }

        static void SerializeAndSave(Magazine mag)
        {
            if (mag == null)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Error: No data to save. Please create a magazine first.");
                Console.ResetColor();
                return;
            }

            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonString = JsonSerializer.Serialize(mag, options);
                File.WriteAllText(FilePath, jsonString);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Success: Magazine successfully serialized and saved to '{FilePath}'!");
                Console.ResetColor();
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Save Error: {ex.Message}");
                Console.ResetColor();
            }
        }

        static Magazine LoadAndDeserialize()
        {
            if (!File.Exists(FilePath))
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Error: File {FilePath} not found. Please save data first.");
                Console.ResetColor();
                return null;
            }

            try
            {
                string jsonString = File.ReadAllText(FilePath);
                Magazine mag = JsonSerializer.Deserialize<Magazine>(jsonString);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"Success: Data successfully loaded from '{FilePath}' and deserialized!");
                Console.ResetColor();
                return mag;
            }
            catch (Exception ex)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine($"Load/Deserialization Error: {ex.Message}");
                Console.ResetColor();
                return null;
            }
        }
    }
}