using System;
using System.Collections.Generic;

namespace RankingDeportivo
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== RANKING DEPORTIVO DEL TORNEO ===\n");

            int cantidad = LeerEntero("Ingrese la cantidad de participantes a registrar: ", 1);
            List<Participante> participantes = CapturarParticipantes(cantidad);

            // Ejecutar Quicksort descendente
            OrdenadorRanking ordenador = new OrdenadorRanking();
            ordenador.OrdenarDescendente(participantes);

            // Mostrar resultados
            MostrarRanking(participantes);

            Console.WriteLine("\n--- Métricas de Ejecución ---");
            Console.WriteLine($"Comparaciones realizadas : {ordenador.Comparaciones}");
            Console.WriteLine($"Intercambios realizados  : {ordenador.Intercambios}");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static List<Participante> CapturarParticipantes(int cantidad)
        {
            List<Participante> lista = new List<Participante>(cantidad);

            for (int i = 0; i < cantidad; i++)
            {
                Console.WriteLine($"\n--- Participante #{i + 1} ---");
                string nombre;
                while (true)
                {
                    Console.Write("Nombre: ");
                    nombre = Console.ReadLine()?.Trim();
                    if (!string.IsNullOrEmpty(nombre))
                        break;
                    Console.WriteLine("El nombre no puede estar vacío.");
                }

                int puntaje = LeerEntero("Puntuación: ", 0);
                lista.Add(new Participante(nombre, puntaje));
            }

            return lista;
        }

        static void MostrarRanking(List<Participante> participantes)
        {
            Console.WriteLine("\n=============================================");
            Console.WriteLine($"{"POSICIÓN",-10} | {"PARTICIPANTE",-20} | {"PUNTAJE",8}");
            Console.WriteLine("=============================================");

            for (int i = 0; i < participantes.Count; i++)
            {
                int posicion = i + 1;
                Console.WriteLine($"{posicion + "°",-10} | {participantes[i].Nombre,-20} | {participantes[i].Puntaje,8}");
            }
            Console.WriteLine("=============================================");
        }

        static int LeerEntero(string mensaje, int minimo)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor >= minimo)
                    return valor;

                Console.WriteLine($"Entrada inválida. Ingrese un número entero mayor o igual a {minimo}.");
            }
        }
    }
}