using System;
using System.IO;
using System.Text.RegularExpressions;
using System.Collections.Generic;
using Newtonsoft.Json;
using UglyToad.PdfPig;

public class TocEntry
{
    public string DocTitle { get; set; } = "USB Power Delivery Specification Rev X";
    public string SectionId { get; set; } = "";
    public string Title { get; set; } = "";
    public int Page { get; set; }
    public int Level { get; set; }
    public string? ParentId { get; set; }
    public string FullPath { get; set; } = "";
}

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: dotnet run <input.pdf>");
            return;
        }

        string inputPath = args[0];
        string outputPath = "usb_pd_spec.jsonl";

        var entries = ExtractToc(inputPath);

        using var writer = new StreamWriter(outputPath);
        foreach (var e in entries)
        {
            writer.WriteLine(JsonConvert.SerializeObject(e));
        }

        Console.WriteLine($"✅ Extracted {entries.Count} TOC entries → {outputPath}");
    }

    static List<TocEntry> ExtractToc(string pdfPath)
    {
        var tocEntries = new List<TocEntry>();
        var regex = new Regex(
            @"^(\d+(?:\.\d+)*)(?:\s+)(.+?)(?:\s*\.{2,}\s*|\s{2,})(\d+)$",
            RegexOptions.Compiled
        );

        using var pdf = PdfDocument.Open(pdfPath);
        int maxPages = Math.Min(15, pdf.NumberOfPages);

        for (int i = 1; i <= maxPages; i++)
        {
            var page = pdf.GetPage(i);
            var text = page.Text;

            Console.WriteLine($"--- PAGE {i} ---");
            Console.WriteLine(text);
            Console.WriteLine("----------------");

            foreach (var rawLine in text.Split('\n'))
            {
                var line = rawLine.Trim();
                var match = regex.Match(line);
                if (match.Success)
                {
                    var sectionId = match.Groups[1].Value;
                    var title = match.Groups[2].Value.Trim();
                    var pageNum = int.Parse(match.Groups[3].Value);

                    tocEntries.Add(new TocEntry
                    {
                        SectionId = sectionId,
                        Title = title,
                        Page = pageNum,
                        Level = sectionId.Split('.').Length,
                        ParentId = sectionId.Contains('.') ? sectionId[..sectionId.LastIndexOf('.')] : null,
                        FullPath = $"{sectionId} {title}"
                    });
                }
            }
        }

        return tocEntries;
    }
}
