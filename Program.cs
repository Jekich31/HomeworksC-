using System;

namespace PlayDestructorElement
{
    public class Play
    {
        private string _title;
        private string _authorFullName;
        private string _genre;
        private int _year;

        public string Title
        {
            get => _title;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Play title cannot be empty.");
                _title = value;
            }
        }

        public string AuthorFullName
        {
            get => _authorFullName;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Author's full name cannot be empty.");
                _authorFullName = value;
            }
        }

        public string Genre
        {
            get => _genre;
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Genre cannot be empty.");
                _genre = value;
            }
        }

        public int Year
        {
            get => _year;
            set
            {
                if (value < 0 || value > DateTime.Now.Year)
                    throw new ArgumentException("Invalid release year specified.");
                _year = value;
            }
        }

        public Play(string title, string authorFullName, string genre, int year)
        {
            Title = title;
            AuthorFullName = authorFullName;
            Genre = genre;
            Year = year;
            Console.WriteLine($"Created play \"{Title}\" (Author: {AuthorFullName}).");
        }

        public void DisplayInfo()
        {
            Console.WriteLine($"\nPlay Information\n");
            Console.WriteLine($"Title: {Title}");
            Console.WriteLine($"Author: {AuthorFullName}");
            Console.WriteLine($"Genre: {Genre}");
            Console.WriteLine($"Release Year: {Year}\n");
        }

        ~Play()
        {
            Console.WriteLine($"Play object {_title} has been successfully removed from memory.");
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Program Start");

            Console.WriteLine("\n1. Testing object creation and its methods:");
            Play myPlay = new Play("Hamlet", "William Shakespeare", "Tragedy", 1603);
            myPlay.DisplayInfo();

            Console.WriteLine("\n2. Demonstrating destructor execution:");
            CreateAndDropPlay();

            Console.WriteLine("\nInvoking Garbage Collector (GC)...");
            GC.Collect();
            GC.WaitForPendingFinalizers();

            Console.WriteLine("\nProgram Finish");
        }

        static void CreateAndDropPlay()
        {
            Play temporaryPlay = new Play("Pygmalion", "George Bernard Shaw", "Comedy", 1913);
            temporaryPlay.DisplayInfo();

            Console.WriteLine("Method execution finishes. The 'temporaryPlay' object goes out of scope.");
        }
    }
}