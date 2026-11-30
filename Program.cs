using System;

namespace Programa7_RadixSort
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GeneradorDatos generador = new GeneradorDatos();
            OrdenadorRadix ordenador = new OrdenadorRadix();
            int[] numerosID = null;

            Console.WriteLine("=======================================================");
            Console.WriteLine("  PROGRAMA 7: ORDENAMIENTO DE IDs MEDIANTE RADIX SORT  ");
            Console.WriteLine("=======================================================");

            int cantidad = LeerEnteroPositivo("\n¿Cuántos números de identificación deseas procesar?: ");

            Console.WriteLine("\nSelecciona cómo obtener los datos:");
            Console.WriteLine("1. Generar números aleatorios");
            Console.WriteLine("2. Capturar números manualmente");
            Console.Write("Opción: ");
            string opcion = Console.ReadLine();

            if (opcion == "2")
            {
                numerosID = generador.CapturarManualmente(cantidad);
            }
            else
            {
                if (opcion != "1")
                {
                    Console.WriteLine("Opción no reconocida. Se generarán números aleatorios por defecto.");
                }
                numerosID = generador.GenerarAleatorios(cantidad, 9999);
            }

            //  Mostrar los números ANTES de ordenar
            generador.MostrarArreglo("Números de identificación ANTES de ordenar", numerosID);

            //  Ejecutar Radix Sort
            ordenador.Ordenar(numerosID);

            //  Mostrar los números DESPUÉS de ordenar
            generador.MostrarArreglo("Números de identificación DESPUÉS de ordenar", numerosID);

            Console.WriteLine("\nPresiona cualquier tecla para salir...");
            Console.ReadKey();
        }

        // Método auxiliar para validar la cantidad de elementos
        static int LeerEnteroPositivo(string mensaje)
        {
            int valor;
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out valor) && valor > 0)
                {
                    return valor;
                }
                Console.WriteLine("Error: Ingresa un número entero mayor que 0.");
            }
        }
    }
}