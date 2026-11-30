namespace RankingDeportivo
{
    public class Participante
    {
        public string Nombre { get; set; }
        public int Puntaje { get; set; }

        public Participante(string nombre, int puntaje)
        {
            Nombre = nombre;
            Puntaje = puntaje;
        }
    }
}