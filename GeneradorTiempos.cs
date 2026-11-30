using System;

namespace OrdenamientoTiempos
{
    public class GeneradorTiempos
    {
        private readonly Random _random = new Random();

        // Genera tiempos aleatorios de ejecución en milisegundos 
        public double[] GenerarAleatorios(int cantidad, double minMs = 1.0, double maxMs = 500.0)
        {
            double[] tiempos = new double[cantidad];
            for (int i = 0; i < cantidad; i++)
            {
                double valor = minMs + (_random.NextDouble() * (maxMs - minMs));
                tiempos[i] = Math.Round(valor, 2);
            }
            return tiempos;
        }

        // Captura los tiempos ingresados por el usuario desde la consola
        public double[] CapturarManualmente(int cantidad)
        {
            double[] tiempos = new double[cantidad];
            Console.WriteLine("\nIngrese los tiempos de ejecución en milisegundos (ms):");

            for (int i = 0; i < cantidad; i++)
            {
                while (true)
                {
                    Console.Write($"  Medición #{i + 1}: ");
                    if (double.TryParse(Console.ReadLine(), out double tiempo) && tiempo >= 0)
                    {
                        tiempos[i] = tiempo;
                        break;
                    }
                    Console.WriteLine("  [Error] Ingrese un número válido mayor o igual a 0.");
                }
            }
            return tiempos;
        }
    }
}