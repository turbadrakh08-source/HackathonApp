using HackathonData.Data;
using HackathonData.Models;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;
using System.Xml.Linq;

namespace HackathonData.Services
{
    public class ImportService
    {
        public delegate void DataImportedHandler(int inserted, int updated, int skipped, TimeSpan duration);
        public event DataImportedHandler? DataImported;

        private readonly AppDataContext _db;

        public ImportService(AppDataContext db)
        {
            _db = db;
        }

        public async Task ImportFromXmlAsync(string fileName)
        {
            var start = DateTime.UtcNow;
            string fullPath = Path.Combine(AppContext.BaseDirectory, fileName);
            XDocument doc = XDocument.Load(fullPath);
            Console.WriteLine(doc);
            var projectsXml = doc.Root.Elements("Project");
            

            foreach(var line in projectsXml)
            {
                Console.WriteLine(line);
            }
            //Console.WriteLine("Root element: " + doc.Root.Name);
            //foreach (var child in doc.Root.Elements())
            //{
            //    Console.WriteLine(child.Name); // prints the names of all children under root
            //}

            int skippedCount = 0;
            int insertedCount = 0;
            int updatedCount = 0;

            foreach (var item in projectsXml)
            {
                try
                {
                    HackathonResults p = new HackathonResults
                    {
                        ID = int.Parse(item.Element("Id")?.Value ?? "0"),
                        TeamName = item.Element("TeamName")?.Value ?? "",
                        ProjectName = item.Element("ProjectName")?.Value ?? "",
                        Category = item.Element("Category")?.Value ?? "",
                        EventDate = DateTime.Parse(item.Element("EventDate")?.Value ?? DateTime.MinValue.ToString()),
                        Score = decimal.Parse(item.Element("Score")?.Value ?? "0"),
                        Members = int.Parse(item.Element("Members")?.Value ?? "0"),
                        Captain = item.Element("Captain")?.Value ?? ""
                        
                    };

                    // Manual validation rules
                    if (p.ID <= 0 ||
                        string.IsNullOrWhiteSpace(p.TeamName) ||
                        string.IsNullOrWhiteSpace(p.ProjectName) ||
                        string.IsNullOrWhiteSpace(p.Category) ||
                        string.IsNullOrWhiteSpace(p.Captain) ||
                        p.Members < 1 || p.Members > 15 ||
                        p.EventDate > DateTime.Now ||
                        p.Score < 0 || p.Score > 100)
                    {
                        skippedCount++;
                        Console.WriteLine($"Skipped invalid project Id={p.ID}");
                        continue;
                    }

                    // UPSERT
                    var existing = await _db.HackathonResults.FirstOrDefaultAsync(x => x.ID == p.ID);
                    Console.WriteLine(existing == null ? "null" : existing.ToString());


                    if (existing == null)
                    {
                        await _db.HackathonResults.AddAsync(p);
                        insertedCount++;
                    }
                    else
                    {
                        existing.TeamName = p.TeamName;
                        existing.ProjectName = p.ProjectName;
                        existing.Category = p.Category;
                        existing.EventDate = p.EventDate;
                        existing.Score = p.Score;
                        existing.Members = p.Members;
                        existing.Captain = p.Captain;

                        updatedCount++;
                    }
                }
                catch
                {
                    skippedCount++;
                    Console.WriteLine("Skipped invalid XML element.");
                }
            }

            await _db.SaveChangesAsync();

            // ✔ Fire event ONCE, AFTER COMPLETION
            var duration = DateTime.UtcNow - start;
            DataImported?.Invoke(insertedCount, updatedCount, skippedCount, duration);

            Console.WriteLine($"Import finished. Skipped {skippedCount} invalid records.");
        }
    }
}
