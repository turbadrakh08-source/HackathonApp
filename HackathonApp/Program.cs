using HackathonData.Data;
using HackathonData.Services;
using HackathonData.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
namespace HackathonApp

{
    internal class Program
    {
        public static void SeedSampleData()
        {
            using var db = new AppDataContext();

            if (db.HackathonResults.Any())
            {
                Console.WriteLine("Sample data already present, skipping seeding.");
                return;
            }

            HackathonResults[] projects = new[]
            {
                new HackathonResults
                {
                    ID = int.MaxValue,
                    TeamName = "ByteForge",
                    ProjectName = "CareLink",
                    Category = "HealthTech",
                    EventDate = new DateTime(2023, 11, 18),
                    Score = 92.5m,
                    Members = 5,
                    Captain = "Anna Kovacs"
                },
            };
            db.AddRange(projects);
            db.SaveChanges();
            Console.WriteLine("Sample data inserted.");

        }
        static async Task Main(string[] args)
        {
            ////createDB
            //string dbPath = Path.Combine(AppContext.BaseDirectory, "GichiivePISDACHIN.db");
            //Console.WriteLine($"DB path: {dbPath}");

            using var db = new AppDataContext();
            bool created = db.Database.EnsureCreated();
            Console.WriteLine(created ? "Database created with tables" : "Database already exists");


            db.Database.Migrate(); // this will create the tables if missing
            Console.WriteLine("Database migrated successfully.");
            SeedSampleData();

            bool hasTable = db.Database.ExecuteSqlRaw(
            "SELECT name FROM sqlite_master WHERE type='table' AND name='HackathonResults';"
        ) > 0;

            Console.WriteLine(hasTable
                ? "Table HackathonResults exists!"
                : "Table HackathonResults does NOT exist.");

            var importer = new ImportService(db);
            importer.DataImported += OnDataImported;
            List<object>? lastQueryResults = null; // store results for JSON export

            while (true)
            {
                Console.WriteLine("\n===== HACKATHON MENU =====");
                Console.WriteLine("1) Import XML to DB");
                Console.WriteLine("2) Run Simple LINQ queries");
                Console.WriteLine("3) Run Medium LINQ queries");
                Console.WriteLine("4) Run Complex LINQ queries");
                Console.WriteLine("5) Export last results to JSON");
                Console.WriteLine("0) Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine() ?? "";

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter XML file path: ");
                        string path = Console.ReadLine()!;
                        await importer.ImportFromXmlAsync(path);
                        break;

                    case "2":
                        lastQueryResults = RunSimpleQueries(db);
                        break;

                    case "3":
                        lastQueryResults = RunMediumQueries(db);
                        break;

                    case "4":
                        lastQueryResults = RunComplexQueries(db);
                        break;

                    case "5":
                        if (lastQueryResults == null)
                            Console.WriteLine("No query results to export!");
                        else
                            ExportToJson(lastQueryResults);
                        break;

                    case "0":
                        return;

                    default:
                        Console.WriteLine("Invalid choice.");
                        break;
                }

            }
        }
                private static void OnDataImported(int inserted, int updated, int skipped, TimeSpan duration)
        {
            Console.WriteLine($"\nIMPORT SUCCESS!");
            Console.WriteLine($"Inserted: {inserted}");
            Console.WriteLine($"Updated:  {updated}");
            Console.WriteLine($"Skipped:  {skipped}");
            Console.WriteLine($"Time:     {duration.TotalMilliseconds} ms");
        }
        // ========== SIMPLE QUERIES ==========
        private static List<object> RunSimpleQueries(AppDataContext db)
        {
            Console.WriteLine("\nSimple Queries:");

            var result = new List<object>();

            // -------------------------
            // 1. All projects by team “NeuralNova”
            // -------------------------
            var q1 = db.HackathonResults
                .Where(x => x.TeamName == "NeuralNova")
                .Select(x => new { x.TeamName, x.ProjectName, x.Score })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n1. Projects by NeuralNova:");
            q1.ForEach(x => Console.WriteLine(x));
            result.Add(q1);

            // -------------------------
            // 2. All projects on 2025-10-12
            // -------------------------
            var q2 = db.HackathonResults
                .Where(x => x.EventDate == new DateTime(2025, 10, 12))
                .Select(x => new { x.TeamName, x.ProjectName })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n2. Submitted on 2025-10-12:");
            q2.ForEach(x => Console.WriteLine(x));
            result.Add(q2);

            // -------------------------
            // 3. All projects in AI-ML category
            // -------------------------
            var q3 = db.HackathonResults
                .Where(x => x.Category == "AI-ML")
                .Select(x => new { x.TeamName, x.ProjectName })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n3. AI-ML category:");
            q3.ForEach(x => Console.WriteLine(x));
            result.Add(q3);

            // -------------------------
            // 4. Projects with Score > 90
            // -------------------------
            var q4 = db.HackathonResults
                .Where(x => x.Score > 90)
                .Select(x => new { x.TeamName, x.ProjectName, x.Score })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n4. Score > 90:");
            q4.ForEach(x => Console.WriteLine(x));
            result.Add(q4);

            // -------------------------
            // 5. Top 5 highest-scoring projects
            // -------------------------
            var q5 = db.HackathonResults
                .OrderByDescending(x => (double)x.Score)
                .Take(5)
                .Select(x => new { x.TeamName, x.ProjectName, x.Score })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n5. Top 5 highest scoring:");
            q5.ForEach(x => Console.WriteLine(x));
            result.Add(q5);

            // -------------------------
            return result;
        }

        // ========== MEDIUM QUERIES ==========
        private static List<object> RunMediumQueries(AppDataContext db)
        {
            Console.WriteLine("\nMedium Queries:");
            var result = new List<object>();

            // 6. Projects submitted between 2024-01-01 and 2024-12-31
            var q6 = db.HackathonResults
                .Where(x => x.EventDate >= new DateTime(2024, 1, 1)
                         && x.EventDate <= new DateTime(2024, 12, 31))
                .Select(x => new { x.TeamName, x.ProjectName, x.EventDate })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n6. Projects submitted in 2024:");
            q6.ForEach(x => Console.WriteLine(x));
            result.Add(q6);

            // 7. HealthTech projects with Score > 88
            var q7 = db.HackathonResults
                .Where(x => x.Category == "HealthTech" && x.Score > 88)
                .Select(x => new { x.TeamName, x.ProjectName, x.Score })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n7. HealthTech with Score > 88:");
            q7.ForEach(x => Console.WriteLine(x));
            result.Add(q7);

            // 8. Sorted by EventDate ASC, then Score DESC
            var q8 = db.HackathonResults
                .OrderBy(x => x.EventDate)
                .ThenByDescending(x => (double)x.Score)
                .Select(x => new { x.TeamName, x.ProjectName, x.EventDate, x.Score })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n8. Sorted by EventDate then Score:");
            q8.ForEach(x => Console.WriteLine(x));
            result.Add(q8);

            // 9. Count projects per category
            var q9 = db.HackathonResults
                .GroupBy(x => x.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n9. Count per category:");
            q9.ForEach(x => Console.WriteLine(x));
            result.Add(q9);

            // 10. Top 3 projects by ByteForge
            var q10 = db.HackathonResults
                .Where(x => x.TeamName == "ByteForge")
                .OrderByDescending(x => (double)x.Score)
                .Take(3)
                .Select(x => new { x.TeamName, x.ProjectName, x.Score })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n10. Top 3 ByteForge projects:");
            q10.ForEach(x => Console.WriteLine(x));
            result.Add(q10);

            return result;
        }


        // ========== COMPLEX QUERIES ==========
        private static List<object> RunComplexQueries(AppDataContext db)
        {
            Console.WriteLine("\nComplex Queries:");
            var result = new List<object>();

            // 11. Group by category and average score
            var q11 = db.HackathonResults
                .GroupBy(x => x.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    AvgScore = g.Average(x => (double)x.Score)
                })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n11. Average score per category:");
            q11.ForEach(x => Console.WriteLine(x));
            result.Add(q11);

            // 12. SmartCity or Energy projects with score ≥ category average
            var categoryAverages = db.HackathonResults
                .GroupBy(x => x.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    Avg = g.Average(p => (double)p.Score)
                })
                .ToList();

            var q12 = db.HackathonResults
                .Where(x => (x.Category == "SmartCity" || x.Category == "Energy"))
                .AsEnumerable()
                .Where(x => (double)x.Score >= categoryAverages
                    .First(c => c.Category == x.Category).Avg)
                .Select(x => new { x.TeamName, x.ProjectName, x.Category, x.Score })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n12. SmartCity/Energy ≥ category avg:");
            q12.ForEach(x => Console.WriteLine(x));
            result.Add(q12);

            // 13. ProjectName contains “AI” and Score > 92
            var q13 = db.HackathonResults
                .Where(x => x.ProjectName.Contains("AI") && x.Score > 92)
                .Select(x => new { x.TeamName, x.ProjectName, x.Score })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n13. Projects containing 'AI' with Score > 92:");
            q13.ForEach(x => Console.WriteLine(x));
            result.Add(q13);

            // 14. Top 5 by score within each category
            var q14 = db.HackathonResults
                .AsEnumerable()
                .GroupBy(x => x.Category)
                .SelectMany(g => g
                    .OrderByDescending(x => x.Score)
                    .Take(5)
                    .Select(x => new { x.Category, x.TeamName, x.ProjectName, x.Score }))
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n14. Top 5 per category:");
            q14.ForEach(x => Console.WriteLine(x));
            result.Add(q14);

            // 15. Members ≥ 5 AND score > global avg
            double globalAvg = db.HackathonResults.Average(x => (double)x.Score);

            var q15 = db.HackathonResults
                .Where(x => x.Members >= 5 && (double)x.Score > globalAvg)
                .Select(x => new { x.TeamName, x.ProjectName, x.Members, x.Score })
                .Cast<object>()
                .ToList();

            Console.WriteLine("\n15. Members ≥ 5 and Score > global avg:");
            q15.ForEach(x => Console.WriteLine(x));
            result.Add(q15);

            return result;
        }


        // ========== EXPORT JSON ==========
        private static void ExportToJson(List<object> data)
        {
            string fileName = $"export_{DateTime.Now:yyyyMMdd_HHmmss}.json";
            File.WriteAllText(fileName, JsonSerializer.Serialize(data, new JsonSerializerOptions
            {
                WriteIndented = true
            }));

            Console.WriteLine($"Saved to {fileName}");
        }
    }
}

    
    

