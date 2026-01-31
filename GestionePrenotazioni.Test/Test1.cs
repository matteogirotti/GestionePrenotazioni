using GestionePrenotazioni.Library;

namespace GestionePrenotazioni.Test
{
    [TestClass]
    public sealed class Test1
    {
        [TestMethod]
        public void TestRicercaPrenotazionePerNumero()
        {
            GestorePrenotazioni gestore = new GestorePrenotazioni();
            Prenotazione prenotazione = new Prenotazione();
            prenotazione.NumeroPrenotazione = 10;
            prenotazione.AnnoPrenotazione = 2026;

            gestore.AggiungiPrenotazione(prenotazione);

            Prenotazione trovata = gestore.RicercaPrenotazonePerNUmeroEAnno(10, 2026);
            Assert.AreEqual(10, trovata.NumeroPrenotazione);
            Assert.AreEqual(2026, trovata.AnnoPrenotazione);
        }

        [TestMethod]
        public void TestRicercaPrenotazionePerNomeECognome() 
        {
            GestorePrenotazioni gestore = new GestorePrenotazioni();
            Prenotazione prenotazione1 = new Prenotazione();
            prenotazione1.Cliente.Nome = "Mario";
            prenotazione1.Cliente.Cognome = "Rossi";
            Prenotazione prenotazione2 = new Prenotazione();
            prenotazione2.Cliente.Nome = "Marco";
            prenotazione2.Cliente.Cognome = "Bianchi";

            gestore.AggiungiPrenotazione(prenotazione1);
            gestore.AggiungiPrenotazione(prenotazione2);
            List<Prenotazione> PrenotazioniTrovate = new List<Prenotazione>();
            PrenotazioniTrovate = gestore.RicercaPerNomeECognomeCliente("Mario", "Rossi");
            PrenotazioniTrovate = gestore.RicercaPerNomeECognomeCliente("Marco", "Bianchi");

            Assert.AreEqual(1, PrenotazioniTrovate.Count);
            Assert.AreEqual("Mario", PrenotazioniTrovate[0].Cliente.Nome);
        }

        [TestMethod]
        public void TestCalcolaTariffa()
        {
            Prenotazione prenotazione = new Prenotazione();
            prenotazione.Camera = new Camera();
            prenotazione.Camera.Tipologia = "Doppia";
            prenotazione.Trattamento = "Mezza pensione";
            prenotazione.PeriodoSoggiornoDal = new DateTime(2024, 6, 15);
            prenotazione.PeriodoSoggiornoAl = new DateTime(2024, 6, 20);
            prenotazione.calcolaTariffa();
            Assert.AreEqual(420, prenotazione.Tariffa.PrezzoTotale);
        }

        [TestMethod]
        public void TestRicercaPrenotazionePerData()
        {
            GestorePrenotazioni gestore = new GestorePrenotazioni();
            Prenotazione prenotazione = new Prenotazione();
            prenotazione.PeriodoSoggiornoDal = new DateTime(2024, 7, 1);
            prenotazione.PeriodoSoggiornoAl = new DateTime(2024, 7, 10);
            gestore.AggiungiPrenotazione(prenotazione);
            List<Prenotazione> PrenotazioniTrovate = gestore.RicercaPrenotazionePerData(new DateTime(2024, 7, 5));
            Assert.AreEqual(1, PrenotazioniTrovate.Count);
            Assert.AreEqual(new DateTime(2024, 7, 1), PrenotazioniTrovate[0].PeriodoSoggiornoDal);
        }
    }
}
