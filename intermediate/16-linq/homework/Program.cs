
Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 1");

var findByStock = Data.Products 
    .Where (p => p.IsActive
            && p.Stock <= 5 
            && p.Stock > 0)
    .OrderBy(p => p.Stock)
    .Select (p => new 
    {
        p.Name,
        p.Stock,
        p.Rating
    })
    .ToList();

foreach( var item in findByStock)
{
    Console.WriteLine($"Name: {item.Name}, Stock: {item.Stock}, Rating: {item.Rating}");
}


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 2");

var findProductByCategory = Data.Products 
    .Where(p => p.IsActive == true
            && (p.Category == "Telefonlar" || p.Category == "Texnika")
            && (p.Brand == "Samsung" || p.Brand == "Sony"))
    .OrderByDescending(p => p.Price)
    .Select ( p => new
    {
        p.Name,
        p.Brand,
        p.Price
    })
    .ToList();

foreach(var item in findProductByCategory)
{
    Console.WriteLine($"Name: {item.Name}, Brand: {item.Brand}, Price: {item.Price}");
}


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 3");

var categoryProduct = Data.Products
    .GroupBy(p => p.Category)
    .OrderBy(p => p.Key)
    .SelectMany(p => p
        .OrderByDescending(p => p.Price)
        .Take(2)
        .Select(p => new
        {
            p.Name,
            p.Category,
            p.Price
        }))
    .ToList();
    
 foreach (var item in categoryProduct)
{
    Console.WriteLine($"Name: {item.Name}, Category: {item.Category}, Price: {item.Price}");
}


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 4");

var groupByBrandName = Data.Products 
    .GroupBy(p => p.Brand)
    .Select (g => new
    {
        Brand = g.Key,
        ProductCount = g.Count(),
        AvarageRating = g.Average(p => p.Rating),
        MaxRating = g.Max(p => p.Rating) 
    })
    .Where(x => x.AvarageRating >= 4.5)
    .OrderByDescending(x => x.AvarageRating)
    .ToList();

foreach (var item in groupByBrandName)
{
    Console.WriteLine($"Brand: {item.Brand}, Count: {item.ProductCount}, AvgRating: {item.AvarageRating}, Max Rating: {item.MaxRating}");
}
    

Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 5");

var brandStockValue = Data.Products
    .GroupBy(p => p.Brand)
    .Select(g => new
    {
        Brand = g.Key,
        TotalStock = g.Sum(p => p.Stock * p.Price),
        ProductCount = g.Count()
    })
    .Where(x => x.TotalStock > 1_000_000)
    .OrderByDescending(x => x.TotalStock)
    .ToList();

foreach (var item in brandStockValue)
{
    Console.WriteLine($"Brand: {item.Brand}, Total Stock Value: {item.TotalStock}, Product Count: {item.ProductCount}");
}


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 6");

int pageNumber = 2;
int pageSize = 10;

var result = Data.Products
    .OrderBy(p => p.Brand)
    .ThenBy(p => p.Name)
    .Skip((pageNumber - 1) * pageSize)
    .Take(pageSize)
    .Select(p => new { p.Brand, p.Name })
    .ToList();

foreach (var item in result)
{
    Console.WriteLine($"Brand: {item.Brand}, Name: {item.Name}");
}


Console.WriteLine("\n-----------------------");
Console.WriteLine("TASK 7");

var investmentScores = Data.Products
    .Where(p => p.IsActive)                    
    .Select(p => new                          
    {
        p.Name,
        p.Category,
        InvestmentScore = p.Price * p.Stock * (decimal)p.Rating
    })
    .Where(x => x.InvestmentScore >= 1_000_000) 
    .OrderByDescending(x => x.InvestmentScore)  
    .Take(10)                                   
    .ToList();

foreach (var item in investmentScores)
{
    Console.WriteLine($"Name: {item.Name}, Category: {item.Category}, InvestmentScore: {item.InvestmentScore}");
}