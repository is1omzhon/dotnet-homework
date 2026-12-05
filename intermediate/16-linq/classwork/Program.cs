using System.Security.Cryptography.X509Certificates;
using classwork.Data;

Console.WriteLine("TASK 1");
Console.WriteLine("");

var priceProduct = Data.Products
    .Where(p => p.Price > 1_000_000);

foreach (var product in priceProduct)
{
    Console.WriteLine($"Id: {product.Id}, Name: {product.Name}, Price: {product.Price}, Category: {product.Category}, Brand: {product.Brand}, Stock: {product.Stock}, Rating: {product.Rating}, IsActive: {product.IsActive}");
}

Console.WriteLine("-----------------------");
Console.WriteLine("TASK 2");

var isActiveProduct = Data.Products
    .Where(p => p.IsActive);

foreach (var product in isActiveProduct)
{
    Console.WriteLine($"Name: {product.Name},  Price {product.Price}");
}


Console.WriteLine("-----------------------");
Console.WriteLine("TASK 3");

var categoryProduct = Data.Products
    .Where(p => p.Category == "Texnika");

foreach (var product in categoryProduct)
{
    Console.WriteLine($"Name: {product.Name}");
}


Console.WriteLine("-----------------------");
Console.WriteLine("TASK 4");

var brandProduct = Data.Products
    .Where(p => p.Brand == "Samsung");

if (brandProduct.Any())
{
    foreach (var product in brandProduct)
    {
        Console.WriteLine($"Name: {product.Name}, Price: {product.Price}");
    }
}
else
{
    Console.WriteLine("Samsung brendidagi mahsulotlar mavjud emas!");
}


Console.WriteLine("-----------------------");
Console.WriteLine("TASK 5");
var firstFiveProducts = Data.Products
    .OrderBy(p => p.Price)
    .Take(5);

foreach (var product in firstFiveProducts)
{
    Console.WriteLine($"Name: {product.Name}, Price: {product.Price}");
}

Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 6");

var lastTenProducts = Data.Products
    .OrderByDescending(p => p.Price)
    .Take(10);

foreach (var product in lastTenProducts)
{
    Console.WriteLine($"Name: {product.Name}, Price: {product.Price}");
}


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 7");

var averagRating = Data.Products
    .Where(p => p.Rating >= 4.5);

foreach (var product in averagRating)
{
    Console.WriteLine($"Name: {product.Name}, Rating: {product.Rating}");
}

Console.WriteLine("TASK 7.1");
var averageRatingOrder = Data.Products
    .Where(p => p.Rating >= 4.5)
    .OrderByDescending(p => p.Rating);

foreach (var product in averageRatingOrder)
{
    Console.WriteLine($"Name: {product.Name}, Rating: {product.Rating}");
}

Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 8");

var stockProduct = Data.Products
    .Where(p => p.Stock == 0);

foreach (var product in stockProduct)
{
    Console.WriteLine($"Name: {product.Name}, Stock: {product.Stock}");
}
Console.WriteLine($"Count:  {stockProduct.Count()}");


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 9");

var uniqProducts = Data.Products
    .Select(p => p.Category)
    .Distinct();

foreach (var category in uniqProducts)
{
    Console.WriteLine($"Category: {category}");
}


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 10");

var grByCategory = Data.Products
    .GroupBy(p => p.Category);

foreach (var group in grByCategory)
{
    Console.WriteLine($"Category: {group.Key}, Count: {group.Count()}");
}


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 11");

var grAverage = Data.Products
    .GroupBy(p => p.Category)
    .Select(g => new
    {
        Category = g.Key,
        AveragePrice = g.Average(p => p.Price)
    })
    .ToList();

foreach (var group in grAverage)
{
    Console.WriteLine($"Category: {group.Category}, Average: {group.AveragePrice}");
}


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 12");

var idToDictin = Data.Products
    .ToDictionary(p => p.Id, p => p.Name);

if (idToDictin.ContainsKey(25))
    Console.WriteLine($"Id: 25, Name: {idToDictin[25]}");
else
    Console.WriteLine("Id=25 topilmadi");

Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 13");

var sumPriceStock = Data.Products
    .Sum(p => p.Price * p.Stock);

Console.WriteLine($"Sum: {sumPriceStock}");


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 14");

var grByBrend = Data.Products
    .GroupBy(p => p.Brand)
    .Select(g => new
    {
        Brand = g.Key,
        Count = g.Count()
    })
    .OrderByDescending(x => x.Count)
    .Take(3).ToList();

foreach (var item in grByBrend)
{
    Console.WriteLine($"Name: {item.Brand}, Count: {item.Count}");
}

Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 15");

var complexQuery = Data.Products
    .Where(p => p.IsActive
             && p.Price >= 200_000
             && p.Price <= 5_000_000
             && p.Stock > 0)
    .OrderBy(p => p.Category)
    .ThenByDescending(p => p.Price)
    .Select(p => new
    {
        p.Name,
        p.Category,
        p.Price
    })
    .ToList();

foreach (var item in complexQuery)
{
    Console.WriteLine($"Name: {item.Name}, Category: {item.Category}, Price: {item.Price}");
}