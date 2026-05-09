using Project09._05;

{
    Product product1 = new Product { Name = "Laptop", Price = 1000, Quantity = 5 };
    Product product2 = new Product { Name = "Smartphone", Price = 500, Quantity = 10 };
    product1 += 3;
    product2 -= 2;
    Console.WriteLine($"{product1.Name}: {product1.Quantity} pcs., Price: {product1.Price}");
    Console.WriteLine($"{product2.Name}: {product2.Quantity} pcs., Price: {product2.Price}");
    if (product1 > product2)
        Console.WriteLine($"{product1.Name} has more quantity, than {product2.Name}");
    else if (product1 < product2)
        Console.WriteLine($"{product2.Name} has more quantity, than {product1.Name}");
    else
        Console.WriteLine($"{product1.Name} and {product2.Name} have equal quantity");
}