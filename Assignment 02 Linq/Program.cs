using Assignment_02_Linq.Models;
using static Assignment_02_Linq.Data.Source;

namespace Assignment_02_Linq
{
    internal class Program
    {
        static void Main()
        {
            #region Task 1
            //Console.WriteLine("=== Top 3 most expensive products ===");

            //var top3 = ProductList
            //    .OrderByDescending(p => p.UnitPrice)
            //    .Take(3);

            //foreach (var p in top3)
            //{
            //    Console.WriteLine($"Name: {p.ProductName}");
            //    Console.WriteLine($" - UnitPrice: {p.UnitPrice}");
            //}
            #endregion

            #region Task 2
            //Console.WriteLine("=== page 2 of products ===");
            //var page2 = ProductList
            //    .Skip(5)
            //    .Take(5);

            //foreach (var p in page2)
            //{
            //    Console.WriteLine($"Name: {p.ProductName}");
            //}
            #endregion

            #region Task 3
            //Console.WriteLine("=== products with unit price less than 25 ===");

            //var cheap = ProductList
            //    .OrderBy(p => p.UnitPrice)
            //    .TakeWhile(p => p.UnitPrice < 25);

            //foreach (var p in cheap)
            //{
            //    Console.WriteLine($"Name: {p.ProductName}");
            //    Console.WriteLine($" - UnitPrice: {p.UnitPrice}");
            //}
            #endregion

            #region Task 4
            //Console.WriteLine("=== all seafood products in stock? ===");
            //bool allSeafoodInStock = ProductList
            //    .Where(p => p.Category == "Seafood")
            //    .All(p => p.UnitsInStock > 0);

            //Console.WriteLine($"All seafood products in stock: {allSeafoodInStock}");
            #endregion

            #region Task 5
            //Console.WriteLine("=== Does the list contain a product with ID 9? ===");

            //int[] ids = { 3, 9, 13, 18 };

            //bool contains9 = ids.Contains(9);
            //Console.WriteLine($"List contains product with ID 9: {contains9}");
            #endregion

            #region Task 6
            //Console.WriteLine("=== Group products by category ===");

            //var grouped = ProductList
            //     .GroupBy(p => p.Category);

            //foreach (var g in grouped)
            //{
            //    Console.WriteLine($"Category: {g.Key}");
            //    Console.WriteLine($"Count: {g.Count()}");
            //}
            #endregion

            #region Task 7
            //Console.WriteLine("=== Group product names by category ===");

            //var groupedName = ProductList.GroupBy(p => p.Category);

            //foreach (var g in groupedName)
            //{
            //    Console.WriteLine($"Category: {g.Key}");
            //    foreach (var p in g)
            //    {
            //        Console.WriteLine($"  - {p.ProductName}");
            //    }
            //}
            #endregion

            #region Task 8
            //Console.WriteLine("=== Categories with more than 3 products ===");

            //var bigCategories = ProductList
            //    .GroupBy(p => p.Category)
            //    .Where(g => g.Count() > 3)
            //    .Select(g => g.Key);

            //foreach (var category in bigCategories)
            //{
            //    Console.WriteLine($" - {category}");
            //}
            #endregion

            #region Task 9
            //Console.WriteLine("=== Group customers by country with order totals ===");

            //var result =
            //    from c in CustomerList
            //    group c by c.Country into g
            //    select new
            //    {
            //        Country = g.Key,
            //        Count = g.Count(),
            //        TotalOrderValue = g.Sum(o => o.Orders.Sum(or => or.Total))
            //    };

            //foreach (var r in result)
            //{
            //    Console.WriteLine($"Country: {r.Country}");
            //    Console.WriteLine($" - Customers: {r.Count} , Total Order Value: {r.TotalOrderValue}");
            //}
            #endregion

            #region Task 10

            //var totalUnits = ProductList.Sum(p => p.UnitsInStock);
            //Console.WriteLine($"Total units in stock : {totalUnits}");
            #endregion

            #region Task 11

            //var minPrice = ProductList.Min(p => p.UnitPrice);
            //var maxPrice = ProductList.Max(p => p.UnitPrice);

            //Console.WriteLine($"Min Price : {minPrice} ");
            //Console.WriteLine($"Max Price : {maxPrice}");

            #endregion

            #region Task 12
            //Console.WriteLine("=== Distinct categories ===");
            //var categories = ProductList
            //    .Select(p => p.Category)
            //    .Distinct();
            //foreach (var c in categories)
            //{
            //    Console.WriteLine($" - {c}");
            //}
            #endregion

            #region Task 13

            //int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            //int[] setB = { 3, 6, 9, 12, 15, 13 };

            ////var diff = setA.Except(setB);

            //Console.WriteLine($"Set A except Set B: {string.Join(", ", setA.Except(setB))}");
            #endregion

            #region Task 14
            //string[] list1 = { "Germany", "France", "UK", "Spain" };
            //string[] list2 = { "france", "SPAIN", "Italy" };

            //var resultCountries = string.Join(", ", list1
            //    .Except(list2, StringComparer.OrdinalIgnoreCase));

            //Console.WriteLine($"Countries in list1 but not in list2: {resultCountries}");

            #endregion

            #region Task 15
            //var dict = ProductList.ToDictionary(p => p.ProductID);

            //if (dict.TryGetValue(18, out var product))
            //{
            //    Console.WriteLine($"ID:{product.ProductID} ,Name: {product.ProductName}");
            //}
            #endregion

            #region Task 16
            //var product50 = ProductList
            //    .First(p => p.UnitPrice > 50);

            //Console.WriteLine($"First product with price > 50: {product50.ProductName} - {product50.UnitPrice}");

            #endregion

            #region Task 17
            //var product500 = ProductList
            //    .FirstOrDefault(p => p.UnitPrice > 500);

            //if (product500 == null)
            //{
            //    Console.WriteLine("not found");
            //}
            //else
            //{
            //    Console.WriteLine($"First product with price > 500: {product500.ProductName} - {product500.UnitPrice}");
            //}


            #endregion

            #region Task 18
            //Console.WriteLine("=== Multiplication table for 7 ===");
            //var table7 = Enumerable.Range(1, 10)
            //    .Select(i => $"7 x {i} = {7 * i}");

            //foreach (var row in table7)
            //{
            //    Console.WriteLine(row);
            //}
            #endregion

            #region Task 19
            //Console.WriteLine("=== Even numbers from 1 to 30 ===");
            //var evens = Enumerable.Range(1, 30)
            //    .Where(n => n % 2 == 0);
            //foreach (var n in evens)
            //{
            //    Console.WriteLine(n);
            //}
            #endregion

            #region Task 20
            //var combined = ProductList.Take(3).Select(p => p.ProductName)
            //         .Concat(CustomerList.Take(3).Select(c => c.CompanyName));
            //foreach (var item in combined)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region Task 21
            //Console.WriteLine("=== Product-Customer pairs ===");
            //var pairs = ProductList.Zip(CustomerList,
            //     (p, c) => $"{p.ProductName} sold to {c.CompanyName}");

            //foreach (var pair in pairs) 
            //{ 
            //    Console.WriteLine($" - { pair}");
            //}
            #endregion
        }
    }
}
