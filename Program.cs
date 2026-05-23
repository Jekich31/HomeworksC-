class Program
{
    static void Main(string[] args)
    {
        CourseManager manager = new CourseManager();

        Student s1 = new Student(1, "Ivan Petrov", "КН-21");
        Student s2 = new Student(2, "Maria Kovalchuk", "КН-21");
        Student s3 = new Student(3, "Oleg Sidorенко", "IPS-12");

        manager.AddOrUpdateStudent(s1);
        manager.AddOrUpdateStudent(s2);
        manager.AddOrUpdateStudent(s3);

        // Додаємо курси та прогрес
        manager.AddOrUpdateProgress(1, new CourseProgress("C# Basic", 95.5, 4, "Collections"));
        manager.AddOrUpdateProgress(1, new CourseProgress("Database Systems", 80.0, 2, "SQL Select"));

        manager.AddOrUpdateProgress(2, new CourseProgress("C# Basic", 98.0, 5, "LINQ"));

        manager.AddOrUpdateProgress(3, new CourseProgress("C# Basic", 62.3, 1, "Classes"));

        manager.AddOrUpdateStudent(new Student(1, "Ivan Petrov", "КН-22"));

        manager.FilterByGroup("КН-21");
        manager.FilterByMinScore(90); 

        // Сортування
        manager.SortByAverageScore();

        Console.ReadLine();
    }
}