using System;
using System.Collections.Generic;

namespace ClasificacionQuicksort
{
    class Program
    {
        private const int CantidadNumeros = 20;

        static void Main(string[] args)
        {
            Console.WriteLine("=== CLASIFICACIÓN DE NÚMEROS CON QUICKSORT ===\n");
            Console.WriteLine("Seleccione cómo desea obtener los 20 números enteros:");
            Console.WriteLine("1. Generar aleatoriamente (1 al 100)");
            Console.WriteLine("2. Capturar manualmente");
            Console.Write("Opción: ");

            string opcion = Console.ReadLine();
            List<int> numeros = (opcion == "2")
                ? CapturarNumeros(CantidadNumeros)
                : GenerarNumerosAleatorios(CantidadNumeros);

            // Mostrar estado inicial
            Console.WriteLine("\n--- Datos antes del ordenamiento ---");
            ImprimirLista(numeros);

            // Ejecutar Quicksort
            OrdenadorQuicksort ordenador = new OrdenadorQuicksort();
            ordenador.Ordenar(numeros);

            // Mostrar estado final y métricas
            Console.WriteLine("\n--- Datos después del ordenamiento ---");
            ImprimirLista(numeros);

            Console.WriteLine("\n--- Métricas de Ejecución ---");
            Console.WriteLine($"Total de comparaciones realizadas : {ordenador.Comparaciones}");
            Console.WriteLine($"Total de llamadas recursivas     : {ordenador.LlamadasRecursivas}");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static List<int> GenerarNumerosAleatorios(int cantidad)
        {
            Random random = new Random();
            List<int> lista = new List<int>(cantidad);

            for (int i = 0; i < cantidad; i++)
            {
                lista.Add(random.Next(1, 101));
            }
            return lista;
        }

        static List<int> CapturarNumeros(int cantidad)
        {
            List<int> lista = new List<int>(cantidad);
            Console.WriteLine($"\nIngrese {cantidad} números enteros:");

            for (int i = 0; i < cantidad; i++)
            {
                int numero;
                while (true)
                {
                    Console.Write($"Número [{i + 1}/{cantidad}]: ");
                    if (int.TryParse(Console.ReadLine(), out numero))
                    {
                        lista.Add(numero);
                        break;
                    }
                    Console.WriteLine("Entrada inválida. Por favor ingrese un número entero.");
                }
            }
            return lista;
        }

        static void ImprimirLista(List<int> lista)
        {
            Console.WriteLine("[ " + string.Join(", ", lista) + " ]");
        }
    }
}