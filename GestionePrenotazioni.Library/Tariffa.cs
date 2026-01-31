using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace GestionePrenotazioni.Library
{
    public class Tariffa
    {
        public string TipologiaCamera { get; set; }
        public string Trattamento { get; set; }
        public DateTime PeriodoDal { get; set; }
        public DateTime PeriodoAl { get; set; }
        public double PrezzoTotale { get; set; }

        public Tariffa() { }

        public Tariffa(string tipologiaCamera, string trattamento, DateTime periodoDal, DateTime periodoAl, double prezzoTotale) 
        {
            TipologiaCamera = tipologiaCamera;
            Trattamento = trattamento;
            PeriodoDal = periodoDal;
            PeriodoAl = periodoAl;
            PrezzoTotale = prezzoTotale;
        }

        public override string ToString()
        {
            return $"{TipologiaCamera} {Trattamento} {PeriodoDal} {PeriodoAl} {PrezzoTotale}";
        }
    }
}
