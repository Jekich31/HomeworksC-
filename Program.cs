using System;
using System.Collections.Generic;
using System.Linq;

namespace BackpackApp
{
    public class Item
    {
        public string Name { get; set; }
        public double Volume { get; set; }

        public Item(string name, double volume)
        {
            Name = name;
            Volume = volume;
        }
    }
    public class BackpackEventArgs : EventArgs
    {
        public string Message { get; }
        public BackpackEventArgs(string message) => Message = message;
    }
    public class Backpack
    {
        public string Color { get; set; }
        public string Brand { get; set; }
        public string Fabric { get; set; }
        public double Weight { get; set; }
        public double MaxVolume { get; set; }
        public List<Item> Contents { get; set; } = new List<Item>();
        public event EventHandler<BackpackEventArgs> ItemAdded;
        public event EventHandler<BackpackEventArgs> ItemRemoved;
        public event EventHandler<BackpackEventArgs> ItemChanged;
        public void SetCharacteristics(string color, string brand, string fabric, double weight, double maxVolume)
        {
            Color = color;
            Brand = brand;
            Fabric = fabric;
            Weight = weight;
            MaxVolume = maxVolume;
        }
        public double CurrentVolume => Contents.Sum(item => item.Volume);
        public void AddItem(Item item)
        {
            if (CurrentVolume + item.Volume > MaxVolume)
            {
                throw new InvalidOperationException($"It's impossible to add '{item.Name}'. Exceeded backpack volume limit ({MaxVolume} L)!");
            }

            Contents.Add(item);
            ItemAdded?.Invoke(this, new BackpackEventArgs($"Item '{item.Name}' ({item.Volume} L) added to the backpack."));
        }
        public void RemoveItem(Item item)
        {
            if (Contents.Remove(item))
            {
                ItemRemoved?.Invoke(this, new BackpackEventArgs($"Item '{item.Name}' removed from the backpack."));
            }
            else
            {
                Console.WriteLine($"Item '{item.Name}' not found in the backpack.");
            }
        }
        public void ChangeItemProperties(Item item, string newName, double newVolume)
        {
            if (!Contents.Contains(item))
            {
                Console.WriteLine("This item is not in the backpack!");
                return;
            }
            double volumeWithoutCurrentItem = CurrentVolume - item.Volume;
            if (volumeWithoutCurrentItem + newVolume > MaxVolume)
            {
                throw new InvalidOperationException($"It's impossible to change properties '{item.Name}'. New volume ({newVolume} L) exceeds the backpack limit!");
            }

            string oldName = item.Name;
            double oldVolume = item.Volume;
            item.Name = newName;
            item.Volume = newVolume;
            ItemChanged?.Invoke(this, new BackpackEventArgs($"Item properties changed: from '{oldName}' ({oldVolume} L) to '{newName}' ({newVolume} L)."));
        }
    }

    class Program
    {
        static void Main()
        {
            Backpack myBackpack = new Backpack();
            myBackpack.SetCharacteristics("Black", "Deuter", "Cordura", 1.4, 30.0);

            Console.WriteLine("Backpack Created");
            Console.WriteLine($"Brand: {myBackpack.Brand}, Color: {myBackpack.Color}, Fabric: {myBackpack.Fabric}, Max Volume: {myBackpack.MaxVolume} L\n");

            myBackpack.ItemAdded += (sender, e) => Console.WriteLine($"Add -> {e.Message}");
            myBackpack.ItemRemoved += (sender, e) => Console.WriteLine($"Remove -> {e.Message}");
            myBackpack.ItemChanged += (sender, e) => Console.WriteLine($"Change -> {e.Message}");

            Item laptop = new Item("Laptop", 12.0);
            Item books = new Item("Books", 10.0);
            Item water = new Item("Water Bottle", 2.0);
            Item sleepingBag = new Item("Sleeping Bag", 15.0);

            Console.WriteLine("Demonstration");
            try
            {
                myBackpack.AddItem(laptop);
                myBackpack.AddItem(books);
                myBackpack.AddItem(water);

                Console.WriteLine($"\nCurrent backpack volume: {myBackpack.CurrentVolume} L out of {myBackpack.MaxVolume} L\n");

                myBackpack.ChangeItemProperties(water, "Tea Thermos", 2.5);

                Console.WriteLine($"\nCurrent backpack volume: {myBackpack.CurrentVolume} L\n");
                myBackpack.ChangeItemProperties(books, "Encyclopedias", 20.0);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"\nException: {ex.Message}\n");
            }

            try
            {
                Console.WriteLine("Attempting to add a large sleeping bag...");
                myBackpack.AddItem(sleepingBag);
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"\nException: {ex.Message}\n");
            }
            myBackpack.RemoveItem(laptop);
            Console.WriteLine($"Current volume after removal: {myBackpack.CurrentVolume} L");

            Console.ReadLine();
        }
    }
}