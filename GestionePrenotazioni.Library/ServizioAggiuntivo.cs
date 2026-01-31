using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionePrenotazioni.Library
{
    public class ServizioAggiuntivo
    {
        public string NomeServizio { get; set; }
        public double Costo { get; set; }

        public ServizioAggiuntivo() { }

        public ServizioAggiuntivo(string nomeServizio, double costo)
        {
            NomeServizio = nomeServizio;
            Costo = costo;
        }

        public override string ToString()
        {
            return $"{NomeServizio} {Costo}";
        }
    }
}
