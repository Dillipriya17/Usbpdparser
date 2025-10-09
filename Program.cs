using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;


using PdfSharp.Pdf.IO;
using PdfSharp.Pdf.Content;
using PdfSharp.Pdf.Content.Objects;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Content;

public class Program
{
    public static void Main(string[] args)
    {
        
        string inputPath = "C:/Users/Aswathy S/Documents/USB_PD_R3_2 V1.1 2024-10.pdf";

    
        string outputPath = "C:/Users/Aswathy S/UsbPdParser/usb_pd_toc.jsonl";

        List<TocEntry> entries = ExtractToc(inputPath);

        var serializerSettings = new JsonSerializerSettings
        {
            ContractResolver = new DefaultContractResolver(),
            NullValueHandling = NullValueHandling.Ignore
        };

        using (var writer = new StreamWriter(outputPath))
        {
            foreach (var entry in entries)
            {
                string json = JsonConvert.SerializeObject(entry, serializerSettings);
                writer.WriteLine(json);
            }
        }

        Console.WriteLine($"✅ Extracted {entries.Count} TOC entries → {outputPath}");
    }

    public static List<TocEntry> ExtractToc(string pdfPath)
{
    var tocEntries = new List<TocEntry>();
    var pattern = new Regex(@"^(\d+(?:\.\d+)*|\w+)\s+(.+?)\s+(\d+)$");

    using (var document = PdfDocument.Open(pdfPath))
    {
        int maxPages = Math.Min(30, document.NumberOfPages);

        for (int i = 1; i <= maxPages; i++)
        {
            var page = document.GetPage(i);
            string text = page.Text;

            Console.WriteLine($"--- PAGE {i} ---");
            Console.WriteLine(text);
            Console.WriteLine("----------------------");

            foreach (var line in text.Split('\n'))
            {
                var clean = line.Trim();
                if (string.IsNullOrWhiteSpace(clean)) continue;

                var match = pattern.Match(clean);
                if (match.Success)
                {
                    string sectionId = match.Groups[1].Value;
                    string title = match.Groups[2].Value.Trim();
                    int pageNum = int.Parse(match.Groups[3].Value);

                    tocEntries.Add(new TocEntry
                    {
                        SectionId = sectionId,
                        Title = title,
                        Page = pageNum,
                        Level = sectionId.Split('.').Length,
                        ParentId = sectionId.Contains(".")
                            ? sectionId.Substring(0, sectionId.LastIndexOf("."))
                            : null,
                        FullPath = $"{sectionId} {title}"
                    });
                }
            }
        }
    }

    return tocEntries;
}

    private static string ExtractTextFromPage(PdfSharp.Pdf.PdfPage page)
    {
        // PdfSharp does not provide text extraction out of the box.
        // For demonstration, this is a placeholder.
        // In production, consider using a library like PdfPig or iText7 for text extraction.
        return "";
    }
}

public class TocEntry
{
    public string DocTitle { get; set; } = "USB Power Delivery Specification Rev X";
    public string SectionId { get; set; } = "";
    public string Title { get; set; } = "";
    public int Page { get; set; }
    public int Level { get; set; }
    public string ParentId { get; set; }
    public string FullPath { get; set; } = "";
}