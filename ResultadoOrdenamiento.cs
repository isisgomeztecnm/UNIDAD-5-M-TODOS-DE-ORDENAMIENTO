namespace OrdenamientoTiempos
{
    public class ResultadoOrdenamiento
    {
        public double[] DatosOrdenados { get; set; }
        public int Comparaciones { get; set; }
        public int Movimientos { get; set; }

        public ResultadoOrdenamiento(double[] datosOrdenados, int comparaciones, int movimientos)
        {
            DatosOrdenados = datosOrdenados;
            Comparaciones = comparaciones;
            Movimientos = movimientos;
        }
    }
}
