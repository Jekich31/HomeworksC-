using System;
namespace ConsoleApp6
{

        public class MarineCreature
        {
            public string Name { get; set; }
            public int Age { get; set; }
            public string Diet { get; set; }

            public MarineCreature(string name, int age, string diet)
            {
                Name = name;
                Age = age;
                Diet = diet;
            }
            public virtual string GetInfo()
            {
                return $"Name: {Name}, Age: {Age} years, Diet: {Diet}";
            }
        }
        public class Shark : MarineCreature
        {
            public string Species { get; set; }
            public double SwimSpeed { get; set; }

            public Shark(string name, int age, string species, double swimSpeed)
                : base(name, age, "Carnivore (fish, squid)")
            {
                Species = species;
                SwimSpeed = swimSpeed;
            }

            public override string GetInfo()
            {
                return $"Shark {base.GetInfo()}, Species: {Species}, Speed: {SwimSpeed} km/h";
            }
        }
        public class Dolphin : MarineCreature
        {
            public int TricksCount { get; set; }

            public Dolphin(string name, int age, int tricksCount)
                : base(name, age, "Carnivore (small fish)")
            {
                TricksCount = tricksCount;
            }

            public override string GetInfo()
            {
                return $"Dolphin {base.GetInfo()}, Knows tricks: {TricksCount}";
            }
        }
        public class Octopus : MarineCreature
        {
            public int TentaclesCount { get; set; }

            public Octopus(string name, int age, int tentaclesCount = 8)
                : base(name, age, "Carnivore (crabs, mollusks)")
            {
                TentaclesCount = tentaclesCount;
            }

            public override string GetInfo()
            {
                return $"Octopus {base.GetInfo()}, Tentacles count: {TentaclesCount}";
            }
        }
    }
