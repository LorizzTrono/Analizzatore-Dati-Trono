using System;
using System.Collections.Generic;
using System.Text;

namespace TronoCSV
{
    internal class DataAnalyzer
    {
        public void Analyze(List<Record> records)
        {
            Console.WriteLine($"--- Analisi Generale ({records.Count} titoli) ---");

            // Calcolo medie, max e min tramite LINQ
            double mediaVendite = records.Average(r => r.Vendite);
            double maxVoto = records.Max(r => r.VotoCritica);
            int annoAntico = records.Min(r => r.AnnoUscita);

            Console.WriteLine($"Vendite medie: {mediaVendite:F2} mln");
            Console.WriteLine($"Voto critica più alto: {maxVoto}/10");
            Console.WriteLine($"Gioco più vecchio del dataset: {annoAntico}");
        }

        public void FiltraPerGenere(List<Record> records, string genereScelto)
        {
            Console.WriteLine($"\n--- Risultati per Genere: {genereScelto} ---");
            var filtrati = records.Where(r => r.Genere.Equals(genereScelto, StringComparison.OrdinalIgnoreCase));

            foreach (var r in filtrati)
            {
                Console.WriteLine($"- {r.Titolo} ({r.AnnoUscita}): {r.Vendite} mln");
            }
        }
    }
}
