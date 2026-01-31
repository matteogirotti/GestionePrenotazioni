using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace GestionePrenotazioni.Library
{
    public class GestorePrenotazioni
    {
        public List<Prenotazione> prenotazoni = new List<Prenotazione>();

        public void AggiungiPrenotazione(Prenotazione prenotazione) 
        {
            prenotazoni.Add(prenotazione);
        }

        public Prenotazione RicercaPrenotazonePerNUmeroEAnno(int numero, int anno) 
        {
            foreach(Prenotazione prenotazione in prenotazoni)
            {
                if (prenotazione.NumeroPrenotazione == numero && prenotazione.AnnoPrenotazione == anno) 
                {
                    return prenotazione;
                }
            }
            return null;
        }

        public List<Prenotazione> RicercaPerNomeECognomeCliente(string nome, string cognome) 
        {
            List<Prenotazione> risultati = new List<Prenotazione>();
            foreach (Prenotazione prenotazione in prenotazoni)
            {
                bool Nome = true;
                bool Cognome = true;

                if (!string.IsNullOrWhiteSpace(nome))
                {
                    if(!prenotazione.Cliente.Nome.ToLower().Contains(nome.ToLower()))
                    {
                        Nome = false;
                    }
                }

                if(!string.IsNullOrWhiteSpace(cognome))
                {
                    if (!prenotazione.Cliente.Cognome.ToLower().Contains(cognome.ToLower()))
                    {
                        Cognome = false;
                    }
                }

                if (Nome && Cognome) 
                {
                    risultati.Add(prenotazione);
                }
            }
            return risultati;
        }

        public List<Prenotazione> RicercaPrenotazionePerData(DateTime data)
        {
            List<Prenotazione> risultati = new List<Prenotazione>();
            foreach(Prenotazione prenotazione in prenotazoni)
            {
                if (prenotazione.DataPrenotazione.Date == data.Date) 
                {
                    risultati.Add(prenotazione);
                }
            }
            return risultati;
        }
    }
}
