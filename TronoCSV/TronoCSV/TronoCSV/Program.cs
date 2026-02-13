using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class Record
{
    public string Nome { get; set; }
    public string Categoria { get; set; }
    public int Quantita { get; set; }
    public double Prezzo { get; set; }
    public double Valutazione { get; set; }
}

public class CsvReader
{
    public List<Record> ReadCsv(string filePath)
    {
        List<Record> records = new List<Record>();
        try
        {
            using (var reader = new StreamReader(filePath))
            {
                string header = reader.ReadLine();

                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    var values = SplitCsvLine(line);

                    Record record = new Record
                    {
                        Nome = values[0],
                        Categoria = values[1],
                        Quantita = int.Parse(values[2]),
                        Prezzo = double.Parse(values[3]),
                        Valutazione = double.Parse(values[4])
                    };
                    records.Add(record);
                }
            }
        }
        catch (FileNotFoundException)
        {
            Console.WriteLine("Errore: Il file specificato non esiste. Verifica il percorso.");
        }
        catch (FormatException)
        {
            Console.WriteLine("Errore: Formato dei dati non valido. Controlla il file CSV.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Errore generico: {ex.Message}");
        }
        return records;
    }

    private string[] SplitCsvLine(string line)
    {
        List<string> parts = new List<string>();
        bool inQuotes = false;
        string currentPart = "";

        foreach (char c in line)
        {
            if (c == '\"') inQuotes = !inQuotes;
            else if (c == ',' && !inQuotes)
            {
                parts.Add(currentPart.Trim());
                currentPart = "";
            }
            else currentPart += c;
        }
        parts.Add(currentPart.Trim());
        return parts.ToArray();
    }
}

public class DataAnalyzer
{
    public void Analyze(List<Record> records)
    {
        Console.WriteLine($"--- Analisi Dati: {records.Count} record caricati ---");

        double mediaPrezzi = records.Average(r => r.Prezzo);
        double maxValutazione = records.Max(r => r.Valutazione);
        int minScorte = records.Min(r => r.Quantita);

        Console.WriteLine($"Prezzo Medio: {mediaPrezzi:F2}€");
        Console.WriteLine($"Valutazione Massima: {maxValutazione}");
        Console.WriteLine($"Scorte Minime in Magazzino: {minScorte}");

        Console.WriteLine("\n--- Prodotti Top (Valutazione > 4.5) ---");
        var topProdotti = records.Where(r => r.Valutazione > 4.5);
        foreach (var p in topProdotti)
            Console.WriteLine($"- {p.Nome} ({p.Categoria}): {p.Valutazione}");
    }
}

class Program
{
    static void Main()
    {
        string filePath = "dataset_prodotti.csv";
        CsvReader reader = new CsvReader();
        List<Record> records = reader.ReadCsv(filePath);

        if (records.Count > 0)
        {
            DataAnalyzer analyzer = new DataAnalyzer();
            analyzer.Analyze(records);
        }
    }
}