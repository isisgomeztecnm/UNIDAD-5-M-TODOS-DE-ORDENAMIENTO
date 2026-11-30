using System;

namespace Programa7_RadixSort
{
    public class GeneradorDatos
    {
        // Genera un arreglo de números enteros no negativos aleatorios
        public int[] GenerarAleatorios(int cantidad, int valorMaximo)
        {
            Random random = new Random();
            int[] numeros = new int[cantidad];

            for (int i = 0; i < cantidad; i++)
            {
                // Next(0, max) garantiza que el número sea >= 0 (no negativo)
                numeros[i] = random.Next(0, valorMaximo + 1);
            }

            return numeros;
        }

        // Captura números enteros no negativos ingresados por el usuario
        public int[] CapturarManualmente(int cantidad)
        {
            int[] numeros = new int[cantidad];
            Console.WriteLine("\nIngresa los números de identificación (solo enteros >= 0):");

            for (int i = 0; i < cantidad; i++)
            {
                int valor;
                bool esValido;

                do
                {
                    Console.Write($"ID #{i + 1}: ");
                    string entrada = Console.ReadLine();
                    esValido = int.TryParse(entrada, out valor) && valor >= 0;

                    if (!esValido)
                    {
                        Console.WriteLine("Error: Debe ingresar un número entero no negativo (0 o mayor).");
                    }
                } while (!esValido);

                numeros[i] = valor;
            }

            return numeros;
        }

        // Método auxiliar para imprimir el arreglo en consola
        public void MostrarArreglo(string titulo, int[] arreglo)
        {
            Console.WriteLine($"\n--- {titulo} ---");
            Console.WriteLine("[ " + string.Join(", ", arreglo) + " ]");
        }
    }
}