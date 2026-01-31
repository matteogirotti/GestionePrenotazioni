using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionePrenotazioni.Library
{
    public class Prenotazione
    {
        public Cliente Cliente { get; set; }
        public Camera Camera { get; set; }
        public DateTime DataPrenotazione { get; set; }
        public int NumeroPrenotazione { get; set; }
        public int AnnoPrenotazione { get; set; }
        public DateTime PeriodoSoggiornoDal { get; set; }
        public DateTime PeriodoSoggiornoAl { get; set;  }
        public double Caparra { get; set; }
        public Tariffa Tariffa { get; set; }
        public string Trattamento { get; set; }

        public void calcolaTariffa() 
        {
            double PrezzoCamera = 0;
            double PrezzoTrattamento = 0;
            double SupplementoStagione = 0;

            if(Camera.Tipologia.ToLower() == "Singola")
            {
                PrezzoCamera = 30;
            }
            else if(Camera.Tipologia.ToLower() == "Doppia")
            {
                PrezzoCamera = 60;
            }
            else if(Camera.Tipologia.ToLower() == "Tripla")
            {
                PrezzoCamera = 90;
            }

            if (Trattamento.ToLower() == "Solo pernottamento")
            {
                PrezzoTrattamento = 20;
            }
            else if (Trattamento.ToLower() == "Mezza pensione") 
            {
                PrezzoTrattamento = 50;
            }
            else if(Trattamento.ToLower() == "Pensione completa")
            {
                PrezzoTrattamento = 100;
            }

            if (PeriodoSoggiornoDal.Month >= 5 && PeriodoSoggiornoDal.Month <= 9)
            {
                SupplementoStagione = 0.20;
            }
            else if (PeriodoSoggiornoDal.Month == 12) 
            {
                SupplementoStagione = 0.40;
            }

            int NumeroGiorniSoggiorno = (PeriodoSoggiornoAl - PeriodoSoggiornoDal).Days;
            double PrezzoGiornaliero = PrezzoCamera + PrezzoTrattamento + SupplementoStagione;
            Tariffa.PrezzoTotale = PrezzoGiornaliero * NumeroGiorniSoggiorno;
        }

        public override string ToString()
        {
            return $"{Cliente} {Camera} {DataPrenotazione} {NumeroPrenotazione} {AnnoPrenotazione} {PeriodoSoggiornoDal} {PeriodoSoggiornoAl} {Caparra} {Tariffa} {Trattamento}";
        }
    }
}
