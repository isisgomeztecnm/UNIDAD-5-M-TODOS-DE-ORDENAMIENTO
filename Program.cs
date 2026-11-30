using System;

namespace OrdenamientoTiempos
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Programa 5 - Ordenamiento de tiempos de ejecución (ShellSort)";
            GeneradorTiempos generador = new GeneradorTiempos();
            OrdenadorShell ordenador = new OrdenadorShell();

            Console.WriteLine("=== PROGRAMA 5: ORDENAMIENTO DE TIEMPOS DE EJECUCIÓN (SHELLSORT) ===\n");

            int cantidad = LeerEnteroPositivo("¿Cuántas mediciones de tiempo desea procesar?: ");

            Console.WriteLine("\nSeleccione el origen de los datos:");
            Console.WriteLine("  1. Generar tiempos aleatorios (ms)");
            Console.WriteLine("  2. Capturar tiempos manualmente");
            int opcion = LeerOpcion("Opción (1 o 2): ", 1, 2);

            double[] tiemposOriginales = (opcion == 1)
                ? generador.GenerarAleatorios(cantidad)
                : generador.CapturarManualmente(cantidad);

            // Ejecutar el ordenamiento ShellSort
            ResultadoOrdenamiento resultado = ordenador.Ordenar(tiemposOriginales);

            // Mostrar resultados
            Console.WriteLine("\n------------------------------------------------------------");
            MostrarArreglo("Lista Original (ms): ", tiemposOriginales);
            MostrarArreglo("Lista Ordenada (ms): ", resultado.DatosOrdenados);
            Console.WriteLine("------------------------------------------------------------");
            Console.WriteLine($"Total de comparaciones realizadas : {resultado.Comparaciones}");
            Console.WriteLine($"Total de movimientos realizados   : {resultado.Movimientos}");
            Console.WriteLine("------------------------------------------------------------");

            Console.WriteLine("\nPresione cualquier tecla para salir...");
            Console.ReadKey();
        }

        static void MostrarArreglo(string titulo, double[] arreglo)
        {
            Console.Write(titulo);
            Console.WriteLine("[ " + string.Join(" ms, ", arreglo) + " ms ]");
        }

        static int LeerEnteroPositivo(string mensaje)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int valor) && valor > 0)
                    return valor;

                Console.WriteLine("  [Error] Ingrese un número entero mayor a 0.");
            }
        }

        static int LeerOpcion(string mensaje, int min, int max)
        {
            while (true)
            {
                Console.Write(mensaje);
                if (int.TryParse(Console.ReadLine(), out int opcion) && opcion >= min && opcion <= max)
                    return opcion;

                Console.WriteLine($"  [Error] Seleccione una opción entre {min} y {max}.");
            }
        }
    }
}
