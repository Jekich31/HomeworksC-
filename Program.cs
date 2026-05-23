using System;
using System.Collections.Generic;

class Program
{
    class Firm
    {
        public string Name { get; set; }
        public DateTime FoundedDate { get; set; }
        public string Profile { get; set; }
        public string DirectorName { get; set; }
        public int EmployeesCount { get; set; }
        public string Address { get; set; }

        public void PrintInfo()
        {
            Console.WriteLine($"Firm: \"{Name}\" | Profile: {Profile} | Director: {DirectorName}");
            Console.WriteLine($"Employees: {EmployeesCount} | Address: {Address} | Founded: {FoundedDate.ToShortDateString()}\n");
        }
    }

    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        List<Firm> firms = new List<Firm>
        {
            new Firm { Name = "Super Food", FoundedDate = new DateTime(2020, 5, 10), Profile = "Marketing", DirectorName = "John White", EmployeesCount = 150, Address = "London, Baker St 221B" },
            new Firm { Name = "Tech Solutions", FoundedDate = DateTime.Today.AddDays(-123), Profile = "IT", DirectorName = "Alex Black", EmployeesCount = 80, Address = "Kyiv, Khreshchatyk 1" },
            new Firm { Name = "White Soft", FoundedDate = new DateTime(2015, 3, 1), Profile = "IT", DirectorName = "Andrew Black", EmployeesCount = 250, Address = "London, Piccadilly 4" },
            new Firm { Name = "Media Growth", FoundedDate = new DateTime(2025, 1, 15), Profile = "Marketing", DirectorName = "Sarah Green", EmployeesCount = 450, Address = "New York, 5th Ave" },
            new Firm { Name = "Fast Food Station", FoundedDate = DateTime.Today.AddDays(-50), Profile = "Restaurant", DirectorName = "Tom White", EmployeesCount = 120, Address = "Liverpool, Street 5" }
        };

        Console.WriteLine("1. Information about all firms");
        foreach (var f in firms) f.PrintInfo();

        Console.WriteLine("\n2. Firms containing 'Food' in their name\n");
        foreach (var f in firms)
            if (f.Name.Contains("Food", StringComparison.OrdinalIgnoreCase)) f.PrintInfo();

        Console.WriteLine("\n3. Firms operating in Marketing\n");
        foreach (var f in firms)
            if (f.Profile.Equals("Marketing", StringComparison.OrdinalIgnoreCase)) f.PrintInfo();

        Console.WriteLine("\n4. Firms operating in Marketing or IT\n");
        foreach (var f in firms)
            if (f.Profile.Equals("Marketing", StringComparison.OrdinalIgnoreCase) || f.Profile.Equals("IT", StringComparison.OrdinalIgnoreCase)) f.PrintInfo();

        Console.WriteLine("\n5. Firms with more than 100 employees\n");
        foreach (var f in firms)
            if (f.EmployeesCount > 100) f.PrintInfo();

        Console.WriteLine("\n6. Firms with 100 to 300 employees\n");
        foreach (var f in firms)
            if (f.EmployeesCount >= 100 && f.EmployeesCount <= 300) f.PrintInfo();

        Console.WriteLine("\n7. Firms located in London\n");
        foreach (var f in firms)
            if (f.Address.Contains("London", StringComparison.OrdinalIgnoreCase)) f.PrintInfo();

        Console.WriteLine("\n8. Firms where the director's last name is White\n");
        foreach (var f in firms)
            if (f.DirectorName.Contains("White", StringComparison.OrdinalIgnoreCase)) f.PrintInfo();

        Console.WriteLine("\n9. Firms founded more than 2 years ago\n");
        foreach (var f in firms)
            if (f.FoundedDate < DateTime.Today.AddYears(-2)) f.PrintInfo();

        Console.WriteLine("\n10. Firms founded exactly 123 days ago\n");
        foreach (var f in firms)
            if ((DateTime.Today - f.FoundedDate).Days == 123) f.PrintInfo();

        Console.WriteLine("\n11. Director Black and name contains White\n");
        foreach (var f in firms)
            if (f.DirectorName.Contains("Black", StringComparison.OrdinalIgnoreCase) && f.Name.Contains("White", StringComparison.OrdinalIgnoreCase)) f.PrintInfo();
    }
}