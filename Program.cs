using ConsoleApp6;
using System;

namespace OceanariumApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            Oceanarium myOceanarium = new Oceanarium("Depths of Sinyava", "Kyiv");
            Shark bruce = new Shark("Bruce", 7, "Great White Shark", 42.5);
            Dolphin flipper = new Dolphin("Flipper", 5, 12);
            Octopus oskar = new Octopus("Oscar", 2);
            myOceanarium.AddResident(bruce);

            myOceanarium.AddResident(flipper);

            myOceanarium.AddResident(oskar);
            myOceanarium.ShowAllResidents();

            myOceanarium.RemoveResident("Bruce");
            myOceanarium.ShowAllResidents();

            Console.ReadLine();
        }
    }
}