using System;

namespace Project09._05
{

    class Product
    {
        private string _name;
        private int _price;
        private int _quantity;
        public string Name
        {
            get => _name;
            set => _name = value;
        }
        public int Price
        {
            get => _price;
            set => _price = value < 0 ? 0 : value;
        }
        public int Quantity
        {
            get => _quantity;
            set => _quantity = value < 0 ? 0 : value;
        }
        public static Product operator +(Product p, int amount)
        {
            p.Quantity += amount;
            return p;
        }
        public static Product operator -(Product p, int amount)
        {
            p.Quantity -= amount;
            return p;
        }
        public static bool operator ==(Product p1, Product p2)
        {
            if (ReferenceEquals(p1, p2)) return true;
            if (p1 is null || p2 is null) return false;
            return p1.Price == p2.Price;
        }
        public static bool operator !=(Product p1, Product p2)
        {
            return !(p1 == p2);
        }
        public static bool operator >(Product p1, Product p2)
        {
            return p1.Quantity > p2.Quantity;
        }
        public static bool operator <(Product p1, Product p2)
        {
            return p1.Quantity < p2.Quantity;
        }
    }



}
