using System;
using System.Collections.Generic;
using System.Text;

namespace Project02._05
{
    public class Website
    {
        private string name;
        private string path;
        private string description;
        private string ipAddress;

        public Website()
        {
            name = "";
            path = "";
            description = "";
            ipAddress = "";
        }
        public Website(string name, string path, string description, string ipAddress)
        {
            this.name = name;
            this.path = path;
            this.description = description;
            this.ipAddress = ipAddress;
        }
        public void InputData()
        {
            Console.Write("Enter the name: ");
            name = Console.ReadLine();

            Console.Write("Enter the way: ");
            path = Console.ReadLine();

            Console.Write("Enter the description: ");
            description = Console.ReadLine();

            Console.Write("Enter the IP address: ");
            ipAddress = Console.ReadLine();
        }
        public void OutputData()
        {
            Console.WriteLine("\nWebsite information:");
            Console.WriteLine($"Name: {name}");
            Console.WriteLine($"Path: {path}");
            Console.WriteLine($"Description: {description}");
            Console.WriteLine($"IP Address: {ipAddress}");
        }
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public string Path
        {
            get { return path; }
            set { path = value; }
        }

        public string Description
        {
            get { return description; }
            set { description = value; }
        }

        public string IpAddress
        {
            get { return ipAddress; }
            set { ipAddress = value; }
        }
    }

}

