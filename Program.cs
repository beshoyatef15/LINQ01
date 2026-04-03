using System;
using System.Collections.Generic;
using System.Linq;

class Program
{
    static void Main()
    {
      

        var ProductList = new List<Product>
        {
            new Product { ProductName="Chai", Category="Beverages", UnitPrice=18, UnitsInStock=39 },
            new Product { ProductName="Chang", Category="Beverages", UnitPrice=19, UnitsInStock=17 },
            new Product { ProductName="Aniseed Syrup", Category="Condiments", UnitPrice=10, UnitsInStock=13 },
            new Product { ProductName="Chef Anton's Cajun Seasoning", Category="Condiments", UnitPrice=22, UnitsInStock=0 },
            new Product { ProductName="Ikura", Category="Seafood", UnitPrice=31, UnitsInStock=20 },
            new Product { ProductName="Konbu", Category="Seafood", UnitPrice=6, UnitsInStock=0 },
            new Product { ProductName="Tofu", Category="Produce", UnitPrice=23, UnitsInStock=35 }
        };

        //////////////////////////////////////////////////////////////
        // 1
        //////////////////////////////////////////////////////////////

        var seafood = ProductList
            .Where(p => p.Category == "Seafood");

        foreach (var p in seafood)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

        //////////////////////////////////////////////////////////////
        // 2
        //////////////////////////////////////////////////////////////

        var names = ProductList
            .Select(p => p.ProductName);

        foreach (var n in names)
            Console.WriteLine(n);

        //////////////////////////////////////////////////////////////
        // 3
        //////////////////////////////////////////////////////////////

        var sortedPrice = ProductList
            .OrderBy(p => p.UnitPrice);

        foreach (var p in sortedPrice)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

        //////////////////////////////////////////////////////////////
        // 4
        //////////////////////////////////////////////////////////////

        var between = ProductList
            .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

        foreach (var p in between)
            Console.WriteLine($"{p.ProductName} - {p.UnitPrice}");

        //////////////////////////////////////////////////////////////
        // 5
        //////////////////////////////////////////////////////////////

        var condimentsStock = ProductList
            .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

        foreach (var p in condimentsStock)
            Console.WriteLine(p.ProductName);

        //////////////////////////////////////////////////////////////
        // 6
        //////////////////////////////////////////////////////////////

        var anon = ProductList
            .Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

        foreach (var item in anon)
            Console.WriteLine($"{item.Name} - {item.Price} - {item.StockStatus}");

        //////////////////////////////////////////////////////////////
        // 7
        //////////////////////////////////////////////////////////////

        var indexed = ProductList
            .Select((p, index) => new { index, p.ProductName });

        foreach (var item in indexed)
            Console.WriteLine($"{item.index + 1}. {item.ProductName}");

        //////////////////////////////////////////////////////////////
        // 8
        //////////////////////////////////////////////////////////////

        var multiSort = ProductList
            .OrderBy(p => p.Category)
            .ThenByDescending(p => p.UnitPrice);

        foreach (var p in multiSort)
            Console.WriteLine($"{p.Category} - {p.ProductName} - {p.UnitPrice}");

        //////////////////////////////////////////////////////////////
        // 9
        //////////////////////////////////////////////////////////////

        var beverages = ProductList
            .Where(p => p.Category == "Beverages")
            .OrderByDescending(p => p.UnitsInStock);

        foreach (var p in beverages)
            Console.WriteLine($"{p.ProductName} - {p.UnitsInStock}");

        //////////////////////////////////////////////////////////////
        // 10 
        //////////////////////////////////////////////////////////////

        var orders = new List<Order>
        {
            new Order { CustomerID="A1", OrderDate=new DateTime(1996,5,1) },
            new Order { CustomerID="B2", OrderDate=new DateTime(1998,3,1) },
            new Order { CustomerID="C3", OrderDate=new DateTime(2000,1,1) }
        };

        var query =
            from o in orders
            where o.OrderDate.Year >= 1997
            select new { o.CustomerID, o.OrderDate };

        foreach (var o in query)
            Console.WriteLine($"{o.CustomerID} - {o.OrderDate}");

        //////////////////////////////////////////////////////////////
        // 11
        //////////////////////////////////////////////////////////////

        var pos = ProductList
            .Select((p, i) => $"{i + 1}. {p.ProductName}");

        foreach (var item in pos)
            Console.WriteLine(item);

        //////////////////////////////////////////////////////////////
        // 12
        //////////////////////////////////////////////////////////////

        string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

        var sortedWords = Arr
            .OrderBy(w => w.Length)
            .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

        foreach (var w in sortedWords)
            Console.WriteLine(w);

        //////////////////////////////////////////////////////////////
        // 13
        //////////////////////////////////////////////////////////////

        string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

        var result = digits
            .Where(d => d.Length > 1 && d[1] == 'i')
            .Reverse();

        foreach (var d in result)
            Console.WriteLine(d);
    }
}

//////////////////////////////////////////////////////////////
// Models
//////////////////////////////////////////////////////////////

public class Product
{
    public string ProductName { get; set; }
    public string Category { get; set; }
    public double UnitPrice { get; set; }
    public int UnitsInStock { get; set; }
}

public class Order
{
    public string CustomerID { get; set; }
    public DateTime OrderDate { get; set; }
}