using System;

namespace ConsoleApp6
{
    public class Oceanarium
    {
        public string Title { get; set; }
        public string Location { get; set; }
        private List<MarineCreature> _residents;

        public Oceanarium(string title, string location)
        {
            Title = title;
            Location = location;
            _residents = new List<MarineCreature>();
        }
        public void AddResident(MarineCreature creature)
        {
            _residents.Add(creature);
            Console.WriteLine($"{creature.Name} successfully added to the oceanarium.");
        }
        public void RemoveResident(string name)
        {
            MarineCreature toRemove = _residents.Find(r => r.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

            if (toRemove != null)
            {
                _residents.Remove(toRemove);
                Console.WriteLine($"{name} moved to another oceanarium.");
            }
            else
            {
                Console.WriteLine($"Resident with the name {name} not found.");
            }
        }
        public void ShowAllResidents()
        {
            Console.WriteLine($"\nResidents of the oceanarium '{Title}' ({Location})\n");
            if (_residents.Count == 0)
            {
                Console.WriteLine("There are no residents currently.");
                return;
            }

            int index = 1;
            foreach (var creature in _residents)
            {
                Console.WriteLine($"{index}. {creature.GetInfo()}");
                index++;
            }
        }
    }
}
