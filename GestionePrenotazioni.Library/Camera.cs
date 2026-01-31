namespace GestionePrenotazioni.Library
{
    public class Camera
    {
        public int NumeroCamera { get; set; }
        public string Descrizione { get; set; }
        public string Tipologia { get; set; }

        public Camera() { }

        public Camera(int numeroCamera, string descrizione, string tipologia )
        {
            NumeroCamera = numeroCamera;
            Descrizione = descrizione;
            Tipologia = tipologia;
        }

        public override string ToString()
        {
            return $"{NumeroCamera} {Descrizione} {Tipologia}";
        }
    }
}
