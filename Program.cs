using System;
using System.Collections.Generic;
using Bogus;
using Serilog;

namespace FakeUserGeneratorApp
{
    public class User
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string PhoneNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }

        public override string ToString()
        {
            return $"\n\n{FirstName} {LastName}\nTel: {PhoneNumber}\nEmail: {Email}\nAddress: {Address}";
        }
    }

    public class FakeUserGenerator
    {
        private readonly Faker<User> _userFaker;

        public FakeUserGenerator()
        {
            _userFaker = new Faker<User>("de")
                .RuleFor(u => u.FirstName, f => f.Name.FirstName())
                .RuleFor(u => u.LastName, f => f.Name.LastName())
                .RuleFor(u => u.PhoneNumber, f => f.Phone.PhoneNumber())
                .RuleFor(u => u.Email, f => f.Internet.Email())
                .RuleFor(u => u.Address, f => f.Address.FullAddress());

            Log.Information("Generator initialized.");
        }
        public User Generate()
        {
            var user = _userFaker.Generate();
            Log.Debug($"Generated user: {user.FirstName} {user.LastName}");
            return user;
        }

        public List<User> GenerateList(int count)
        {
            Log.Information($"Generating {count} users...");
            return _userFaker.Generate(count);
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.InputEncoding = System.Text.Encoding.UTF8;
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Log.Logger = new LoggerConfiguration()
                .MinimumLevel.Debug()
                .WriteTo.Console()
                .WriteTo.File("log.txt")
                .CreateLogger();

            Log.Information("Program started.");

            var generator = new FakeUserGenerator();
            Console.WriteLine("\nSingle User");
            User singleUser = generator.Generate();
            Console.WriteLine(singleUser);

            Console.WriteLine("\nBatch Generation");
            List<User> usersList = generator.GenerateList(3);
            foreach (var user in usersList)
            {
                Console.WriteLine(user);
            }

            Log.CloseAndFlush();
        }
    }
}