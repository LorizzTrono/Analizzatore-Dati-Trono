using System;
using System.Collections.Generic;
using System.Text;

namespace TronoCSV
{
    internal class CSVReader
    {
 
        public List<Record> ReadCsv(string filePath)
        {
            List<Record> records = new List<Record>();
            try
            {
                using (var reader = new StreamReader(filePath))
                {
                    reader.ReadLine(); 

                    while (!reader.EndOfStream)
                    {
                        string line = reader.ReadLine();
                        if (string.IsNullOrWhiteSpace(line)) continue;

                        var values = SplitCsvLine(line);

                        Record record = new Record
                        {
                            Titolo = values[0],
                            Genere = values[1],
                            AnnoUscita = int.Parse(values[2]),
                            Vendite = double.Parse(values[3]),
                            VotoCritica = double.Parse(values[4])
                        };
                        records.Add(record);
                    }
                }
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Errore: Il file CSV non è stato trovato. Controlla il percorso.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Errore: Dati numerici corrotti nel file CSV.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Errore imprevisto: {ex.Message}");
            }
            return records;
        }

        // Gestione dei valori con virgolette (es: "Azione, Avventura")
        private string[] SplitCsvLine(string line)
        {
            List<string> parts = new List<string>();
            bool inQuotes = false;
            string current = "";

            foreach (char c in line)
            {
                if (c == '\"') inQuotes = !inQuotes;
                else if (c == ',' && !inQuotes)
                {
                    parts.Add(current.Trim());
                    current = "";
                }
                else current += c;
            }
            parts.Add(current.Trim());
            return parts.ToArray();
        }
    }
}
