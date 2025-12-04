using System;
using System.Collections.Generic;
using System.Linq;

using static Deligate;

class Program
{
    static void Main(string[] args)
    {
        // ------------------ PART 1 ------------------
        Console.WriteLine("=== PART 1 ===");

        Rectangle r1 = new Rectangle
        {
            Length = 10,
            Breadth = 5
        };

        Console.WriteLine($"\nLength Value: {r1.Length}");
        Console.WriteLine($"Breadth Value: {r1.Breadth}");
        Console.WriteLine($"Computed Area: {r1.Area()}");
        Console.WriteLine($"Computed Perimeter: {r1.Perimeter()}");



        // ------------------ PART 2 ------------------
        Console.WriteLine("\n\n=== PART 2 ===");

        Calculate addOp = (x, y) => x + y;
        Calculate minusOp = (x, y) => x - y;

        Console.WriteLine($"\nAdd Result: {addOp(5, 6)}");
        Console.WriteLine($"Subtract Result: {minusOp(9, 6)}");

        DiscountStrategy festDisc = p => p * 0.80;
        DiscountStrategy seasonDisc = p => p * 0.90;
        DiscountStrategy zeroDisc = p => p;

        Console.WriteLine($"\nFestival Discount (20%) on 1500 → {festDisc(1500)}");
        Console.WriteLine($"Seasonal Discount (10%) on 1500 → {seasonDisc(1500)}");
        Console.WriteLine($"No Discount on 1500 → {zeroDisc(1500)}");

        Console.WriteLine("\nExecuting Final Price Calculations ...");

        double baseAmount = 2500;
        Console.WriteLine($"\nInitial Amount = {baseAmount}");
        Console.WriteLine($"Festival Price: {ComputePrice(baseAmount, festDisc)}");
        Console.WriteLine($"Season Price: {ComputePrice(baseAmount, seasonDisc)}");
        Console.WriteLine($"No Discount Price: {ComputePrice(baseAmount, zeroDisc)}");

        double thirtyPercent = ComputePrice(baseAmount, p => p * 0.70);
        Console.WriteLine($"Price After 30% Off: {thirtyPercent}");



        // ------------------ PART 3 ------------------
        Console.WriteLine("\n\n=== PART 3 ===");

        int[] nums = { 4, 7, 12, 15, 20, 3, 8 };

        Console.WriteLine("Even Values:");
        FilterNumbers(nums, n => n % 2 == 0);

        Console.WriteLine("\nValues Greater Than 10:");
        FilterNumbers(nums, n => n > 10);



        // ------------------ PART 4 ------------------
        Console.WriteLine("\n\n=== PART 4 ===");

        List<int> listOfNums = new List<int> { 1, 2, 3, 4, 5 };

        var squareList = listOfNums.Select(val => val * val);

        Console.WriteLine("Squares:");
        foreach (var sq in squareList)
            Console.WriteLine(sq);

        BookStore bs = new BookStore();
        bs.ShowPremiumBooks();

        ScholarStudent ss = new ScholarStudent();
        ss.ShowSortedStudents();



        // ------------------ PART 5 ------------------
        Console.WriteLine("\n\n=== PART 5 ===");

        List<CashierSales> staffSales = new List<CashierSales>
        {
            new CashierSales { Name = "Ram", Sales = 1500 },
            new CashierSales { Name = "Sita", Sales = 2100 },
            new CashierSales { Name = "Hari", Sales = 1800 },
            new CashierSales { Name = "Gita", Sales = 2500 }
        };

        Console.WriteLine("\n** Aggregation Results **");
        Console.WriteLine($"Count: {staffSales.Count}");
        Console.WriteLine($"Total Sales: {staffSales.Sum(s => s.Sales)}");
        Console.WriteLine($"Max Sale: {staffSales.Max(s => s.Sales)}");
        Console.WriteLine($"Min Sale: {staffSales.Min(s => s.Sales)}");
        Console.WriteLine($"Average: {staffSales.Average(s => s.Sales):0.00}");

        List<Applicant> applicants = new List<Applicant>
        {
            new Applicant { Name = "Anil", Age = 17 },
            new Applicant { Name = "Bina", Age = 19 },
            new Applicant { Name = "Chitra", Age = 15 },
            new Applicant { Name = "Deepak", Age = 20 }
        };

        Console.WriteLine("\n** Quantifier **");
        Console.WriteLine($"Anyone below 18? → {applicants.Any(a => a.Age < 18)}");
        Console.WriteLine($"Everyone above 16? → {applicants.All(a => a.Age > 16)}");

        List<Music> tracks = new List<Music>
        {
            new Music { Title = "Song1", DurationSec = 200 },
            new Music { Title = "Song2", DurationSec = 300 },
            new Music { Title = "Song3", DurationSec = 450 },
            new Music { Title = "Song4", DurationSec = 650 },
            new Music { Title = "Song5", DurationSec = 800 }
        };

        Console.WriteLine("\n** Element Operators **");
        Console.WriteLine($"First Track: {tracks.First().Title}");
        Console.WriteLine($"Last Track: {tracks.Last().Title}");
        Console.WriteLine($"1st > 4 min: {tracks.First(t => t.DurationSec > 240).Title}");
        var above10Min = tracks.FirstOrDefault(t => t.DurationSec > 600);
        Console.WriteLine($"1st > 10 min: {(above10Min != null ? above10Min.Title : "None")}");



        // ------------------ PART 6 ------------------
        Console.WriteLine("\n\n=== PART 6 ===");

        List<TourBooking> tourData = new List<TourBooking>
        {
            new TourBooking { CustomerName = "Ramesh", Destination = "Paris", Price = 15000, DurationInDays = 5, IsInternational = true },
            new TourBooking { CustomerName = "Sita", Destination = "Pokhara", Price = 8000, DurationInDays = 3, IsInternational = false },
            new TourBooking { CustomerName = "Hari", Destination = "Dubai", Price = 12000, DurationInDays = 6, IsInternational = true },
            new TourBooking { CustomerName = "Gita", Destination = "Chitwan", Price = 5000, DurationInDays = 2, IsInternational = false },
            new TourBooking { CustomerName = "Biren", Destination = "Thailand", Price = 11000, DurationInDays = 4, IsInternational = true }
        };

        var priceyTours = tourData.Where(t => t.Price > 10000);

        Console.WriteLine("Tours costing above 10,000:");
        foreach (var t in priceyTours)
            Console.WriteLine($"{t.CustomerName} → {t.Destination} | Rs.{t.Price} | {t.DurationInDays} days | Intl: {t.IsInternational}");

        var longTrips = tourData.Where(t => t.DurationInDays > 4);

        Console.WriteLine("\nTours longer than 4 days:");
        foreach (var t in longTrips)
            Console.WriteLine($"{t.CustomerName} → {t.Destination} | Rs.{t.Price} | {t.DurationInDays} days | Intl: {t.IsInternational}");

        var mixFiltered = tourData.Where(t => t.Price > 10000 || t.DurationInDays > 4);

        var finalData = mixFiltered
            .Select(t => new
            {
                t.CustomerName,
                t.Destination,
                Category = t.IsInternational ? "International" : "Domestic",
                t.Price,
                t.DurationInDays
            })
            .OrderBy(x => x.Category)
            .ThenBy(x => x.Price);

        Console.WriteLine("\nFiltered + Sorted List:");
        foreach (var row in finalData)
            Console.WriteLine($"Name: {row.CustomerName} | Place: {row.Destination} | {row.Category} | Rs.{row.Price} | {row.DurationInDays} days");
    }

    public static double ComputePrice(double price, DiscountStrategy disc) => disc(price);

    static void FilterNumbers(int[] nums, Func<int, bool> rule)
    {
        foreach (var n in nums)
            if (rule(n)) Console.WriteLine(n);
    }
}
