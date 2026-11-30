namespace GestionCalificaciones
{
    public class Estudiante
    {
        public string Nombre { get; set; }
        public double Calificacion { get; set; }

        public Estudiante(string nombre, double calificacion)
        {
            Nombre = nombre;
            Calificacion = calificacion;
        }

        public override string ToString()
        {
            return $"{Nombre,-20} | Calificación: {Calificacion,6:F2}";
        }
    }
}