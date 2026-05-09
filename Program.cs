using System;

namespace ConsoleApp2
{
    public class Device
    {
        protected string Name;
        protected string Description;
        protected string SoundText;

        public Device(string name, string description, string sound)
        {
            Name = name;
            Description = description;
            SoundText = sound;
        }

        public void Sound()
        {
            Console.WriteLine($"{Name} sounds like: {SoundText}");
        }


        public void Show()
        {
            Console.WriteLine($"Device: {Name}");
        }

        public void Desc()
        {
            Console.WriteLine($"Description: {Description}");
        }
    }

    public class Teapot : Device
    {
        public Teapot(string name, string description) : base(name, description, "Sssshhh!") { }
    }

    public class Microwave : Device
    {
        public Microwave(string name, string description) : base(name, description, "Bzzz-vroom!") { }
    }

    public class Car : Device
    {
        public Car(string name, string description) : base(name, description, "Vroom-vroom!") { }
    }
    public class Steamship : Device
    {
        public Steamship(string name, string description) : base(name, description, "Tutuuuu!") { }
    }

    class Program
    {
        static void Main()
        {
            Teapot myTeapot = new Teapot("Tefal Imagine", "Electric Teapot");
            Microwave myMicrowave = new Microwave("Samsung Turbo", "Microwave with grill");
            Car myCar = new Car("Porsche 911", "Premium sportcar");
            Steamship myShip = new Steamship("Titanic II", "Ocean liner");

            Device[] devices = { myTeapot, myMicrowave, myCar, myShip };

            foreach (var device in devices)
            {
                device.Show();
                device.Desc();
                device.Sound();
                Console.WriteLine();
            }
        }
    }
}