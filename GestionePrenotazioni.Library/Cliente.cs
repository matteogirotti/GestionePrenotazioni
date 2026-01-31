using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GestionePrenotazioni
{
    public class Cliente
    {
        public string CodiceFiscale { get; set; }
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Citta { get; set; }
        public string Provincia { get; set; }
        public string Email { get; set; }
        public int Telefono { get; set; }
        public int Cellulare { get; set; }

        public Cliente() { }

        public Cliente(string codiceFiscale, string nome, string cognome, string citta, string provincia, string email, int telefono, int cellulare) 
        {
            CodiceFiscale = codiceFiscale;
            Nome = nome;
            Cognome = cognome;
            Citta = citta;
            Provincia = provincia;
            Email = email;
            Telefono = telefono;
            Cellulare = cellulare;
        }

        public override string ToString()
        {
            return $"{Nome} {Cognome} {CodiceFiscale} {Citta} {Provincia} {Email} {Telefono} {Cellulare}";
        }
    }
}
