using System;
using System.Collections.Generic;
using System.Text;

namespace TronoCSV
{
    internal class Record
    {
        // Classe che rappresenta una riga del dataset (Videogiochi)
            public string Titolo { get; set; }
            public string Genere { get; set; }
            public int AnnoUscita { get; set; }
            public double Vendite { get; set; }
            public double VotoCritica { get; set; }
        }
    }
